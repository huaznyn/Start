using System;
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SpawnGroup
{
    public Transform[] spawnPoints;
}

public class AreaTriggerDetector : MonoBehaviour
{
    public string targetTag = "Player";
    public List<SpawnGroup> spawnGroups = new List<SpawnGroup>();

    private bool hasTriggered = false;
    private int nextlevel = 0;

    public event Action OnAreaDone;
    public event Action OnTriggerEnterEvent;

    private HashSet<Enemy> spawnedEnemies = new HashSet<Enemy>();
    private BoxCollider enemyCollider;

    // 初始化获取碰撞器引用
    private void Start()
    {
        enemyCollider = GetComponent<BoxCollider>();
    }

    // 玩家进入触发区域时，触发敌人生成和事件广播
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag) && !hasTriggered)
        {
            hasTriggered = true;
            SpawnEnemy(nextlevel);

            OnTriggerEnterEvent?.Invoke();
            enemyCollider.enabled = false;
        }
    }

    // 按当前关卡生成敌人并通知敌人波次事件
    public void SpawnEnemy(int level)
    {
        if (level >= 0 && level < spawnGroups.Count)
        {
            Transform[] spawnPoints = spawnGroups[level].spawnPoints;

            foreach (Transform point in spawnPoints)
            {
                if (point != null)
                {
                    Enemy enemy = EnemyManager.Instance.CreateEnemy(point.position);
                    enemy.ownerArea = this;
                    spawnedEnemies.Add(enemy);
                }
            }

            bool isLastWave = (level == spawnGroups.Count - 1);
            GameEvents.BroadcastEnemyWave(level + 1, isLastWave);
            nextlevel++;
        }
    }

    // 敌人死亡时调用，管理敌人列表，控制下一波或区域完成逻辑
    public void OnEnemyDeath(Enemy deadEnemy)
    {
        spawnedEnemies.Remove(deadEnemy);

        if (spawnedEnemies.Count == 0)
        {
            if (nextlevel >= spawnGroups.Count)
            {
                Debug.Log("区域完成");
                DropsManager.Instance.SpawnKey(deadEnemy.transform.position);
                GameEvents.BroadcastAreaCompleted();
                OnAreaDone?.Invoke();
            }
            else
            {
                SpawnEnemy(nextlevel);
            }
        }
    }
}
