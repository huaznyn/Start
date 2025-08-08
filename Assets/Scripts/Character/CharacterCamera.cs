using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterCamera : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    public Transform playerRoot; // 角色主体，用于水平旋转

    public bool isPause = false;

    float xRotation = 0f;

    // 初始化摄像机，注册游戏状态变化事件，锁定并隐藏鼠标
    void Start()
    {
        GameManager.Instance.OnGameStateChanged += OnGameStateChange;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // 每帧更新摄像机旋转逻辑（根据鼠标移动控制视角）
    void Update()
    {
        if (isPause) return;

        // 获取鼠标移动值
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 垂直旋转（向上是负方向）
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // 限制视角上下各90度

        // 应用垂直旋转到摄像机（上下看）
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 应用水平旋转到角色身体（左右转身）
        playerRoot.Rotate(Vector3.up * mouseX);
    }

    // 游戏状态变更时调用，用于控制摄像机暂停与鼠标显示状态
    public void OnGameStateChange(GameManager.GameState gameState)
    {
        switch (gameState)
        {
            case GameManager.GameState.Playing:
                isPause = false;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                break;

            case GameManager.GameState.Paused:
                isPause = true;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;

            case GameManager.GameState.GameOver:
                isPause = true;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;

            case GameManager.GameState.MainMenu:
                isPause = true;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;
        }
    }
}
