using System;
using UnityEngine;

public class WeaponPickupRay : MonoBehaviour
{
    private float pickupDistance = 2.5f;
    public LayerMask pickupLayer;
    public Camera playerCamera;
    WeaponBackpack backpack;

    private GameObject lastTarget = null;

    public event Action<GameObject> OnShowObjectData;
    public event Action UnShowObjectData;

    // 初始化，获取武器背包组件
    private void Start()
    {
        backpack = GetComponent<WeaponBackpack>();
    }

    // 每帧发射射线检测可拾取物体，并处理拾取/销毁逻辑
    void Update()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, pickupDistance, pickupLayer))
        {
            GameObject currentTarget = hit.collider.gameObject;

            if (currentTarget != lastTarget)
            {
                OnShowObjectData?.Invoke(currentTarget);
                lastTarget = currentTarget;
            }

            if (currentTarget.layer == LayerMask.NameToLayer("WorldWeapon") &&
                Input.GetKeyDown(KeyCode.F) &&
                backpack != null)
            {
                backpack.PickUpWeapon(currentTarget);
                Debug.Log("已拾取武器：" + currentTarget.name);
            }
            else if (currentTarget.layer == LayerMask.NameToLayer("WorldProp"))
            {
                if (Input.GetKeyDown(KeyCode.F))
                {
                    Destroy(currentTarget);
                }
            }
        }
        else
        {
            if (lastTarget != null)
            {
                UnShowObjectData?.Invoke(); // 仅在离开目标时调用一次
                lastTarget = null;
            }
        }
    }
}

