using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainmenuUI : MonoBehaviour
{
    public Button settingsButton;
    public Button startButton;
    public Button closeButton;
    public Button quitButton;
    public GameObject settingsBackground;

    // 初始化UI显示状态
    private void Start()
    {
        settingsButton.gameObject.SetActive(true);
        startButton.gameObject.SetActive(true);
        settingsBackground.SetActive(false);
    }

    // 订阅按钮点击事件
    private void OnEnable()
    {
        settingsButton.onClick.AddListener(OnSettingsButtonClick);
        startButton.onClick.AddListener(OnStartButtonClick);
        closeButton.onClick.AddListener(OnCloseButtonClick);
        quitButton.onClick.AddListener(OnQuitButtonClick);
    }

    // 取消订阅按钮事件，避免内存泄漏
    private void OnDestroy()
    {
        settingsButton.onClick.RemoveAllListeners();
        startButton.onClick.RemoveAllListeners();
        closeButton.onClick.RemoveAllListeners();
        quitButton.onClick.RemoveAllListeners();
    }

    // 点击设置按钮，显示设置界面，隐藏开始和设置按钮
    public void OnSettingsButtonClick()
    {
        settingsBackground.SetActive(true);
        startButton.gameObject.SetActive(false);
        settingsButton.gameObject.SetActive(false);
    }

    // 点击开始按钮，调用游戏管理器开始游戏
    public void OnStartButtonClick()
    {
        GameManager.Instance.StartGame();
    }

    // 点击关闭按钮，关闭设置界面，显示开始和设置按钮
    public void OnCloseButtonClick()
    {
        settingsBackground.SetActive(false);
        startButton.gameObject.SetActive(true);
        settingsButton.gameObject.SetActive(true);
    }

    // 点击退出按钮，退出应用程序
    public void OnQuitButtonClick()
    {
        Application.Quit();
    }
}
