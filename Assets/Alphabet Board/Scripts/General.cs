using UnityEngine;
using System.Collections;

//General class
public class General : MonoBehaviour
{
    WritingHandler wh;
    public static General instance;
    public static float sfxVolum = 0.5f;
    public static bool toggleSound;
    public AudioSource BackgroundMusic;
    // Use this for initialization
    private void Awake()
    {
        BackgroundMusic = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioSource>();
    }
    void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        MainMenuManager.MainMenuLoaded = false;
        Debug.Log(MainMenuManager.MainMenuLoaded);
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }
    void Update()
    {
        if (AgentWalking.TemoMazeLoaded)
        {
            Debug.Log("dsfsfdsfsfdsfsd");
          // BackgroundMusic.Pause();
        }
        else
        {
           // BackgroundMusic.Play();
        }

    }
    /*  private void OnGUI()
      {
          float xpos = instance.GetComponent<Responsive>().xposfrac;
          float ypos = instance.GetComponent<Responsive>().yposfrac;
          GUI.skin = skin;
          if (!MainMenuManager.MainMenuLoaded)
          {
              toggleSound = GUI.Toggle(new Rect((xpos * Screen.width) + 40, ypos * Screen.height, 130, 125), toggleSound, "");
          }
          if (toggleSound)
          {
              sfxVolum = GUI.VerticalSlider(new Rect((xpos * Screen.width) + 150, (ypos * Screen.height) + 120, 100000, 170), sfxVolum, 0.14F, 0.0F);
              instance.GetComponent<AudioSource>().volume = sfxVolum;
          }
      }*/
}