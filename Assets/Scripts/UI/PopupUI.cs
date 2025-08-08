using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class PopupUI : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text popupText;

    private Coroutine hideCoroutine;

    // 初始化，订阅事件，隐藏面板
    private void Start()
    {
        Debug.Log("PopupUI Start, subscribing");
        GameEvents.OnEnemyWaveTriggered += OnEnemyWaveTriggered;
        GameEvents.OnAreaCompleted += OnAreaCompletedHandler;
        GameEvents.OnGameCompleted += OnGameCompleted;
        panel.SetActive(false);
    }

    // 区域完成时显示提示
    private void OnAreaCompletedHandler()
    {
        Show("区域已完成！");
    }

    // 取消订阅事件，防止内存泄漏
    private void OnDisable()
    {
        GameEvents.OnEnemyWaveTriggered -= OnEnemyWaveTriggered;
        GameEvents.OnAreaCompleted -= OnAreaCompletedHandler;
        GameEvents.OnGameCompleted -= OnGameCompleted;
    }

    // 收到敌人波数触发事件，显示对应提示
    private void OnEnemyWaveTriggered(int waveIndex, bool isLastWave)
    {
        Debug.Log($"PopupUI received wave event: wave {waveIndex}, isLastWave: {isLastWave}");
        string msg = isLastWave ? "最后一波敌人到来！" : $"第 {waveIndex} 波敌人即将到来！";
        Show(msg);
    }

    // 显示弹窗文字，并启动自动隐藏协程
    public void Show(string message)
    {
        popupText.text = message;
        panel.SetActive(true);

        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);
        hideCoroutine = StartCoroutine(HideAfterSeconds(2f));
    }

    // 延迟隐藏弹窗
    private IEnumerator HideAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        panel.SetActive(false);
    }

    // 延迟游戏结束
    private IEnumerator GameOverAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        GameManager.Instance.GameOver();
    }

    // 游戏通关时显示提示，并在3秒后结束游戏
    private void OnGameCompleted()
    {
        string msg = "游戏通关！将在3秒后结束游戏";
        Show(msg);
        StartCoroutine(GameOverAfterSeconds(3f));
    }
}
