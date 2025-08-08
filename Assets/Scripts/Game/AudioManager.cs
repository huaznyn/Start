using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("组件引用")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("背景音乐")]
    public AudioClip startBackgroundMusic;
    public AudioClip gameBackgroundMusic;

    [Header("音效")]
    public AudioClip OnUIClickClip;
    public AudioClip OnFireClip;

    [Header("设置")]
    [Range(0f, 1f)] public float musicVolume = 1f;
    [Range(0f, 1f)] public float sfxVolume = 1f;
    public bool musicEnabled = true;
    public bool sfxEnabled = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        ApplySettings();
        PlayStartBackgroundMusic();
    }

    public void PlayStartBackgroundMusic()
    {
        PlayMusic(startBackgroundMusic);
    }

    public void PlayGameBackgroundMusic()
    {
        PlayMusic(gameBackgroundMusic);
    }
    public void StopMusic()
    {
        if (musicSource == null) return;

        musicSource.Stop();
    }

    private void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }
    public void PlayOnUIClickMusic()
    {
        PlaySFX(OnUIClickClip);
    }

    public void PlayOnFireMusic()
    {
        PlaySFX(OnFireClip);
    }
    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null || !sfxEnabled) return;

        sfxSource.PlayOneShot(clip);
    }

    //停止 / 暂停 / 恢复

    public void StopAll()
    {
        musicSource?.Stop();
        sfxSource?.Stop();
    }

    public void PauseAll()
    {
        musicSource?.Pause();
        sfxSource?.Pause();
    }

    public void ResumeAll()
    {
        musicSource?.UnPause();
        sfxSource?.UnPause();
    }

    //音量设置

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = musicVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        sfxSource.volume = sfxVolume;
    }

    //静音控制

    public void EnableMusic(bool enabled)
    {
        musicEnabled = enabled;
        musicSource.mute = !enabled;
    }

    public void EnableSFX(bool enabled)
    {
        sfxEnabled = enabled;
        sfxSource.mute = !enabled;
    }

    public void MuteAll(bool mute)
    {
        EnableMusic(!mute);
        EnableSFX(!mute);
    }

    //应用设置

    public void ApplySettings()
    {
        SetMusicVolume(musicVolume);
        SetSFXVolume(sfxVolume);
        EnableMusic(musicEnabled);
        EnableSFX(sfxEnabled);
    }
}
