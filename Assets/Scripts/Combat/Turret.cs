using UnityEngine;

// Stationary emplacement: turns toward the player, fires short aimed bursts, and is tougher
// than a soldier. Its health bar is a child transform so it stays above the turret.
public class Turret : MonoBehaviour
{
    public int maxHealth = 8;
    public EnemyBullet bulletPrefab;
    public Transform muzzle;
    public MuzzleFlash muzzleFlash;
    public Transform healthFill;
    public SpriteBurst deathBurst;
    public float fireRange = 11f;
    public float fireInterval = 2.4f;
    public int burstCount = 2;

    SpriteRenderer spriteRenderer;
    PlayerController player;
    int health;
    int facing = 1;
    int burstRemaining;
    float burstTimer;
    float nextFireTime;
    float flashTimer;
    float fullBarScale;
    float fullBarWidth;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        health = maxHealth;
        nextFireTime = Time.time + Random.Range(0.8f, 1.4f);

        if (healthFill != null)
        {
            fullBarScale = healthFill.localScale.x;
            SpriteRenderer fillRenderer = healthFill.GetComponent<SpriteRenderer>();
            float spriteWidth = fillRenderer != null && fillRenderer.sprite != null
                ? fillRenderer.sprite.bounds.size.x
                : 0.5f;
            fullBarWidth = fullBarScale * spriteWidth;
        }
    }

    void Update()
    {
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f && spriteRenderer != null) spriteRenderer.color = Color.white;
        }

        player = PlayerController.Instance;
        if (player != null)
        {
            bool right = player.transform.position.x >= transform.position.x;
            facing = right ? 1 : -1;
            if (spriteRenderer != null) spriteRenderer.flipX = !right;
            if (muzzle != null)
            {
                Vector3 p = muzzle.localPosition;
                p.x = Mathf.Abs(p.x) * facing;
                muzzle.localPosition = p;
            }

            float distance = Vector2.Distance(transform.position, player.transform.position);
            if (distance <= fireRange && burstRemaining <= 0 && Time.time >= nextFireTime)
            {
                burstRemaining = burstCount;
                burstTimer = 0f;
                nextFireTime = Time.time + fireInterval * Random.Range(0.85f, 1.2f);
            }
        }

        if (burstRemaining > 0)
        {
            burstTimer -= Time.deltaTime;
            if (burstTimer <= 0f)
            {
                FireAimed();
                burstRemaining--;
                burstTimer = 0.14f;
            }
        }
    }

    void FireAimed()
    {
        if (player == null || bulletPrefab == null || muzzle == null) return;

        Vector2 aim = (Vector2)player.transform.position + new Vector2(0f, 0.1f) - (Vector2)muzzle.position;
        if (aim.sqrMagnitude < 0.01f) return;

        EnemyBullet bullet = Instantiate(bulletPrefab, muzzle.position, Quaternion.identity);
        bullet.Launch(aim);
        if (muzzleFlash != null) muzzleFlash.Play();
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0) return;

        health -= amount;
        if (health > 0)
        {
            flashTimer = 0.08f;
            if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 0.55f, 0.55f);
            RefreshBar();
            return;
        }

        ScoreSystem.Add(10);
        if (deathBurst != null) Instantiate(deathBurst, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    void RefreshBar()
    {
        if (healthFill == null || fullBarWidth <= 0f) return;

        float fraction = Mathf.Clamp01((float)health / Mathf.Max(1, maxHealth));
        Vector3 scale = healthFill.localScale;
        scale.x = fullBarScale * fraction;
        healthFill.localScale = scale;

        Vector3 position = healthFill.localPosition;
        position.x = -fullBarWidth * 0.5f * (1f - fraction);
        healthFill.localPosition = position;
        healthFill.gameObject.SetActive(fraction > 0f);
    }
}
