using UnityEngine;

// Gắn vào một GameObject trong Scene, nối các Button OnClick tới các hàm Buy...
public class UpgradeShop : MonoBehaviour
{
    public int damageCost = 30, fireRateCost = 30, healthCost = 40, speedCost = 25;
    public float costGrowth = 1.5f;     // mỗi lần mua giá tăng 50%

    public void BuyDamage()   { TryBuy(ref damageCost,   p => p.UpgradeDamage()); }
    public void BuyFireRate() { TryBuy(ref fireRateCost, p => p.UpgradeFireRate()); }
    public void BuyHealth()   { TryBuy(ref healthCost,   p => p.UpgradeMaxHealth()); }
    public void BuySpeed()    { TryBuy(ref speedCost,    p => p.UpgradeSpeed()); }

    void TryBuy(ref int cost, System.Action<PlayerController> apply)
    {
        if (!WaveManager.Resting) return;                       // chỉ mua giữa các đợt
        if (!GameManager.Instance.SpendGold(cost)) return;
        apply(PlayerController.Instance);
        cost = Mathf.CeilToInt(cost * costGrowth);
    }
}
