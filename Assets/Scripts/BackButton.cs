using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class BackButton : MonoBehaviour
{
    public static BackButton THIS;
    public string SceneName;
    // Use this for initialization
    void Start()
    {
        THIS = this;
        SceneName = "Alphapet";
        PlayerPrefs.SetString("LastActiveScene", "Alphabet");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (SceneManager.GetActiveScene().name == "Menu")
            {
                SceneManager.LoadScene("A");
            }
            else if (SceneManager.GetActiveScene().name == "A")
            {
                SceneManager.LoadScene("MainMenu");
            }
        }

    }
}
