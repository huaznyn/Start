using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDate : MonoBehaviour
{
    public int damage;//基础伤害
    public float speed;//子弹速度

    // 初始化子弹数据
    public void Initialize(int damage, float speed)
    {
        this.damage = damage;
        this.speed = speed;
    }
}
