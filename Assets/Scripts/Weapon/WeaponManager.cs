using System;
using System.Collections.Generic;
using UnityEngine;

public enum WeaponType
{
    UniversalRifles1,
    UniversalRifles2,
    UniversalRifles3,
    UniversalRifles4,
}

[Serializable]
public class WeaponEntry
{
    public WeaponType type;
    public List<ScriptableObject> dataList; // 存储多个 ScriptableObject（各种武器数据）
    public List<GameObject> weaponPrefab;
}


public class WeaponManager : MonoBehaviour
{
    public static WeaponManager Instance;

    // 武器数据库：每种类型对应多个数据和预制体
    public List<WeaponEntry> weaponDatabase;

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// 根据类型和数据创建武器实例
    /// </summary>
    public GameObject CreateWeaponInstance(WeaponType type, ScriptableObject data)
    {
        if (data == null) return null;

        GameObject weaponGO = null;

        switch (type)
        {
            case WeaponType.UniversalRifles1:
            case WeaponType.UniversalRifles2:
            case WeaponType.UniversalRifles3:
            case WeaponType.UniversalRifles4:
                var rifleData = data as UniversalRiflesData;
                if (rifleData == null) return null;

                // 实例化武器预制体
                weaponGO = Instantiate(rifleData.prefab);

                // 初始化武器数据
                weaponGO.GetComponent<UniversalRifles>()?.InitializeData(rifleData);

                // 启用碰撞体和物理刚体
                weaponGO.GetComponent<Collider>().enabled = true;
                weaponGO.GetComponent<Rigidbody>().isKinematic = false;

                // 设置层为“WorldWeapon”，方便识别与交互
                weaponGO.layer = LayerMask.NameToLayer("WorldWeapon");
                break;
        }

        return weaponGO;
    }

    /// <summary>
    /// 随机生成武器，放置在指定位置
    /// </summary>
    public GameObject SpawnRandomGun(Vector3 position)
    {
        if (weaponDatabase == null || weaponDatabase.Count == 0)
            return null;

        // 随机选一个武器类型
        WeaponEntry entry = weaponDatabase[UnityEngine.Random.Range(0, weaponDatabase.Count)];

        if (entry.dataList == null || entry.dataList.Count == 0)
            return null;

        // 随机选一个该类型的数据
        ScriptableObject data = entry.dataList[UnityEngine.Random.Range(0, entry.dataList.Count)];

        // 创建实例
        GameObject weapon = CreateWeaponInstance(entry.type, data);

        if (weapon != null)
            weapon.transform.position = position;

        return weapon;
    }
}



