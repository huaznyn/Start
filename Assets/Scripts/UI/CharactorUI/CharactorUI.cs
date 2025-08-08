using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CharactorUI : MonoBehaviour
{
    public WeaponUI weaponUI;
    public PickupUI pickupUI;
    public WeaponBackpack weaponBackpack;
    public WeaponPickupRay pickupRay;
    public Crosshair crosshair;

    // 初始化武器UI显示，清空图标和弹药文本
    public void Awake()
    {
        for (int i = 0; i < 2; i++)
        {
            weaponUI.weaponImage[i].sprite = null;
            weaponUI.weaponImage[i].color = Color.clear;
            weaponUI.magText[i].text = "";
        }
    }

    // 订阅事件，初始化背包与拾取组件，设置UI回调
    private void Start()
    {
        weaponBackpack = gameObject.GetComponent<WeaponBackpack>();
        pickupRay = gameObject.GetComponent<WeaponPickupRay>();

        weaponBackpack.BeforeChangeWeapon += BeforeChangeWeaponUIAction;
        weaponBackpack.OnChangeWeapon += OnChangeWeaponUIAction;
        weaponBackpack.OnChangeWeapon += OnAmmoTextChange;
        weaponBackpack.OnDropWeapon += OnDropWeaponToUI;
        weaponBackpack.OnWeaponReload += OnReloadSlider;

        pickupRay.OnShowObjectData += OnShowPickupUI;
        pickupRay.UnShowObjectData += UnShowPickupUI;

        GameManager.Instance.OnGameStateChanged += OnGameStateChange;

        // 初始化武器UI状态
        OnChangeWeaponUIAction();
        OnAmmoTextChange();
    }

    // 取消订阅事件，避免内存泄漏
    private void OnDestroy()
    {
        if (weaponBackpack != null)
        {
            weaponBackpack.BeforeChangeWeapon -= BeforeChangeWeaponUIAction;
            weaponBackpack.OnChangeWeapon -= OnChangeWeaponUIAction;
            weaponBackpack.OnChangeWeapon -= OnAmmoTextChange;
            weaponBackpack.OnDropWeapon -= OnDropWeaponToUI;
            weaponBackpack.OnWeaponReload -= OnReloadSlider;
        }

        if (pickupRay != null)
        {
            pickupRay.OnShowObjectData -= OnShowPickupUI;
            pickupRay.UnShowObjectData -= UnShowPickupUI;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged -= OnGameStateChange;
        }
    }

    // 根据游戏状态控制准心显示与隐藏
    public void OnGameStateChange(GameManager.GameState gameState)
    {
        switch (gameState)
        {
            case GameManager.GameState.Paused:
                crosshair.gameObject.SetActive(false);
                break;
            case GameManager.GameState.Playing:
                crosshair.gameObject.SetActive(true);
                break;
            case GameManager.GameState.GameOver:
                crosshair.gameObject.SetActive(false);
                break;
            case GameManager.GameState.MainMenu:
                crosshair.gameObject.SetActive(false);
                break;
        }
    }

    // 武器切换后更新武器图标和监听弹药变化事件
    private void OnChangeWeaponUIAction()
    {
        for (int i = 0; i < weaponBackpack.currentWeapon.Length; i++)
        {
            if (weaponBackpack.currentWeapon[i] != null)
            {
                weaponBackpack.currentWeapon[i].OnAmmoChanged += OnAmmoTextChange;
                weaponUI.weaponImage[i].sprite = weaponBackpack.currentWeapon[i].GetSprite();
                weaponUI.weaponImage[i].color = Color.white;
            }
        }
    }

    // 武器切换前移除弹药变化监听
    private void BeforeChangeWeaponUIAction()
    {
        for (int i = 0; i < weaponBackpack.currentWeapon.Length; i++)
        {
            if (weaponBackpack.currentWeapon[i] != null)
            {
                weaponBackpack.currentWeapon[i].OnAmmoChanged -= OnAmmoTextChange;
            }
        }
    }

    // 更新弹药显示文本
    private void OnAmmoTextChange()
    {
        if (weaponBackpack.weaponIndex >= 0)
        {
            if (weaponBackpack.currentWeapon[weaponBackpack.weaponIndex] == null)
            {
                weaponUI.magText[weaponBackpack.weaponIndex].text = "";
            }
            else
            {
                weaponUI.magText[weaponBackpack.weaponIndex].text = $"{weaponBackpack.currentWeapon[weaponBackpack.weaponIndex].GetAmmo()}";
            }
        }
        else
        {
            for (int i = 0; i < weaponBackpack.currentWeapon.Length; i++)
            {
                weaponUI.magText[i].text = "";
            }
        }
    }

    // 武器丢弃时更新UI，清空对应槽位的图标和文本
    private void OnDropWeaponToUI()
    {
        for (int i = 0; i < weaponBackpack.currentWeapon.Length; i++)
        {
            if (weaponBackpack.currentWeapon[i] == null)
            {
                weaponUI.weaponImage[i].sprite = null;
                weaponUI.weaponImage[i].color = Color.clear;
                weaponUI.magText[i].text = "";
            }
        }
    }

    // 显示拾取提示UI，显示武器数据
    private void OnShowPickupUI(GameObject gameObject)
    {
        if (gameObject.layer == LayerMask.NameToLayer("WorldWeapon"))
        {
            pickupUI.gameObject.SetActive(true);
            WeaponDataInterface data = gameObject.GetComponent<WeaponDataInterface>();
            pickupUI.ShowWeaponData(data);
        }
    }

    // 隐藏拾取提示UI
    private void UnShowPickupUI()
    {
        pickupUI.gameObject.SetActive(false);
    }

    // 开始武器装填时，显示装填进度条
    private void OnReloadSlider(float reloadTime)
    {
        weaponUI.StartReloadUI(reloadTime);
    }
}
