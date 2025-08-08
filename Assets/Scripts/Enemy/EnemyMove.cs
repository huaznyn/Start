using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyMove : MonoBehaviour
{
    public float moveSpeed = 3f;
    private float attackDistance = 2f;
    public float attackInterval = 1.2f;
    public int attackDamage = 10;

    private Transform player;
    private CharacterHealthy playerHealth;
    private Animator animator;
    private Rigidbody rb;
    private BoxCollider enemyCcollider;

    private bool isDead = false;
    private float attackTimer = 0f;

    // 初始化引用，获取玩家 Transform、玩家血量组件、动画器和刚体等
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        playerHealth = player?.GetComponent<CharacterHealthy>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        enemyCcollider = GetComponent<BoxCollider>();
    }

    // 物理更新：控制敌人跟随玩家移动、旋转和攻击逻辑
    void FixedUpdate()
    {
        if (player == null || isDead) return;

        float distance = Vector3.Distance(rb.position, player.position);

        if (distance > attackDistance)
        {
            Vector3 direction = (player.position - rb.position).normalized;
            direction.y = 0;

            animator.SetBool("isWalk", true);

            Vector3 move = direction * moveSpeed * Time.fixedDeltaTime;
            Vector3 nextPos = rb.position + move;
            nextPos.y = rb.position.y; // 保持高度不变

            rb.MovePosition(nextPos);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, Quaternion.LookRotation(direction), 5f * Time.fixedDeltaTime));
        }
        else
        {
            animator.SetBool("isWalk", false);

            Vector3 lookDir = (player.position - rb.position).normalized;
            lookDir.y = 0;
            if (lookDir != Vector3.zero)
                rb.MoveRotation(Quaternion.LookRotation(lookDir));

            attackTimer += Time.fixedDeltaTime;
            if (attackTimer >= attackInterval)
            {
                attackTimer = 0f;
                Attack();
            }
        }
    }

    // 执行攻击动作，触发动画并对玩家造成伤害
    private void Attack()
    {
        animator.SetTrigger("isHit");
        if (playerHealth != null)
            playerHealth.TakeDamage(attackDamage);
    }

    // 死亡处理，播放死亡动画，关闭碰撞器，停止物理交互
    public void Die()
    {
        if (isDead) return;
        isDead = true;
        animator.SetBool("isDie", true);
        animator.SetBool("isWalk", false);
        enemyCcollider.enabled = false;
        rb.isKinematic = true; // 死亡后停止物理交互
    }
}
