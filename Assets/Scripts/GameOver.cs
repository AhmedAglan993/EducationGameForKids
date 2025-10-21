using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public GameObject scor;
    public Image BackGroundImage;
    public static bool isShown = false;
    public Text scorText;

    // Use this for initialization
    void Start()
    {
        try
        {
            gameObject.SetActive(false);
        }
        catch (System.Exception)
        {

            throw;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!isShown)
            return;
    }
    public IEnumerator ShowEndScreen()
    {
        yield return new WaitForSeconds(2);
        gameObject.SetActive(true);
        scor.SetActive(false);
        isShown = true;
        scorText.text = AgentWalking.score.ToString();

    }
    public void PlayAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        AgentWalking.score = 0;
    }
    public void NextLevel()
    {
        if (SceneManager.GetActiveScene().name == "TemoMazeLevelTwo")
        {
            SceneManager.LoadScene("TemoMazeLevelThree");
        }
        else if (SceneManager.GetActiveScene().name == "TemoMaze")
        {
            SceneManager.LoadScene("TemoMazeLevelTwo");
        }
        else if (SceneManager.GetActiveScene().name == "TemoMazeLevelThree")
        {
            SceneManager.LoadScene("MainMenu");
        }
        AgentWalking.score = 0;
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        AgentWalking.TemoMazeLoaded = false;
    }
}
