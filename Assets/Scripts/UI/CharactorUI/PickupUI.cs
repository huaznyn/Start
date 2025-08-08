using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PickupUI : MonoBehaviour
{
    public int damage;
    public float fireRate;
    public int maxAmmo;
    public float muzzleVelocity;
    public float reloadTime;
    public string weaponName;
    public Sprite sprite;

    public TMP_Text dataText;
    public TMP_Text weaponNameText;
    public Image weaponImage;

    // 根据传入的武器数据接口更新UI显示武器信息
    public void ShowWeaponData(WeaponDataInterface weaponData)
    {
        damage = weaponData.GetDamage();
        fireRate = weaponData.GetFireRate();
        maxAmmo = weaponData.GetMaxAmmo();
        muzzleVelocity = weaponData.GetMuzzleVelocity();
        reloadTime = weaponData.GetReloadTime();
        weaponName = weaponData.GetName();
        sprite = weaponData.GetSprite();

        weaponImage.sprite = sprite;
        weaponNameText.text = weaponName;
        dataText.text =
            $"基础伤害：{damage}\n" +
            $"弹夹容量：{maxAmmo}\n" +
            $"射击速率：{fireRate} RPM\n" +
            $"枪口初速：{muzzleVelocity} m/s\n" +
            $"换弹时间：{reloadTime} 秒";
    }
}
