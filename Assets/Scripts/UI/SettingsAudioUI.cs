using UnityEngine;
using UnityEngine.UI;

public class SettingsAudioUI : MonoBehaviour
{
    [Header("音量控件")]
    public Slider musicSlider;              // 音乐音量滑块
    public Slider soundSlider;              // 音效音量滑块
    public InputField musicInputField;      // 音乐音量输入框（百分比）
    public InputField soundInputField;      // 音效音量输入框（百分比）

    [Header("静音按钮")]
    public Button musicButton;              // 音乐静音开关按钮
    public Button soundButton;              // 音效静音开关按钮

    [Header("静音图标")]
    public GameObject musicMute;            // 音乐静音图标
    public GameObject soundMute;            // 音效静音图标

    private void Start()
    {
        // 从AudioManager同步当前音量和静音状态到UI
        UpdateUIFromSettings();

        // 绑定事件监听
        musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        soundSlider.onValueChanged.AddListener(OnSoundSliderChanged);

        musicButton.onClick.AddListener(OnMusicButtonClicked);
        soundButton.onClick.AddListener(OnSoundButtonClicked);

        musicInputField.onEndEdit.AddListener(OnMusicInputChanged);
        soundInputField.onEndEdit.AddListener(OnSoundInputChanged);
    }

    // 将AudioManager的设置值同步到UI控件
    private void UpdateUIFromSettings()
    {
        var audio = AudioManager.Instance;

        musicSlider.value = audio.musicVolume;
        soundSlider.value = audio.sfxVolume;

        musicInputField.text = Mathf.RoundToInt(audio.musicVolume * 100).ToString();
        soundInputField.text = Mathf.RoundToInt(audio.sfxVolume * 100).ToString();

        musicMute.SetActive(!audio.musicEnabled);
        soundMute.SetActive(!audio.sfxEnabled);
    }

    // 音乐滑块值变化时调用，更新音量和输入框
    private void OnMusicSliderChanged(float value)
    {
        AudioManager.Instance.SetMusicVolume(value);
        musicInputField.text = Mathf.RoundToInt(value * 100).ToString();
    }

    // 音效滑块值变化时调用，更新音量和输入框
    private void OnSoundSliderChanged(float value)
    {
        AudioManager.Instance.SetSFXVolume(value);
        soundInputField.text = Mathf.RoundToInt(value * 100).ToString();
    }

    // 音乐静音按钮点击事件，切换静音状态和图标显示
    private void OnMusicButtonClicked()
    {
        var audio = AudioManager.Instance;
        bool newState = !audio.musicEnabled;

        audio.EnableMusic(newState);
        musicMute.SetActive(!newState);
    }

    // 音效静音按钮点击事件，切换静音状态和图标显示
    private void OnSoundButtonClicked()
    {
        var audio = AudioManager.Instance;
        bool newState = !audio.sfxEnabled;

        audio.EnableSFX(newState);
        soundMute.SetActive(!newState);
    }

    // 音乐输入框内容结束编辑时调用，校验并更新滑块及音量
    private void OnMusicInputChanged(string input)
    {
        if (float.TryParse(input, out float val))
        {
            float clamped = Mathf.Clamp(val, 0f, 100f);
            float normalized = clamped / 100f;
            musicSlider.value = normalized;
            AudioManager.Instance.SetMusicVolume(normalized);
        }
        // 修正输入框内容，防止非法输入
        musicInputField.text = Mathf.RoundToInt(musicSlider.value * 100).ToString();
    }

    // 音效输入框内容结束编辑时调用，校验并更新滑块及音量
    private void OnSoundInputChanged(string input)
    {
        if (float.TryParse(input, out float val))
        {
            float clamped = Mathf.Clamp(val, 0f, 100f);
            float normalized = clamped / 100f;
            soundSlider.value = normalized;
            AudioManager.Instance.SetSFXVolume(normalized);
        }
        // 修正输入框内容，防止非法输入
        soundInputField.text = Mathf.RoundToInt(soundSlider.value * 100).ToString();
    }
}
