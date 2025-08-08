using System;
using UnityEngine;

public interface WeaponInterface
{
    event Action OnAmmoChanged;
    event Action<float> OnReloadMag;
    void Fire(Vector3 direction);
    void CreateFlame();
    void CreateBullet(Vector3 direction);

    void Reload();
    int GetAmmo();
    Sprite GetSprite();
}
