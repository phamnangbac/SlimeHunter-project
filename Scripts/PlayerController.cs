using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class PlayerController : MonoBehaviour
{
    [Header("Di chuyển")]
    public float moveSpeed = 5f;

    [Header("Bắn")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireCooldown = 0.4f;
    public int bulletDamage = 10;
    public AudioClip shootSfx;

    [Header("Đạn đặc biệt")]
    public float specialDuration = 10f;

    public Health health { get; private set; }

    Rigidbody2D rb;
    Camera cam;
    Vector2 input;
    float nextFire;
    float specialUntil;
    AudioSource audioSrc;

    public static PlayerController Instance { get; private set; }

    void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        audioSrc = GetComponent<AudioSource>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        health.invincibleTime = 1f;
        cam = Camera.main;
    }

    void Start() { health.OnDeath += () => GameManager.Instance.GameOver(false); }

    void Update()
    {
        if (GameManager.Instance.State != GameState.Playing) return;

        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
        input = Vector2.ClampMagnitude(input, 1f);

        // Quay mặt về phía chuột (sprite mặc định hướng sang phải)
        Vector3 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = mouse - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        if (Input.GetMouseButton(0) && Time.time >= nextFire)
        {
            nextFire = Time.time + fireCooldown;
            Shoot();
        }
    }

    void FixedUpdate()
    {
        if (GameManager.Instance.State != GameState.Playing) return;
        rb.MovePosition(rb.position + input * moveSpeed * Time.fixedDeltaTime);
    }

    void Shoot()
    {
        Transform p = firePoint != null ? firePoint : transform;
        bool special = Time.time < specialUntil;
        float[] angles = special ? new[] { -15f, 0f, 15f } : new[] { 0f };

        foreach (float a in angles)
        {
            var go = Instantiate(bulletPrefab, p.position, p.rotation * Quaternion.Euler(0, 0, a));
            var b = go.GetComponent<Bullet>();
            b.damage = bulletDamage;
            b.fromEnemy = false;
            b.pierce = special;
        }
        if (shootSfx != null && audioSrc != null) audioSrc.PlayOneShot(shootSfx);
    }

    // ---- Nâng cấp & vật phẩm ----
    public void ActivateSpecialAmmo() { specialUntil = Time.time + specialDuration; }
    public void UpgradeDamage()   { bulletDamage += 5; }
    public void UpgradeFireRate() { fireCooldown = Mathf.Max(0.1f, fireCooldown - 0.05f); }
    public void UpgradeMaxHealth(){ health.IncreaseMax(20); }
    public void UpgradeSpeed()    { moveSpeed += 0.5f; }
}
