using System.Collections.Generic;
using UnityEngine;

public class GuideManager : MonoBehaviour
{
    public List<AreaTriggerDetector> areaDetectors;  // 场景中所有区域脚本
    public List<GuideMarker> guideMarkers;            // 对应区域的指引图标

    // 订阅事件，监听游戏完成和区域事件
    private void OnEnable()
    {
        GameEvents.OnGameCompleted += HideAllGuides;
        foreach (var area in areaDetectors)
        {
            area.OnAreaDone += () => OnAreaCompleted(area);
            area.OnTriggerEnterEvent += () => OnAreaTriggered(area);
        }
    }

    // 取消订阅事件，避免内存泄漏
    private void OnDisable()
    {
        GameEvents.OnGameCompleted -= HideAllGuides;
        foreach (var area in areaDetectors)
        {
            area.OnAreaDone -= () => OnAreaCompleted(area);
            area.OnTriggerEnterEvent -= () => OnAreaTriggered(area);
        }
    }

    // 游戏开始时显示所有指引图标
    private void Start()
    {
        ShowAllGuides();
    }

    // 显示所有指引图标
    private void ShowAllGuides()
    {
        foreach (var guide in guideMarkers)
        {
            guide.Show();
        }
    }

    // 隐藏所有指引图标
    private void HideAllGuides()
    {
        foreach (var guide in guideMarkers)
        {
            guide.Hide();
        }
    }

    // 区域触发时调用，隐藏所有指引
    private void OnAreaTriggered(AreaTriggerDetector area)
    {
        HideAllGuides();
    }

    // 区域完成时调用，销毁该区域及对应指引，显示剩余指引，区域全部完成时触发游戏完成事件
    private void OnAreaCompleted(AreaTriggerDetector area)
    {
        int index = areaDetectors.IndexOf(area);
        if (index >= 0 && index < guideMarkers.Count)
        {
            GameObject markerToDestroy = guideMarkers[index].gameObject;
            GameObject areaToDestory = areaDetectors[index].gameObject;
            guideMarkers.RemoveAt(index);
            areaDetectors.RemoveAt(index);
            Destroy(markerToDestroy);
            Destroy(areaToDestory);
        }

        foreach (var marker in guideMarkers)
        {
            marker.Show();
        }

        if (areaDetectors.Count == 0 && guideMarkers.Count == 0)
        {
            GameEvents.GameCompleted();
        }
    }
}
