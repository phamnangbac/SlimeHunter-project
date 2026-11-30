using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public int damage = 10;
    public bool fromEnemy;
    public bool pierce;          // đạn đặc biệt: xuyên quái
    public float lifeTime = 3f;

    void Start()
    {
        var rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.isKinematic = true;
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Wall")) { Destroy(gameObject); return; }

        if (fromEnemy && other.CompareTag("Player"))
        {
            other.GetComponent<Health>()?.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (!fromEnemy && other.CompareTag("Enemy"))
        {
            other.GetComponent<Health>()?.TakeDamage(damage);
            if (!pierce) Destroy(gameObject);
        }
    }

    void OnBecameInvisible() { Destroy(gameObject); }
}
