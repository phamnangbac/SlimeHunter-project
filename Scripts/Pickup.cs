using UnityEngine;

public enum PickupType { Heart, Gold, SpecialAmmo }

[RequireComponent(typeof(Collider2D))]
public class Pickup : MonoBehaviour
{
    public PickupType type;
    public int value = 10;       // Tim: máu hồi, Vàng: số vàng
    public float lifeTime = 10f;

    void Start()
    {
        GetComponent<Collider2D>().isTrigger = true;
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        switch (type)
        {
            case PickupType.Heart:       other.GetComponent<Health>()?.Heal(value); break;
            case PickupType.Gold:        GameManager.Instance.AddGold(value); break;
            case PickupType.SpecialAmmo: other.GetComponent<PlayerController>()?.ActivateSpecialAmmo(); break;
        }
        Destroy(gameObject);
    }
}
