using UnityEngine;
using UnityEngine.UI;

// End-of-level boss: a stationary armoured turret that wakes up when the player enters the
// arena, cycles aimed bursts and fan shots, and unlocks the goal flag when destroyed.
public class Boss : MonoBehaviour
{
    public int maxHealth = 60;
    public EnemyBullet bulletPrefab;
    public Transform muzzle;
    public Sprite idleSprite;
    public Sprite fireSprite;
    public SpriteBurst deathBurst;
    public GameObject goal;
    public GameObject gate;
    public GameObject arenaWall;
    public GameObject healthBarRoot;
    public Image healthFill;
    public float activationX = 166f;

    SpriteRenderer spriteRenderer;
    CameraFollow2D cameraFollow;
    PlayerController player;
    int health;
    bool activated;
    bool dead;
    float attackTimer = 1.4f;
    float burstTimer;
    int burstRemaining;
    int patternIndex;
    float fireTimer;
    float flashTimer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        cameraFollow = FindObjectOfType<CameraFollow2D>();
        health = maxHealth;
        if (healthBarRoot != null) healthBarRoot.SetActive(false);
    }

    void Update()
    {
        if (dead) return;

        player = PlayerController.Instance;
        if (player == null) return;

        if (!activated)
        {
            if (player.transform.position.x >= activationX) Activate();
            return;
        }

        // Face the player and mirror the muzzle with the sprite.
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

        if (fireTimer > 0f)
        {
            fireTimer -= Time.deltaTime;
            if (fireTimer <= 0f && spriteRenderer != null) spriteRenderer.sprite = idleSprite;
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
                if (patternIndex % 2 == 0)
                {
                    burstRemaining = phase2 ? 5 : 3;
                    burstTimer = 0f;
                }
                else
                {
                    FireFan(phase2 ? 7 : 5, phase2 ? 34f : 24f);
                }

                patternIndex++;
                attackTimer = phase2 ? 1.5f : 2.1f;
                fireTimer = 0.16f;
                if (spriteRenderer != null) spriteRenderer.sprite = fireSprite;
            }
        }

        if (healthFill != null) healthFill.fillAmount = Mathf.Clamp01((float)health / maxHealth);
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
        // Dormant until the player steps into the arena.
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
            for (int i = 0; i < 3; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-0.9f, 0.9f), Random.Range(-0.5f, 0.7f), 0f);
                Instantiate(deathBurst, transform.position + offset, Quaternion.identity);
            }
        }

        if (cameraFollow != null) cameraFollow.Shake(0.55f, 0.35f);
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
        bullet.Launch(aim.normalized);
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
}
