using UnityEngine;
using TMPro;

public class GuideMarker : MonoBehaviour
{
    public Transform target;           // 目标
    public RectTransform uiIcon;       // UI图标（Image）
    public TextMeshProUGUI distanceText; // 距离文本
    public Camera mainCamera;          // 摄像机

    private bool isActive = true;

    // 每帧更新UI图标位置及距离显示，控制显示隐藏
    void Update()
    {
        if (!isActive || target == null || uiIcon == null || mainCamera == null || distanceText == null)
            return;

        Vector3 viewportPos = mainCamera.WorldToViewportPoint(target.position);

        bool isInView = viewportPos.z > 0 &&
                        viewportPos.x >= 0 && viewportPos.x <= 1 &&
                        viewportPos.y >= 0 && viewportPos.y <= 1;

        if (isInView)
        {
            Vector3 screenPos = mainCamera.WorldToScreenPoint(target.position);
            uiIcon.position = screenPos;
            uiIcon.gameObject.SetActive(true);

            float distance = Vector3.Distance(mainCamera.transform.position, target.position);
            distanceText.text = distance.ToString("F1") + "m";
            distanceText.transform.position = screenPos + new Vector3(0, -40, 0);
            distanceText.gameObject.SetActive(true);
        }
        else
        {
            uiIcon.gameObject.SetActive(false);
            distanceText.gameObject.SetActive(false);
        }
    }

    // 显示指引UI
    public void Show()
    {
        isActive = true;
        uiIcon.gameObject.SetActive(true);
        distanceText.gameObject.SetActive(true);
    }

    // 隐藏指引UI
    public void Hide()
    {
        isActive = false;
        uiIcon.gameObject.SetActive(false);
        distanceText.gameObject.SetActive(false);
    }
}
