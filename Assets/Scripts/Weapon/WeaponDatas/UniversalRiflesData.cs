using UnityEngine;

//储存特定武器的独特字段
[CreateAssetMenu(fileName = "UniversalRiflesData", menuName = "Weapon/WeaponDatas/UniversalRiflesData")]
public class UniversalRiflesData : ScriptableObject
{
    public string weaponName = "Gun";

    public GameObject prefab;//武器预制品

    public int damage = 20;//基础伤害

    public float fireRate = 500f;//基础射速

    public int maxAmmo = 30;//基础弹夹容量

    public int muzzleVelocity = 30;//枪口初速

    public GameObject bulletPrefab;//子弹预制品

    public float reloadTime = 3f;//换弹时间

    public Sprite sprite;//武器图片

}
