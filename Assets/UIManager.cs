using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public void LoadFiveNumbers()
    {
        PlayButtonSound();
        PlayerPrefs2.SetBool("Ten", false);
        SceneManager.LoadScene("PizzaCounter");
    }
    public void LoadTenNumbers()
    {
        PlayButtonSound();
        PlayerPrefs2.SetBool("Ten", true);
        SceneManager.LoadScene("PizzaCounter");
    }
    public void LoadTOModeFive()
    {
        PlayButtonSound();
        PlayerPrefs.SetInt("ModeNumber", 5);
        SceneManager.LoadScene("LearnToCount");
    }
    public void LoadTOModeTen()
    {
        PlayButtonSound();
        PlayerPrefs.SetInt("ModeNumber", 10);
        SceneManager.LoadScene("LearnToCount");
    }
    public void LoadTOModeFifteen()
    {
        PlayButtonSound();
        PlayerPrefs.SetInt("ModeNumber", 15);
        SceneManager.LoadScene("LearnToCount");
    }
    private void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
    public void Exit()
    {
        SceneManager.LoadScene("MainMenu");
        PlayButtonSound();
    }
    public AudioClip buttonSound;
    private void PlayButtonSound()
    {
        if (buttonSound != null)
            AudioSource.PlayClipAtPoint(buttonSound, Vector3.zero, 4f);//play the cheering sound effect
    }
}
