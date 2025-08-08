using UnityEngine;

public class DropsManager : MonoBehaviour
{
    public static DropsManager Instance;

    [Header("钥匙预制体")]
    public GameObject keyPrefab;

    // 单例模式初始化
    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    // 生成钥匙掉落，施加向上冲力
    public void SpawnKey(Vector3 position)
    {
        if (keyPrefab != null)
        {
            GameObject key = Instantiate(keyPrefab, position, keyPrefab.transform.rotation);

            Rigidbody rb = key.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(Vector3.up * 5f, ForceMode.Impulse);
            }
            else
            {
                Debug.LogWarning("钥匙预制体上没有 Rigidbody 组件，无法施加力！");
            }
        }
        else
        {
            Debug.LogWarning("未在 DropsManager 中分配钥匙预制体！");
        }
    }

    // 按概率生成武器掉落，施加向上冲力
    public void DropWeapon(Vector3 position)
    {
        float dropChance = 0.3f;

        if (Random.value > dropChance)
        {
            return;
        }

        GameObject weapon = WeaponManager.Instance.SpawnRandomGun(position);
        Rigidbody rb = weapon.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(Vector3.up * 5f, ForceMode.Impulse);
        }
        else
        {
            Debug.LogWarning("武器预制体上没有 Rigidbody 组件，无法施加力！");
        }
    }
}

