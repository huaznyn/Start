using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public AreaTriggerDetector ownerArea;

    [Header("生命值")]
    public int maxHealth = 100;
    private int currentHealth;

    private HealthBar healthBar;
    private bool hasShownHealthBar = false;

    private EnemyMove enemyMove;

    // 初始化敌人血量与血条
    private void Start()
    {
        enemyMove = GetComponent<EnemyMove>();

        currentHealth = maxHealth;

        GameObject bar = Instantiate(EnemyManager.Instance.healthBarPrefab, transform);
        bar.transform.localPosition = new Vector3(0, 1.3f, 0);
        bar.transform.localRotation = Quaternion.identity;
        bar.transform.localScale = Vector3.one * 0.01f;

        healthBar = bar.GetComponent<HealthBar>();
        healthBar.Setup();

        bar.SetActive(false);
    }

    // 敌人受到伤害，更新血条，死亡时触发死亡逻辑
    public void TakeDamage(int damage)
    {
        Debug.Log("造成伤害: " + damage);
        currentHealth -= damage;

        // 第一次受伤，激活血条
        if (!hasShownHealthBar && healthBar != null)
        {
            hasShownHealthBar = true;
            healthBar.gameObject.SetActive(true);
        }

        if (healthBar != null)
        {
            float healthPercent = Mathf.Clamp01((float)currentHealth / maxHealth);
            healthBar.SetHealth(healthPercent);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // 敌人死亡逻辑：通知区域、销毁血条、播放死亡动画、掉落物品
    private void Die()
    {
        ownerArea?.OnEnemyDeath(this); // 通知所属区域
        if (healthBar != null)
            Destroy(healthBar.gameObject);
        enemyMove.Die();
        DropsManager.Instance.DropWeapon(transform.position);
        Destroy(gameObject, 3f);
    }
}
