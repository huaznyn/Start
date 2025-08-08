using System.Collections.Generic;
using UnityEngine;
using System;

//武器背包类
public class WeaponBackpack : MonoBehaviour
{
    public Transform weaponHolder;

    public GameObject[] playerWeapons = new GameObject[2];
    public int weaponIndex = -1;

    public WeaponInterface[] currentWeapon = new WeaponInterface[2];
    public WeaponDataInterface[] currentWeaponData = new WeaponDataInterface[2];
    public Transform currentFirePoint;// 缓存当前武器开火位置

    private Ray fireRay;
    public Camera playerCamera;

    public event Action OnChangeWeapon;
    public event Action BeforeChangeWeapon;
    public event Action OnDropWeapon;
    public event Action<float> OnWeaponReload;

    private void Start()
    {
        GameObject startWeapon = WeaponManager.Instance.SpawnRandomGun(Vector3.zero);
        PickUpWeapon(startWeapon);
    }
    void Update()
    {
        // 检测射线
        fireRay = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));


        if (Input.GetButton("Fire1") && currentWeapon != null)
        {
            Attck(fireRay);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (weaponIndex >= 0)
            {
                float reloadTime = currentWeaponData[weaponIndex].GetReloadTime();
                OnWeaponReload?.Invoke(reloadTime);
                currentWeapon[weaponIndex].Reload();
            }

        }
        if (Input.GetKeyDown(KeyCode.G))
        {
            DropWeapon(weaponIndex);
        }

        for (int i = 0; i < playerWeapons.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                EquipWeapon(i);
        }
    }

    void Attck(Ray ray)
    {
        if (currentWeapon == null || currentFirePoint == null) return;

        Vector3 hitPoint;

        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            hitPoint = hit.point;
        }
        else
        {
            // 如果没有命中任何物体，设置命中点为射线方向上的 100 米处
            hitPoint = ray.origin + ray.direction * 100f;
        }
        Vector3 dir = (hitPoint - currentFirePoint.position).normalized;

        currentWeapon[weaponIndex].Fire(dir);

        Debug.DrawRay(currentFirePoint.position, dir * 100f, Color.blue, 1f);
    }

    //拾取武器的方法
    public void PickUpWeapon(GameObject weaponObject)
    {
        weaponObject.transform.SetParent(weaponHolder);//设置武器父对象为挂载点
        weaponObject.transform.localPosition = Vector3.zero;//重置位置0
        weaponObject.transform.localRotation = Quaternion.identity;//重置旋转0
        weaponObject.transform.localScale = Vector3.one;//重置缩放1
        weaponObject.layer = LayerMask.NameToLayer("Weapon");//设置layer
        //关闭碰撞体
        Collider col = weaponObject.GetComponent<Collider>();
        if (col) col.enabled = false;
        //关闭刚体
        Rigidbody rb = weaponObject.GetComponent<Rigidbody>();
        if (rb) rb.isKinematic = true;

        if (playerWeapons[0] != null && playerWeapons[1] != null)
        {
            DropWeapon(weaponIndex);
        }

        //装备武器的逻辑
        for (int i = 0; i < playerWeapons.Length; i++)
        {
            if (playerWeapons[i] == null)
            {
                playerWeapons[i] = weaponObject;
                currentWeapon[i] = playerWeapons[i].GetComponent<WeaponInterface>();
                currentWeaponData[i] = playerWeapons[i].GetComponent<WeaponDataInterface>();
                EquipWeapon(i);
                break;
            }
        }
    }

    //装备武器的方法
    public void EquipWeapon(int index)
    {
        if (playerWeapons[index] == null)
        {
            return;
        }
        for (int i = 0; i < playerWeapons.Length; i++)
        {
            if (playerWeapons[i] != null)
                playerWeapons[i].SetActive(i == index);
        }

        weaponIndex = index;

        BeforeChangeWeapon?.Invoke();

        currentFirePoint = playerWeapons[index].transform.Find("FirePoint");

        OnChangeWeapon?.Invoke();

        Debug.Log($"切换到武器{index + 1}");
    }
    // 丢弃指定索引的武器
    public void DropWeapon(int index)
    {
        if (index < 0 || index >= playerWeapons.Length || playerWeapons[index] == null)
            return;

        GameObject weaponToDrop = playerWeapons[index];

        // 从背包中移除
        playerWeapons[index] = null;
        currentWeapon[index] = null;
        currentWeaponData[index] = null;

        OnDropWeapon?.Invoke();
        // 如果丢弃的是当前装备的武器
        if (index == weaponIndex)
        {
            // 查找是否还有其他可用武器
            bool foundOtherWeapon = false;
            for (int i = 0; i < playerWeapons.Length; i++)
            {
                if (playerWeapons[i] != null)
                {
                    EquipWeapon(i);
                    foundOtherWeapon = true;
                    break;
                }
            }

            // 没有其他武器，重置状态
            if (!foundOtherWeapon)
            {
                weaponIndex = -1;
                currentFirePoint = null;
            }
        }

        // 解除父子关系
        weaponToDrop.transform.SetParent(null);

        // 启用碰撞体
        Collider col = weaponToDrop.GetComponent<Collider>();
        if (col) col.enabled = true;

        // 启用刚体
        Rigidbody rb = weaponToDrop.GetComponent<Rigidbody>();
        if (rb)
        {
            rb.isKinematic = false;
            rb.AddForce(playerCamera.transform.forward * 3f + Vector3.up * 2f, ForceMode.Impulse);
        }

        // 设置 Layer（用于不与玩家/敌人碰撞）
        weaponToDrop.layer = LayerMask.NameToLayer("WorldWeapon");

        // 强行将丢弃后的武器x、z轴旋转归0
        Vector3 euler = weaponToDrop.transform.eulerAngles;
        weaponToDrop.transform.rotation = Quaternion.Euler(0f, euler.y, 0f);
        weaponToDrop.transform.localScale = Vector3.one;

        Debug.Log($"已丢弃武器 {index + 1}");
    }
}

