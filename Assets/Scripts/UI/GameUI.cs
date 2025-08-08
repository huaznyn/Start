using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUI : MonoBehaviour
{
    [Header("主按钮")]
    public Button settingsButton;
    public Button closeButton;

    [Header("设置面板")]
    public GameObject settingsBackground;
    public Button continueButton;
    public Button abandonButton;
    public Button restartButton;

    [Header("通关面板")]
    public GameObject gameOverUI;
    public Button overRestartButton;
    public Button overAbandonButton;
    public TMP_Text headText;

    // 初始化，绑定事件，隐藏UI面板
    private void Start()
    {
        GameEvents.OnGameCompleted += OnGameCompleted;
        settingsBackground.SetActive(false);
        gameOverUI.SetActive(false);
    }

    // 订阅按钮事件及游戏状态变化事件
    void OnEnable()
    {
        GameManager.Instance.OnGameStateChanged += OnGameStateChange;
        settingsButton.onClick.AddListener(OnSettingsButtonClick);
        closeButton.onClick.AddListener(OnCloseButtonClick);
        continueButton.onClick.AddListener(OnContinueButtonClick);
        abandonButton.onClick.AddListener(OnAbandonButtonClick);
        restartButton.onClick.AddListener(OnRestartButtonClick);
        overAbandonButton.onClick.AddListener(OnAbandonButtonClick);
        overRestartButton.onClick.AddListener(OnRestartButtonClick);
        GameEvents.OnPlayerDie += OnPlayerDie;
    }

    // 取消订阅事件，防止内存泄漏
    private void OnDestroy()
    {
        GameManager.Instance.OnGameStateChanged -= OnGameStateChange;
        settingsButton.onClick.RemoveAllListeners();
        closeButton.onClick.RemoveAllListeners();
        continueButton.onClick.RemoveAllListeners();
        abandonButton.onClick.RemoveAllListeners();
        restartButton.onClick.RemoveAllListeners();
        overAbandonButton.onClick.RemoveAllListeners();
        overRestartButton.onClick.RemoveAllListeners();
        GameEvents.OnGameCompleted -= OnGameCompleted;
        GameEvents.OnPlayerDie -= OnPlayerDie;
    }

    // 游戏完成时显示提示文字
    private void OnGameCompleted()
    {
        headText.text = "恭喜通关！";
    }

    // 玩家死亡时显示提示文字
    private void OnPlayerDie()
    {
        headText.text = "游戏失败！";
    }

    // 游戏结束时显示结束界面
    private void OnGameOver()
    {
        gameOverUI.SetActive(true);
    }

    // 监听游戏状态变化，切换UI表现和游戏流程
    public void OnGameStateChange(GameManager.GameState gameState)
    {
        switch (gameState)
        {
            case GameManager.GameState.Paused:
                OnSettingsButtonClick();
                break;
            case GameManager.GameState.Playing:
                OnContinueButtonClick();
                break;
            case GameManager.GameState.GameOver:
                OnGameOver();
                break;
        }
    }

    // 打开设置面板，暂停游戏，隐藏设置按钮
    private void OnSettingsButtonClick()
    {
        settingsBackground.SetActive(true);
        settingsButton.gameObject.SetActive(false);
        GameManager.Instance.PauseGame();
    }

    // 关闭设置面板，恢复游戏，显示设置按钮
    private void OnCloseButtonClick()
    {
        settingsBackground.SetActive(false);
        settingsButton.gameObject.SetActive(true);
        GameManager.Instance.ResumeGame();
    }

    // 继续游戏，关闭设置面板，显示设置按钮
    private void OnContinueButtonClick()
    {
        settingsBackground.SetActive(false);
        settingsButton.gameObject.SetActive(true);
        GameManager.Instance.ResumeGame();
    }

    // 放弃游戏，调用游戏管理器处理
    private void OnAbandonButtonClick()
    {
        GameManager.Instance.AbandonGame();
    }

    // 重新开始游戏，调用游戏管理器处理
    private void OnRestartButtonClick()
    {
        GameManager.Instance.RestartGame();
    }
}
