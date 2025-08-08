using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UniversalRifles : WeaponBase<UniversalRiflesData> , WeaponInterface , WeaponDataInterface
{
    public Transform firePoint;

    public string weaponName = "Gun";
    public int damage;//基础伤害
    public float fireRate;//基础射速 每分钟
    public int maxAmmo;//基础弹夹容量
    public float muzzleVelocity;//枪口初速
    public float reloadTime;//换弹时间

    public float lastFireTime = 0f;
    public int ammo;//当前弹药

    public bool isReload = false;

    public GameObject bulletPrefab;//子弹预制体

    public Sprite sprite;//武器图片

    public event Action OnAmmoChanged;
    public event Action<float> OnReloadMag;


    //初始化时将不同的数据传入武器
    public override void InitializeData(UniversalRiflesData data)
    {
        base.InitializeData(data);
        damage = weaponData.damage;
        fireRate = weaponData.fireRate;
        maxAmmo = weaponData.maxAmmo;
        ammo = maxAmmo;
        bulletPrefab = weaponData.bulletPrefab;
        muzzleVelocity = weaponData.muzzleVelocity;
        reloadTime = weaponData.reloadTime;
        sprite = weaponData.sprite;
        weaponName = weaponData.weaponName;

        Debug.Log("UniversalRifles的InitializeData被调用了");
    }
    //开火特效
    public override void Fire(Vector3 direction)
    {
        if (ammo <= 0) return;

        if (Time.time - lastFireTime < 60f / fireRate) return;

        ammo--;

        OnAmmoChanged?.Invoke();

        lastFireTime = Time.time;

        //生成枪焰
        CreateFlame();
        CreateBullet(direction);
    }
    //枪焰的方法
    public override void CreateFlame()
    {
        AudioManager.Instance.PlayOnFireMusic();
    }
    //生成子弹的方法
    public override void CreateBullet(Vector3 direction)
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = GameObject.Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(direction));

        BulletDate bulletData = bullet.GetComponent<BulletDate>();
        if (bulletData != null)
        {
            bulletData.Initialize(damage, muzzleVelocity);
        }
    }
    public void Reload()
    {
        StartCoroutine(ReloadMag());
    }
    public IEnumerator ReloadMag()
    {
        OnReloadMag?.Invoke(GetMaxAmmo());
           isReload = true;
        yield return new WaitForSeconds(reloadTime);
        ammo = maxAmmo;
        OnAmmoChanged?.Invoke();
        isReload = false;
        Debug.Log("换弹完成！");
    }
    public int GetAmmo() => ammo;
    public int GetDamage() => damage;
    public float GetFireRate() => fireRate;
    public int GetMaxAmmo() => maxAmmo;
    public float GetMuzzleVelocity() => muzzleVelocity;
    public float GetReloadTime() => reloadTime;
    public string GetName() => weaponName;
    public Sprite GetSprite() => sprite;
}
