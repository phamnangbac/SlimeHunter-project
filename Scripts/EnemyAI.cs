using UnityEngine;

public enum EnemyType { Green, Red, Purple, Boss }

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    public EnemyType type;
    public float moveSpeed = 2f;
    public int contactDamage = 5;
    public int scoreValue = 10;

    [Header("Slime tím (bắn xa)")]
    public GameObject enemyBulletPrefab;
    public float shootInterval = 2f;
    public float keepDistance = 5f;
    public int bulletDamage = 8;

    [Header("Slime đỏ (lao)")]
    public float dashSpeedMultiplier = 2.5f;
    public float dashInterval = 3f;
    public float dashDuration = 0.6f;

    [Header("Boss (triệu hồi)")]
    public GameObject minionPrefab;
    public float summonInterval = 5f;
    public int summonCount = 3;

    [Header("Vật phẩm rơi")]
    public GameObject heartPrefab;
    public GameObject goldPrefab;
    public GameObject specialAmmoPrefab;
    [Range(0, 1)] public float heartChance = 0.1f;
    [Range(0, 1)] public float goldChance = 0.6f;
    [Range(0, 1)] public float specialChance = 0.05f;

    public static int AliveCount;

    Rigidbody2D rb;
    Health health;
    Transform player;
    float nextShoot, nextDash, dashEnd, nextSummon;
    bool counted;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
    }

    void Start()
    {
        player = PlayerController.Instance != null ? PlayerController.Instance.transform : null;
        health.OnDeath += Die;
        AliveCount++; counted = true;
        nextShoot = Time.time + shootInterval;
        nextDash = Time.time + dashInterval;
        nextSummon = Time.time + summonInterval;
    }

    void OnDestroy() { if (counted) AliveCount--; }

    void FixedUpdate()
    {
        if (player == null || GameManager.Instance.State != GameState.Playing) { rb.velocity = Vector2.zero; return; }

        Vector2 toPlayer = (Vector2)player.position - rb.position;
        float dist = toPlayer.magnitude;
        Vector2 dir = toPlayer.normalized;
        float speed = moveSpeed;

        switch (type)
        {
            case EnemyType.Red:
                if (Time.time >= nextDash) { nextDash = Time.time + dashInterval; dashEnd = Time.time + dashDuration; }
                if (Time.time < dashEnd) speed *= dashSpeedMultiplier;
                break;

            case EnemyType.Purple:
                if (dist < keepDistance) dir = -dir * 0.5f;          // lùi nhẹ
                else if (dist < keepDistance + 1f) dir = Vector2.zero; // đứng bắn
                if (Time.time >= nextShoot && dist < keepDistance + 3f)
                {
                    nextShoot = Time.time + shootInterval;
                    ShootAtPlayer();
                }
                break;

            case EnemyType.Boss:
                if (Time.time >= nextSummon) { nextSummon = Time.time + summonInterval; Summon(); }
                break;
        }

        rb.velocity = dir * speed;
        if (toPlayer.sqrMagnitude > 0.01f)
            transform.right = toPlayer;
    }

    void ShootAtPlayer()
    {
        if (enemyBulletPrefab == null) return;
        Vector2 d = (Vector2)player.position - (Vector2)transform.position;
        float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
        var go = Instantiate(enemyBulletPrefab, transform.position, Quaternion.Euler(0, 0, ang));
        var b = go.GetComponent<Bullet>();
        b.fromEnemy = true; b.damage = bulletDamage; b.speed = 6f;
    }

    void Summon()
    {
        if (minionPrefab == null) return;
        for (int i = 0; i < summonCount; i++)
        {
            Vector2 off = Random.insideUnitCircle.normalized * 1.5f;
            Instantiate(minionPrefab, (Vector2)transform.position + off, Quaternion.identity);
        }
    }

    void OnCollisionStay2D(Collision2D c)
    {
        if (c.collider.CompareTag("Player"))
            c.collider.GetComponent<Health>()?.TakeDamage(contactDamage);
    }

    void Die()
    {
        GameManager.Instance.AddScore(scoreValue);
        TryDrop(heartPrefab, heartChance);
        TryDrop(goldPrefab, goldChance);
        TryDrop(specialAmmoPrefab, specialChance);

        if (type == EnemyType.Boss) GameManager.Instance.GameOver(true);
        Destroy(gameObject);
    }

    void TryDrop(GameObject prefab, float chance)
    {
        if (prefab != null && Random.value < chance)
            Instantiate(prefab, transform.position + (Vector3)Random.insideUnitCircle * 0.4f, Quaternion.identity);
    }
}
