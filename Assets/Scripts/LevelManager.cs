using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public AudioSource BackGroundMusic;
    public AudioClip AlphabetMusic;
    public static bool AlphabetGameLoaded;
    private void Awake()
    {
        BackGroundMusic = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioSource>();
        //BackGroundMusic.Stop();
        BackGroundMusic.clip = AlphabetMusic;
        BackGroundMusic.Play();
    }
    void Start()
    {
        AlphabetGameLoaded = true;
        MainMenuManager.MainMenuLoaded = false;
    }
    public void LoadMenue(string name)
    {
        SceneManager.LoadScene(name);
    }
    public void closeApp()
    {
        Application.Quit();
        Debug.Log("Quited");
    }
}