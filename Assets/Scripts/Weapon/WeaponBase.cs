using UnityEngine;
//被继承的武器泛型基类
//泛型约束每一个武器专属脚本必须有的方法
public abstract class WeaponBase<T> : MonoBehaviour where T : ScriptableObject
{
    public T weaponData;

    //子类选择性重写
    public virtual void InitializeData(T data)
    {
        weaponData = data;
    }
    //子类必须重写
    public abstract void Fire(Vector3 direction);
    public abstract void CreateFlame();
    public abstract void CreateBullet(Vector3 direction);
}


