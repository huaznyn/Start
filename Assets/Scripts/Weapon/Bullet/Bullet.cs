using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage; //子弹伤害
    public float speed;// 子弹速度
    public GameObject hitEffectPrefab;// 击中特效预制体

    private Vector3 posRecord;
    private RaycastHit hit;

    private void Start()
    {
        InitBulletDate();
    }
    private void InitBulletDate()
    {
        BulletDate bulletDate = GetComponent<BulletDate>();
        damage = bulletDate.damage;
        speed = bulletDate.speed;
    }
    void Update()
    {
        BulletMovement();
    }

    public void BulletMovement()
    {
        // 记录当前位置
        posRecord = transform.position;

        // 移动子弹
        transform.position += transform.forward * speed * Time.deltaTime;

        // 计算距离
        float dis = Vector3.Distance(posRecord, transform.position);

        if (dis > 0f)
        {
            // 使用射线检测前进路径上是否命中
            if (Physics.Raycast(posRecord, transform.forward, out hit, dis))
            {
                // 生成击中特效
                if (hitEffectPrefab != null)
                {
                    Instantiate(hitEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                }

                // 可扩展：判断是否命中敌人并造成伤害
                Enemy enemy = hit.collider.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage); // 假设伤害值为10
                }

                BulletDestroy();
            }
        }
    }

    public void BulletDestroy()
    {
        Destroy(gameObject);
    }
}

