using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider;

    public void Setup()
    {
        slider.value = 1f;
    }

    // 接收0~1的血量百分比
    public void SetHealth(float healthPercent)
    {
        slider.value = Mathf.Clamp01(healthPercent);
    }

    private void Update()
    {
        if (Camera.main != null)
        {
            transform.forward = Camera.main.transform.forward;
        }
    }
}


