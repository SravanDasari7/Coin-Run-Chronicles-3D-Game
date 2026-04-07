using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    private bool isSceneLoading = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadLevelByGlobalNumber()
    {
        if (isSceneLoading) return;
        isSceneLoading = true;

        int nextLevel = GlobalLevel.levelNumber;

        if (nextLevel < SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log("Loading Level: " + nextLevel);
            SceneManager.LoadScene(nextLevel);
        }
        else
        {
            Debug.Log("No such level exists.");
        }
    }

    public void ResetSceneFlag()
    {
        isSceneLoading = false;
    }
}
