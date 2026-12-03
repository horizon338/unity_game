using UnityEngine;

// Desert flying trooper: hovers on a sine wave, drifts toward nearby players and fires aimed
// shots. It ignores terrain and passes through the player, so only its bullets threaten.
public class FlyingEnemy : MonoBehaviour
{
    public int maxHealth = 3;
    public EnemyBullet bulletPrefab;
    public Transform muzzle;
    public float fireRange = 9f;
    public float fireInterval = 2.4f;
    public float hoverAmplitude = 1.2f;
    public float hoverSpeed = 1.8f;
    public float driftSpeed = 1.6f;
    public float patrolRange = 2.5f;
    public SpriteBurst deathBurst;
    public Transform healthFill;

    SpriteRenderer spriteRenderer;
    Sprite[] frames;
    int health;
    Vector2 origin;
    float phase;
    float nextFireTime;
    int frameIndex;
    float frameTimer;
    float flashTimer;
    float fullBarScale;
    float fullBarWidth;
    int facing = 1;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        origin = transform.position;
        phase = Random.Range(0f, Mathf.PI * 2f);
        health = maxHealth;
        nextFireTime = Time.time + Random.Range(0.8f, fireInterval);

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

    public void SetFrames(Sprite[] f)
    {
        frames = f;
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (frames != null && frames.Length > 0 && spriteRenderer != null) spriteRenderer.sprite = frames[0];
    }

    void Update()
    {
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f && spriteRenderer != null) spriteRenderer.color = Color.white;
        }

        PlayerController player = PlayerController.Instance;
        float t = Time.time * hoverSpeed + phase;

        Vector2 pos = transform.position;
        pos.y = origin.y + Mathf.Sin(t) * hoverAmplitude;
        float desiredX = origin.x;
        if (player != null)
        {
            float playerX = player.transform.position.x;
            if (Mathf.Abs(playerX - origin.x) <= fireRange)
                desiredX = origin.x + Mathf.Clamp((playerX - origin.x) * 0.5f, -patrolRange, patrolRange);
            facing = playerX >= pos.x ? 1 : -1;
        }
        pos.x = Mathf.MoveTowards(pos.x, desiredX, driftSpeed * Time.deltaTime);
        transform.position = pos;

        if (spriteRenderer != null) spriteRenderer.flipX = facing < 0;
        if (muzzle != null)
        {
            Vector3 p = muzzle.localPosition;
            p.x = Mathf.Abs(p.x) * facing;
            muzzle.localPosition = p;
        }

        if (frames != null && frames.Length > 1)
        {
            frameTimer += Time.deltaTime;
            if (frameTimer >= 0.12f)
            {
                frameTimer = 0f;
                frameIndex = (frameIndex + 1) % frames.Length;
                if (spriteRenderer != null) spriteRenderer.sprite = frames[frameIndex];
            }
        }

        if (player != null && bulletPrefab != null && muzzle != null
            && Vector2.Distance(transform.position, player.transform.position) <= fireRange
            && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireInterval * Random.Range(0.85f, 1.2f);
            Vector2 aim = (Vector2)player.transform.position + new Vector2(0f, 0.1f) - (Vector2)muzzle.position;
            if (aim.sqrMagnitude < 0.01f) return;

            EnemyBullet bullet = Instantiate(bulletPrefab, muzzle.position, Quaternion.identity);
            bullet.Launch(aim);
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        RefreshBar();
        if (health > 0)
        {
            flashTimer = 0.08f;
            if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 0.55f, 0.55f);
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
