using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("Prefab quái")]
    public GameObject greenPrefab;
    public GameObject redPrefab;
    public GameObject purplePrefab;
    public GameObject bossPrefab;

    [Header("Cài đặt đợt")]
    public int totalWaves = 10;
    public float restTime = 10f;
    public float spawnDelay = 0.6f;

    public static float RestRemaining;   // UI đọc giá trị này
    public static bool Resting;

    Camera cam;

    void Start()
    {
        cam = Camera.main;
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        yield return new WaitForSeconds(2f);

        for (int wave = 1; wave <= totalWaves; wave++)
        {
            GameManager.Instance.SetWave(wave);

            foreach (var prefab in BuildWave(wave))
            {
                while (GameManager.Instance.State == GameState.Paused) yield return null;
                if (GameManager.Instance.State == GameState.Over) yield break;
                Instantiate(prefab, RandomEdgePosition(), Quaternion.identity);
                yield return new WaitForSeconds(spawnDelay);
            }

            // Chờ tiêu diệt hết quái
            yield return new WaitUntil(() => EnemyAI.AliveCount <= 0 || GameManager.Instance.State == GameState.Over);
            if (GameManager.Instance.State == GameState.Over) yield break;

            if (wave == totalWaves) yield break;

            // Nghỉ 10 giây + mở cửa hàng nâng cấp
            Resting = true;
            UIManager.Instance?.ShowShop(true);
            RestRemaining = restTime;
            while (RestRemaining > 0)
            {
                if (GameManager.Instance.State == GameState.Playing) RestRemaining -= Time.deltaTime;
                yield return null;
            }
            Resting = false;
            UIManager.Instance?.ShowShop(false);
        }
    }

    // Số lượng và loại quái tăng dần theo đợt
    List<GameObject> BuildWave(int wave)
    {
        var list = new List<GameObject>();
        int greens = 4 + wave * 2;
        int reds   = wave >= 3 ? wave - 1 : 0;
        int purples= wave >= 5 ? wave - 3 : 0;

        for (int i = 0; i < greens; i++)  list.Add(greenPrefab);
        for (int i = 0; i < reds; i++)    list.Add(redPrefab);
        for (int i = 0; i < purples; i++) list.Add(purplePrefab);

        if (wave == totalWaves) { list.Clear(); for (int i = 0; i < 6; i++) list.Add(greenPrefab); list.Add(bossPrefab); }

        // Trộn ngẫu nhiên
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        return list;
    }

    // Vị trí ngẫu nhiên ngay ngoài rìa màn hình
    Vector2 RandomEdgePosition()
    {
        float h = cam.orthographicSize + 1f;
        float w = cam.orthographicSize * cam.aspect + 1f;
        Vector2 c = cam.transform.position;
        switch (Random.Range(0, 4))
        {
            case 0:  return c + new Vector2(Random.Range(-w, w),  h);
            case 1:  return c + new Vector2(Random.Range(-w, w), -h);
            case 2:  return c + new Vector2( w, Random.Range(-h, h));
            default: return c + new Vector2(-w, Random.Range(-h, h));
        }
    }
}
