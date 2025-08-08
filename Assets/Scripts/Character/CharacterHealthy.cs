using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterHealthy : MonoBehaviour
{
    private float maxHealthy = 100;
    public float healthy = 100;

    public Slider healthySlider;

    // 扣除生命值并更新血条，生命归零时触发玩家死亡事件
    public void TakeDamage(int damage)
    {
        Debug.Log("受到伤害: " + damage);

        healthy -= damage;

        float healthPercent = Mathf.Clamp01((float)healthy / maxHealthy);
        healthySlider.value = healthPercent;

        if (healthy <= 0)
        {
            GameEvents.PlayerDie();
        }
    }
}
