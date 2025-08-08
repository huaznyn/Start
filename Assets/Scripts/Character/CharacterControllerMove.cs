using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharacterControllerMove : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float gravity = 9.81f;
    public float jumpHeight = 0.8f;

    private CharacterController controller;
    private float verticalVelocity = 0f;

    private bool isGameOver = false;

    // 初始化组件并注册游戏状态变更事件
    void Start()
    {
        controller = GetComponent<CharacterController>();
        GameManager.Instance.OnGameStateChanged += OnGameOver;
    }

    // 取消注册事件，防止内存泄漏
    private void OnDestroy()
    {
        GameManager.Instance.OnGameStateChanged -= OnGameOver;
    }

    // 每帧处理角色移动、跳跃和重力逻辑
    void Update()
    {
        if (isGameOver)
        {
            return;
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        Vector3 horizontalMove = (forward * vertical + right * horizontal).normalized * moveSpeed;

        if (controller.isGrounded)
        {
            verticalVelocity = -0.5f; // 保持贴地
            if (Input.GetButtonDown("Jump"))
            {
                verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight); // 跳跃初速度计算公式
            }
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        Vector3 finalMove = horizontalMove + Vector3.up * verticalVelocity;
        controller.Move(finalMove * Time.deltaTime);
    }

    // 监听游戏结束状态，停止移动
    private void OnGameOver(GameManager.GameState gameState)
    {
        if (gameState == GameManager.GameState.GameOver)
        {
            isGameOver = true;
        }
    }
}

