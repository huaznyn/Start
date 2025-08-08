using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool isPause;
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }
    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    public event Action<GameState> OnGameStateChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    public void Start()
    {
        GameEvents.OnPlayerDie += OnPlayerDie;
    }

    private void OnDestroy()
    {
        GameEvents.OnPlayerDie -= OnPlayerDie;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPause)
            {
                PauseGame();
            }
            else{
                ResumeGame();
            }
        }
    }
    //开始游戏
    public void StartGame()
    {
        isPause = false;
        Time.timeScale = 1;
        SetState(GameState.Playing);
        AudioManager.Instance.StopMusic();

        SenceManager.Instance.LoadScene("Demo");
    }
    //暂停游戏
    public void PauseGame()
    {
        isPause = true;
        Time.timeScale = 0;
        SetState(GameState.Paused);
        AudioManager.Instance.PauseAll();
    }
    //继续游戏
    public void ResumeGame()
    {
        isPause = false;
        Time.timeScale = 1;
        SetState(GameState.Playing);

        AudioManager.Instance.ResumeAll();
    }
    //重新开始游戏
    public void RestartGame()
    {
        isPause = false;
        Time.timeScale = 1;
        SetState(GameState.Playing);

        SenceManager.Instance.LoadScene("Demo");
    }
    //游戏结束
    public void GameOver()
    {
        SetState(GameState.GameOver);
    }
    public void AbandonGame()
    {
        isPause = false;
        Time.timeScale = 1;
        SetState(GameState.MainMenu);

        SenceManager.Instance.LoadScene("MainMenu");
        AudioManager.Instance.PlayStartBackgroundMusic();
    }

    //修改游戏状态
    private void SetState(GameState newState)
    {
        if (CurrentState != newState)
        {
            CurrentState = newState;
            OnGameStateChanged?.Invoke(CurrentState);
        }
    }
    private void OnPlayerDie()
    {
        SetState(GameState.GameOver);
    }
}
