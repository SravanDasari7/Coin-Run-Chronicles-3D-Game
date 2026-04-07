using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; 

public class LevelComplete : MonoBehaviour
{
    public int importedCoins;
    public GameObject completedText;
    public GameObject fadeOut;
    public GameObject player;

    
    void Update()
    {
        importedCoins=CoinCollect.coinCount;
        if (importedCoins == 5)
        {
            
            StartCoroutine(LevelCompleted());
        }

       
    }

    IEnumerator LevelCompleted()
    {
        yield return new WaitForSeconds(0.2f);
        completedText.SetActive(true);
        fadeOut.SetActive(true);
        player.GetComponent<PlayerControls>().enabled = false;
        yield return new WaitForSeconds(3);
        GlobalLevel.levelNumber += 1;
        PlayerPrefs.SetInt("LevelLoadNum",GlobalLevel.levelNumber);
        SceneManager.LoadScene(2);



        if (GlobalLevel.levelNumber == 3 && CoinCollect.coinCount==5) // Assuming Level 3 is scene index 3
        {
            yield return new WaitForSeconds(0.2f);
            completedText.SetActive(true);
            fadeOut.SetActive(true);
            SceneManager.LoadScene("MainMenu"); // Or use index 0 if Main Menu is scene 0
        }
    }


}
