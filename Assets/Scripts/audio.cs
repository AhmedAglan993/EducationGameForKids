using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class audio : MonoBehaviour
{
    public static bool FirstSoundOff;
    public AudioSource BackGroundMusic;
    public GameObject MusicOn;
    public GameObject MusicOff;
    public AudioClip AlphabetMusic;
    // Use this for initialization
    private void Awake()
    {
        try
        {

            BackGroundMusic = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioSource>();
            //  MusicOff = GameObject.FindGameObjectWithTag("SoundOff");
            // MusicOn = GameObject.FindGameObjectWithTag("SoundOn");
            // BackGroundMusic.clip = AlphabetMusic;
            BackGroundMusic.volume = 0.5f;
        }
        catch (System.Exception)
        {

        }

    }
    void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        string sceneName = currentScene.name;
        if (sceneName == "A")
        {
            if (!FirstSoundOff && !PlayerPrefs2.GetBool("SoundTow"))
            {
                BackGroundMusic.Play();
            }
            else
            {
                BackGroundMusic.Pause();
            }
        }
        try
        {
            if (BackGroundMusic.isPlaying)
            {
                MusicOn.SetActive(true);
                MusicOff.SetActive(false);
            }
            else
            {
                MusicOn.SetActive(false);
                MusicOff.SetActive(true);
            }
        }
        catch (System.Exception)
        {

        }
        //   Debug.Log(BackGroundMusic.isPlaying);
    }
    public void SoundOn()
    {
        BackGroundMusic.Pause();
        MusicOn.SetActive(false);
        MusicOff.SetActive(true);
        FirstSoundOff = true;
        PlayerPrefs2.SetBool("Sound", false);
        Debug.Log(BackGroundMusic.isPlaying);
    }
    public void SoundOff()
    {
        BackGroundMusic.Play();
        MusicOn.SetActive(true);
        MusicOff.SetActive(false);
        FirstSoundOff = false;
        PlayerPrefs2.SetBool("Sound", true);
        Debug.Log(BackGroundMusic.isPlaying);
    }
    // Update is called once per frame
    void Update()
    {
        /*  if (Sound)
          {
              MusicOn.SetActive(true);
              MusicOff.SetActive(false);
              BackGroundMusic.Play();
          }
          else
          {
              MusicOn.SetActive(false);
              MusicOff.SetActive(true);
              BackGroundMusic.Pause();
          }*/
        // Debug.Log(BackGroundMusic.isPlaying);
    }
}
