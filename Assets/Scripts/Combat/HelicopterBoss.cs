using UnityEngine;
using UnityEngine.UI;

// Final-stage gunship boss. Once the player enters the factory arena it activates, patrols
// left/right in the sky, cycles aimed bursts, fan shots and bombs, and unlocks the goal when
// destroyed.
public class HelicopterBoss : MonoBehaviour
{
    public int maxHealth = 80;
    public EnemyBullet bulletPrefab;
    public Transform muzzle;
    public Sprite[] frames;
    public SpriteBurst deathBurst;
    public GameObject goal;
    public GameObject gate;
    public GameObject arenaWall;
    public GameObject healthBarRoot;
    public Image healthFill;
    public float activationX = 163f;
    public float centerX = 172f;
    public float patrolRange = 6f;
    public float hoverY = 7.2f;
    public float patrolSpeed = 1.05f;

    SpriteRenderer spriteRenderer;
    CameraFollow2D cameraFollow;
    PlayerController player;
    int health;
    bool activated;
    bool dead;
    int frameIndex;
    float frameTimer;
    float attackTimer = 1.4f;
    float burstTimer;
    int burstRemaining;
    int patternIndex;
    float flashTimer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        cameraFollow = FindObjectOfType<CameraFollow2D>();
        health = maxHealth;
        if (healthBarRoot != null) healthBarRoot.SetActive(false);
        if (frames != null && frames.Length > 0 && spriteRenderer != null) spriteRenderer.sprite = frames[0];
    }

    void Update()
    {
        if (dead) return;

        AnimateRotor();

        player = PlayerController.Instance;
        if (player == null) return;

        if (!activated)
        {
            // Hover in the sky until the player steps into the arena.
            float idleX = centerX + Mathf.Sin(Time.time * 0.65f) * patrolRange * 0.7f;
            transform.position = new Vector3(idleX, hoverY + Mathf.Sin(Time.time * 1.4f) * 0.2f, 0f);
            if (player.transform.position.x >= activationX) Activate();
            return;
        }

        // Left/right patrol across the arena sky.
        float x = centerX + Mathf.Sin(Time.time * patrolSpeed) * patrolRange;
        float y = hoverY + Mathf.Sin(Time.time * 1.7f) * 0.25f;
        transform.position = new Vector3(x, y, 0f);

        bool right = player.transform.position.x >= transform.position.x;
        if (spriteRenderer != null) spriteRenderer.flipX = !right;
        if (muzzle != null)
        {
            Vector3 p = muzzle.localPosition;
            p.x = Mathf.Abs(p.x) * (right ? 1f : -1f);
            muzzle.localPosition = p;
        }

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f && spriteRenderer != null) spriteRenderer.color = Color.white;
        }

        bool phase2 = health <= maxHealth / 2;

        if (burstRemaining > 0)
        {
            burstTimer -= Time.deltaTime;
            if (burstTimer <= 0f)
            {
                FireAimed();
                burstRemaining--;
                burstTimer = 0.13f;
            }
        }
        else
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                int pattern = patternIndex % 3;
                if (pattern == 0)
                {
                    burstRemaining = phase2 ? 5 : 3;
                    burstTimer = 0f;
                }
                else if (pattern == 1)
                {
                    FireFan(phase2 ? 7 : 5, phase2 ? 34f : 24f);
                }
                else
                {
                    DropBombs(phase2 ? 4 : 2);
                }

                patternIndex++;
                attackTimer = phase2 ? 1.4f : 2.0f;
            }
        }

        if (healthFill != null) healthFill.fillAmount = Mathf.Clamp01((float)health / maxHealth);
    }

    void AnimateRotor()
    {
        if (frames == null || frames.Length <= 1 || spriteRenderer == null) return;
        frameTimer += Time.deltaTime;
        if (frameTimer < 0.065f) return;
        frameTimer = 0f;
        frameIndex = (frameIndex + 1) % frames.Length;
        spriteRenderer.sprite = frames[frameIndex];
    }

    void Activate()
    {
        activated = true;
        if (healthBarRoot != null) healthBarRoot.SetActive(true);
        if (healthFill != null) healthFill.fillAmount = 1f;
        if (arenaWall != null) arenaWall.SetActive(true);
        if (cameraFollow != null) cameraFollow.Shake(0.35f, 0.18f);
        attackTimer = 1.0f;
    }

    public void TakeDamage(int amount)
    {
        if (!activated || dead || amount <= 0) return;

        health -= amount;
        flashTimer = 0.08f;
        if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 0.55f, 0.55f);
        if (healthFill != null) healthFill.fillAmount = Mathf.Clamp01((float)health / maxHealth);
        if (health <= 0) Die();
    }

    void Die()
    {
        dead = true;
        ScoreSystem.Add(50);
        if (healthBarRoot != null) healthBarRoot.SetActive(false);
        if (arenaWall != null) arenaWall.SetActive(false);
        if (gate != null) gate.SetActive(false);
        if (goal != null) goal.SetActive(true);

        if (deathBurst != null)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-1.4f, 1.4f), Random.Range(-0.6f, 0.7f), 0f);
                Instantiate(deathBurst, transform.position + offset, Quaternion.identity);
            }
        }

        if (cameraFollow != null) cameraFollow.Shake(0.6f, 0.4f);
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        enabled = false;
    }

    void FireAimed()
    {
        if (player == null || bulletPrefab == null || muzzle == null) return;

        Vector2 aim = (Vector2)player.transform.position + new Vector2(0f, 0.1f) - (Vector2)muzzle.position;
        if (aim.sqrMagnitude < 0.01f) return;

        EnemyBullet bullet = Instantiate(bulletPrefab, muzzle.position, Quaternion.identity);
        bullet.Launch(aim);
    }

    void FireFan(int count, float spread)
    {
        if (player == null || bulletPrefab == null || muzzle == null) return;

        Vector2 aim = (Vector2)player.transform.position + new Vector2(0f, 0.1f) - (Vector2)muzzle.position;
        if (aim.sqrMagnitude < 0.01f) return;

        float baseAngle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
        for (int i = 0; i < count; i++)
        {
            float t = count == 1 ? 0.5f : i / (float)(count - 1);
            float angle = baseAngle + Mathf.Lerp(-spread, spread, t);
            float rad = angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            EnemyBullet bullet = Instantiate(bulletPrefab, muzzle.position, Quaternion.identity);
            bullet.Launch(dir);
        }
    }

    void DropBombs(int count)
    {
        if (bulletPrefab == null) return;

        for (int i = 0; i < count; i++)
        {
            float offset = count == 1 ? 0f : Mathf.Lerp(-1.1f, 1.1f, i / (float)(count - 1));
            Vector3 spawn = transform.position + new Vector3(offset, -0.85f, 0f);
            EnemyBullet bomb = Instantiate(bulletPrefab, spawn, Quaternion.identity);
            bomb.Launch(Vector2.down);
        }
    }
}
