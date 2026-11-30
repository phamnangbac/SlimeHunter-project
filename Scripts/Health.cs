using System;
using UnityEngine;

// Hệ thống máu dùng chung cho Player và Enemy
public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public float invincibleTime = 0f;      // Player: 1 giây, Enemy: 0
    public int Current { get; private set; }

    public event Action<int, int> OnChanged;   // (hiện tại, tối đa)
    public event Action OnDeath;

    float lastHitTime = -999f;
    bool dead;

    void Awake() { Current = maxHealth; }
    void Start() { OnChanged?.Invoke(Current, maxHealth); }

    public void TakeDamage(int amount)
    {
        if (dead || Time.time - lastHitTime < invincibleTime) return;
        lastHitTime = Time.time;
        Current = Mathf.Max(0, Current - amount);
        OnChanged?.Invoke(Current, maxHealth);
        StartCoroutine(Flash());
        if (Current == 0) { dead = true; OnDeath?.Invoke(); }
    }

    public void Heal(int amount)
    {
        if (dead) return;
        Current = Mathf.Min(maxHealth, Current + amount);
        OnChanged?.Invoke(Current, maxHealth);
    }

    public void IncreaseMax(int amount)
    {
        maxHealth += amount;
        Current += amount;
        OnChanged?.Invoke(Current, maxHealth);
    }

    System.Collections.IEnumerator Flash()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr == null) yield break;
        Color old = Color.white;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.08f);
        if (sr != null) sr.color = old;
    }
}
