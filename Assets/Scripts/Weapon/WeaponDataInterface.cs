using UnityEngine;

/// <summary>
/// 武器数据接口，定义获取武器属性的方法
/// </summary>
public interface WeaponDataInterface
{
    /// <summary>获取武器基础伤害</summary>
    int GetDamage();

    /// <summary>获取射击速率（每分钟射击次数）</summary>
    float GetFireRate();

    /// <summary>获取弹夹容量（最大弹药数）</summary>
    int GetMaxAmmo();

    /// <summary>获取枪口初速（子弹飞出速度）</summary>
    float GetMuzzleVelocity();

    /// <summary>获取换弹时间（秒）</summary>
    float GetReloadTime();

    /// <summary>获取武器图标精灵</summary>
    Sprite GetSprite();

    /// <summary>获取武器名称</summary>
    string GetName();
}

