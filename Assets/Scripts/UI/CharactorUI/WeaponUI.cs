using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class WeaponUI : MonoBehaviour
{
    public Image[] weaponImage = new Image[2];
    public Image[] weaponBackground = new Image[2];

    public TMP_Text[] magText = new TMP_Text[2];

    public Slider reloadSlider;
    private Coroutine reloadCoroutine;

    // 显示武器换弹进度UI，控制进度条
    public void StartReloadUI(float duration)
    {
        reloadSlider.gameObject.SetActive(true);
        if (reloadCoroutine != null)
            StopCoroutine(reloadCoroutine);

        reloadCoroutine = StartCoroutine(ReloadProgress(duration));
    }

    // 换弹进度协程，更新进度条
    private IEnumerator ReloadProgress(float duration)
    {
        reloadSlider.gameObject.SetActive(true);
        reloadSlider.value = 0;

        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            reloadSlider.value = timer / duration;
            yield return null;
        }

        reloadSlider.value = 1f;
        reloadSlider.gameObject.SetActive(false);
    }
}
