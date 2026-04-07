using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelsCompleted : MonoBehaviour
{
    public int importedCoins;
    public GameObject completedText;
    public GameObject fadeOut;
    public GameObject player;

    private bool levelFinished = false;

    void Update()
    {
        importedCoins = CoinCollect.coinCount;

        if (importedCoins == 5 && !levelFinished)
        {
            levelFinished = true;
            LevelEndSequence(); // trigger fade/text
            Invoke(nameof(LoadMainMenu), 2f); // wait 2 seconds before loading
        }
    }

    void LevelEndSequence()
    {
        completedText.SetActive(true);
        fadeOut.SetActive(true);
        player.GetComponent<PlayerControls>().enabled = false;
    }

    void LoadMainMenu()
    {
        SceneManager.LoadScene(1); // or use SceneManager.LoadScene(1) if index 1 is correct
    }
}