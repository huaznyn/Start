using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasScaler))]
public class CanvasAspectRatioFitter : MonoBehaviour
{
    // 参考分辨率，用于 Canvas 缩放模式
    public Vector2 referenceResolution = new Vector2(1440, 2560);

    // 初始化时根据屏幕宽高比设置 CanvasScaler 的缩放匹配策略
    void Start()
    {
        CanvasScaler scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = referenceResolution;

        float screenAspect = (float)Screen.width / Screen.height;
        float targetAspect = referenceResolution.x / referenceResolution.y;

        if (screenAspect > targetAspect)
        {
            // 屏幕更宽：优先匹配高度
            scaler.matchWidthOrHeight = 1.0f;
        }
        else
        {
            // 屏幕更窄：优先匹配宽度
            scaler.matchWidthOrHeight = 0.0f;
        }
    }
}


