using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SenceManager : MonoBehaviour
{
    public static SenceManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    //同步加载场景
    public void LoadScene(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
            AudioManager.Instance.StopAll();
        }
        else
        {
            Debug.LogError($"场景 '{sceneName}' 未添加到 Build Settings 中！");
        }
    }

    // 异步加载场景
    public void LoadSceneAsync(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            StartCoroutine(LoadSceneAsyncCoroutine(sceneName));
        }
        else
        {
            Debug.LogError($"场景 '{sceneName}' 未添加到 Build Settings 中！");
        }
    }

    private IEnumerator LoadSceneAsyncCoroutine(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        //防止用户操作或显示 loading UI
        while (!asyncLoad.isDone)
        {
            Debug.Log($"加载进度: {asyncLoad.progress * 100}%");
            yield return null;
        }
    }
}
