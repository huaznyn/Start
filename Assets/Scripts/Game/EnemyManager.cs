using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;

    public GameObject[] enemyPrefabs;
    private List<GameObject> enemyObjects = new List<GameObject>();

    public GameObject healthBarPrefab;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // 在指定位置生成随机敌人，返回Enemy组件引用
    public Enemy CreateEnemy(Vector3 position)
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogWarning("EnemyManager: 没有敌人预制体可以生成！");
            return null;
        }

        int index = UnityEngine.Random.Range(0, enemyPrefabs.Length);
        GameObject enemyPrefab = enemyPrefabs[index];

        GameObject enemyInstance = Instantiate(enemyPrefab, position, Quaternion.identity);
        enemyObjects.Add(enemyInstance);

        Enemy enemy = enemyInstance.GetComponent<Enemy>();
        return enemy;
    }
}

