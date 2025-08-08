using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameEvents
{
    public static event Action<int, bool> OnEnemyWaveTriggered; // 敌人波次触发事件，参数：波次编号，是否为最终波
    public static event Action OnAreaCompleted;                 // 区域完成事件
    public static event Action OnGameCompleted;                 // 游戏完成事件
    public static event Action OnPlayerDie;                     // 玩家死亡事件

    // 广播敌人波次触发事件
    public static void BroadcastEnemyWave(int wave, bool isFinal)
    {
        OnEnemyWaveTriggered?.Invoke(wave, isFinal);
    }

    // 广播区域完成事件
    public static void BroadcastAreaCompleted()
    {
        OnAreaCompleted?.Invoke();
    }

    // 广播游戏完成事件
    public static void GameCompleted()
    {
        OnGameCompleted?.Invoke();
    }

    // 广播玩家死亡事件
    public static void PlayerDie()
    {
        OnPlayerDie?.Invoke();
    }
}
