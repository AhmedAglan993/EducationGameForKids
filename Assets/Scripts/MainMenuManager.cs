using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
//using ArabicSupport;
using TheNextFlow.UnityPlugins;
using System;

public class MainMenuManager : MonoBehaviour
{
    public GameObject MusicOn;
    public GameObject MusicOff;
    public bool VideoPlayerLoaded;
    public AudioSource BackGroundMusic;
    public AudioClip MainMusic;
    public GameObject BackGround;
    public Sprite MediaPlayerBackGround;
    public Sprite DefaultBackGround;
    public Sprite PopUpBackGround;
    public GameObject StorySign;
    public Animator Bookanim;
    public GameObject MainMenu;
    public GameObject StoriesMenu;
    public GameObject GamesMenu;
    public ScrollRect GamesScroll;
    public ScrollRect StoriesScroll;
    public GameObject StoriesList;
    public GameObject GamesList;
    public GameObject MediaPlayer;
    public GameObject PlayButton;
    public GameObject PauseButton;
    public GameObject SoundOnButton;
    public GameObject SoundOffButton;
    public GameObject Story;
    //public MediaPlayerCtrl MPC;
    public List<GameObject> VideoManager;
    public Slider Seeker;
    Vector3 MoveOfsset;
    private bool AnimPlayed;
    public bool m_bFinish = false;
    public static bool Change;
    public static bool VideoClosed;
    public GameObject SplashScreen;
    public GameObject Background;
    public GameObject Ui;
    public GameObject TemoHead;
    public GameObject ComunityWindow;
    public Animator Head;
    public GameObject ShareButton;
    public GameObject ComunityButton;
    int VideoID = 0;
    public GameObject LeftButton;
    public GameObject RightButton;
    public static bool MainMenuLoaded = false;
    public AudioClip buttonSound;
    public GameObject ExitButton;
    public GameObject ExitDialogue;
    // public GameObject ExitGlow;
    public GameObject NoEnoughMemorySign;
    public Animator Traffic;
    public static bool FirstSoundOff;
    bool OnBackClicked;
    public int baseTH = 6;
    public int basePPI = 210;
    public int dragTH = 0;
    public Text Name;
    // public GameObject BuyButton;
    // Use this for initialization
    string PreviosScreen;
    public GameObject ArabicNumbersScreen, ArabicLettersScreen, EnglishLettersScreen, EnglishNumberScreen;
    public GameObject ArabicNumbersState, ArabicLettersState, EnglishLettersState, EnglishNumberState;
    public Button ArabicNumbers, ArabicLetters, EnglishLetters, EnglishNumbers;
    public void ShowArabicLettersScreen()
    {
        PlayButtonSound();
        PreviosScreen = "ArabicLetters";
        PlayerPrefs.SetString("PreviosScreen", PreviosScreen);
        Debug.Log("Screen: " + PreviosScreen);
        ArabicLettersScreen.SetActive(true);
        EnglishLettersScreen.SetActive(false);
        ArabicNumbersScreen.SetActive(false);
        EnglishNumberScreen.SetActive(false);
        ArabicLettersState.SetActive(true);
        EnglishLettersState.SetActive(false);
        ArabicNumbersState.SetActive(false);
        EnglishNumberState.SetActive(false);
        ArabicNumbers.GetComponent<Image>().enabled = true;
        EnglishLetters.GetComponent<Image>().enabled = true;
        EnglishNumbers.GetComponent<Image>().enabled = true;
        ArabicLetters.GetComponent<Image>().enabled = false;
        ArabicNumbers.gameObject.SetActive(true);
        EnglishLetters.gameObject.SetActive(true);
        EnglishNumbers.gameObject.SetActive(true);
        ArabicLetters.gameObject.SetActive(false);
    }
    public void ShowArabicNumbers()
    {
        PlayButtonSound();
        PreviosScreen = "ArabicNumbers";
        Debug.Log("Screen: " + PreviosScreen);
        PlayerPrefs.SetString("PreviosScreen", PreviosScreen);
        ArabicLettersScreen.SetActive(false);
        EnglishLettersScreen.SetActive(false);
        ArabicNumbersScreen.SetActive(true);
        EnglishNumberScreen.SetActive(false);
        ArabicLettersState.SetActive(false);
        EnglishLettersState.SetActive(false);
        ArabicNumbersState.SetActive(true);
        EnglishNumberState.SetActive(false);
        ArabicNumbers.GetComponent<Image>().enabled = false;
        EnglishLetters.GetComponent<Image>().enabled = true;
        EnglishNumbers.GetComponent<Image>().enabled = true;
        ArabicLetters.GetComponent<Image>().enabled = true;
        ArabicNumbers.gameObject.SetActive(false);
        EnglishLetters.gameObject.SetActive(true);
        EnglishNumbers.gameObject.SetActive(true);
        ArabicLetters.gameObject.SetActive(true);
    }
    public void ShowEnglishLettersScreen()
    {
        PlayButtonSound();
        PreviosScreen = "EnglishLetters";
        Debug.Log("Screen: " + PreviosScreen);
        PlayerPrefs.SetString("PreviosScreen", PreviosScreen);
        ArabicLettersScreen.SetActive(false);
        EnglishLettersScreen.SetActive(true);
        ArabicNumbersScreen.SetActive(false);
        EnglishNumberScreen.SetActive(false);
        ArabicLettersState.SetActive(false);
        EnglishLettersState.SetActive(true);
        ArabicNumbersState.SetActive(false);
        EnglishNumberState.SetActive(false);
        ArabicNumbers.GetComponent<Image>().enabled = true;
        EnglishLetters.GetComponent<Image>().enabled = false;
        EnglishNumbers.GetComponent<Image>().enabled = true;
        ArabicLetters.GetComponent<Image>().enabled = true;
        ArabicNumbers.gameObject.SetActive(true);
        EnglishLetters.gameObject.SetActive(false);
        EnglishNumbers.gameObject.SetActive(true);
        ArabicLetters.gameObject.SetActive(true);
    }
    public void ShowEnglishNumbers()
    {
        PlayButtonSound();
        PreviosScreen = "EnglishNumbers";
        PlayerPrefs.SetString("PreviosScreen", PreviosScreen);
        Debug.Log("Screen: " + PreviosScreen);
        ArabicLettersScreen.SetActive(false);
        EnglishLettersScreen.SetActive(false);
        ArabicNumbersScreen.SetActive(false);
        EnglishNumberScreen.SetActive(true);
        ArabicLettersState.SetActive(false);
        EnglishLettersState.SetActive(false);
        ArabicNumbersState.SetActive(false);
        EnglishNumberState.SetActive(true);
        ArabicNumbers.GetComponent<Image>().enabled = true;
        EnglishLetters.GetComponent<Image>().enabled = true;
        EnglishNumbers.GetComponent<Image>().enabled = false;
        ArabicLetters.GetComponent<Image>().enabled = true;
        ArabicNumbers.gameObject.SetActive(true);
        EnglishLetters.gameObject.SetActive(true);
        EnglishNumbers.gameObject.SetActive(false);
        ArabicLetters.gameObject.SetActive(true);
    }
    private void Awake()
    {
        Application.logMessageReceived += HandleException;

        
        BackGroundMusic = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioSource>();
        //BackGroundMusic.Stop();
        // BackGroundMusic.clip = MainMusic;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        // PlayerPrefs2.DeleteBool("Sound");
        if (!PlayerPrefs2.HasBool("Sound"))
        {
            PlayerPrefs2.SetBool("Sound", true);
        }
        Debug.Log(PlayerPrefs2.GetBool("Sound"));
        if (PlayerPrefs2.GetBool("Sound"))
        {
            Debug.Log("Soundon");
           // BackGroundMusic.Play();
            MusicOff.SetActive(false);
            MusicOn.SetActive(true);
        }
        else
        {
            Debug.Log("SoundOff");
            BackGroundMusic.Pause();
            MusicOff.SetActive(true);
            MusicOn.SetActive(false);
        }
        try
        {
            foreach (var item in LoadTheScene.assetBundle)
            {
                Debug.Log(item.Value);
                item.Value.Unload(true);
            }
        }
        catch (System.Exception)
        {
            //throw;
        }
    }
    private void OnApplicationQuit()
    {
        PlayerPrefs.SetString("PreviosMainScreen", "");
        PlayerPrefs.SetString("PreviosScreen", "");
        Debug.Log("Quited");
    }
    private void OnApplicationPause(bool pause)
    {
        PlayerPrefs.SetString("PreviosMainScreen", "");
        PlayerPrefs.SetString("PreviosScreen", "");
        Debug.Log("Quited");
    }
    private string m_Writer;
    private int m_ExceptionCount = 0;
    public GameObject Sign;
    IEnumerator HideSign()
    {
        yield return new WaitForSeconds(3);
        Sign.SetActive(false);
    }
    public GameObject EducationalGamesScreen, DrawingLettersScreen, DrawingLettersActiveButton, DrawingLettersInActiveButton,
        EducationalGamesActiveButton, EducationalGamesInActiveButton;
    public GameObject SongsScreen, StoriesScreen, SongsActiveButton, SongsInActiveButton,
        StoriesActiveButton, StoriesInActiveButton;
    public void ActivateDrawingLetters()
    {
        PlayButtonSound();
        PlayerPrefs.SetString("PreviosMainScreen", "DrawingLetters");
        DrawingLettersActiveButton.SetActive(true);
        DrawingLettersInActiveButton.SetActive(false);
        EducationalGamesActiveButton.SetActive(false);
        EducationalGamesInActiveButton.SetActive(true);
        EducationalGamesScreen.SetActive(true);
        DrawingLettersScreen.SetActive(false);
        // ShowEnglishLettersScreen();
    }
    public void ActivateEducationalGames()
    {
        PlayButtonSound();
        PlayerPrefs.SetString("PreviosMainScreen", "EducationalGames");
        DrawingLettersActiveButton.SetActive(false);
        DrawingLettersInActiveButton.SetActive(true);
        EducationalGamesActiveButton.SetActive(true);
        EducationalGamesInActiveButton.SetActive(false);
        EducationalGamesScreen.SetActive(false);
        DrawingLettersScreen.SetActive(true);
    }
    public void ActivateSongs()
    {
        //PlayerPrefs.SetString("PreviosMainScreen", "Songs");
        PlayButtonSound();
        SongsActiveButton.SetActive(true);
        SongsInActiveButton.SetActive(false);
        StoriesActiveButton.SetActive(false);
        StoriesInActiveButton.SetActive(true);
        SongsScreen.SetActive(true);
        StoriesScreen.SetActive(false);
        // ShowEnglishLettersScreen();
    }
    public void ActivateStories()
    {
        //PlayerPrefs.SetString("PreviosMainScreen", "");
        PlayButtonSound();
        SongsActiveButton.SetActive(false);
        SongsInActiveButton.SetActive(true);
        StoriesActiveButton.SetActive(true);
        StoriesInActiveButton.SetActive(false);
        SongsScreen.SetActive(false);
        StoriesScreen.SetActive(true);
    }
    public GameObject BackButton;
    public GameObject GamesAndLettersScreen;
    public GameObject StoriesAndSongsScreen;
    public void BackToMainScreen()
    {
        MainMenu.SetActive(true);
        if (GamesAndLettersScreen.activeSelf)
        {
            GamesAndLettersScreen.SetActive(false);
        }
        PlayerPrefs.SetString("PreviosMainScreen", "");
    }
    private void HandleException(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Exception)
        {
            m_ExceptionCount++;
            m_Writer = string.Format("{0}: {1}\n{2}", type, condition, stackTrace);
            //Firebase.Analytics.FirebaseAnalytics.LogEvent("Exception", m_Writer, "");
            Debug.Log("Exception! ");
        }
    }
    public Text Games, Stories, Songs, Letters, EducationalGames, SeaOfNumbersText, TemoNumbersText, PizzaCounterText, LearnToCountText;
    string gameName;
    public GameObject LettersAndNumbersScreen;
    void Start()
    {

        /*if (!PlayerPrefs.HasKey("user"))
        {
            PlayerPrefs.SetString("user", "free_user");
        }
        if (PlayerPrefs.GetString("user") == "premium_user")
        {
          //  BuyButton.SetActive(false);
        }*/
        if (PlayerPrefs.GetString("PreviosMainScreen") == "DrawingLetters")
        {
            //MainMenu.SetActive(false);
            Debug.Log("DrawingLetters");
            ActivateMenu(LettersAndNumbersScreen);
            PlayerPrefs.SetString("PreviosMainScreen", "");
            ActivateDrawingLetters();
            if (PlayerPrefs.GetString("PreviosScreen") == "ArabicNumbers")
            {
                ShowArabicNumbers();
                Debug.Log("ArabicNumbers");
                PlayerPrefs.SetString("PreviosScreen", "");
            }
            else if (PlayerPrefs.GetString("PreviosScreen") == "ArabicLetters")
            {
                ShowArabicLettersScreen();
                Debug.Log("ArabicLetters");
                PlayerPrefs.SetString("PreviosScreen", "");
            }
            else if (PlayerPrefs.GetString("PreviosScreen") == "EnglishLetters")
            {
                ShowEnglishLettersScreen();
                Debug.Log("EnglishLetters");
                PlayerPrefs.SetString("PreviosScreen", "");
            }
            else if (PlayerPrefs.GetString("PreviosScreen") == "EnglishNumbers")
            {
                ShowEnglishNumbers();
                Debug.Log("EnglishNumbers");
                PlayerPrefs.SetString("PreviosScreen", "");
            }
        }
        else if (PlayerPrefs.GetString("PreviosMainScreen") == "EducationalGames")
        {
            ActivateMenu(LettersAndNumbersScreen);
            ActivateEducationalGames();
        }
        else if (PlayerPrefs.GetString("PreviosMainScreen") == "GamesScreen")
        {
            ActivateMenu(GamesScreen);
            Debug.Log("GamesScreen");
            // ActivateEducationalGames();
        }
        PlayerPrefs.DeleteKey("user");
    /*    Games.text = ArabicFixer.Fix(Games.text, true);
        Stories.text = ArabicFixer.Fix(Stories.text, true);
        Songs.text = ArabicFixer.Fix(Songs.text, true);
        Letters.text = ArabicFixer.Fix(Letters.text, true);
        EducationalGames.text = ArabicFixer.Fix(EducationalGames.text, true);
      */
        Name.text = PlayerPrefs.GetString("ChildName");
        PlayerPrefs.SetString("GameName", "بحر الارقام");
        PlayerPrefs.SetString("GameName", "بحر الارقام");
        PlayerPrefs.SetString("GameName", "بحر الارقام");
        if (GamesMenu.activeSelf != true || StoriesMenu.activeSelf != true)
        {
            // Sign.SetActive(true);
        }
        // Sign.SetActive(true);
        // StartCoroutine(HideSign());

        /* if (LoadTheScene.Loaded)
         {
             Debug.Log("sssssssssssssssss");
             // BackGround.GetComponent<SpriteRenderer>().sprite = DefaultBackGround;
             // Background.SetActive(true);
             Ui.SetActive(true);
             // MainMenu.SetActive(false);
             StoriesMenu.SetActive(false);
             ShareButton.SetActive(false);
             ComunityButton.SetActive(false);
             TemoHead.SetActive(false);
             yield return new WaitForSeconds(.08f);
             ActivateMenu(GamesScreen);
         }
         else
         {
             ShareButton.SetActive(true);
             //ExitButton.SetActive(true);
             // ExitGlow.SetActive(true);
             ExitDialogue.SetActive(false);
             ComunityButton.SetActive(true);
             SplashScreen.SetActive(false);
             // Background.SetActive(true);
             Ui.SetActive(true);
             // TemoHead.SetActive(true);
             MoveOfsset = new Vector3(200, 0, 0);
             VideoClosed = false;
             // MainMenu.SetActive(true);
             //  StoriesMenu.SetActive(false);
             NoEnoughMemorySign.SetActive(false);
             GamesMenu.SetActive(false);
             MediaPlayer.SetActive(false);
             // GamesScroll.horizontalNormalizedPosition = 0f;
             // StoriesScroll.horizontalNormalizedPosition = 0f;
             SoundOnButton.SetActive(true);
             SoundOffButton.SetActive(false);
             Story.SetActive(false);
             AnimPlayed = false;
             Change = false;
             MediaPlayer.SetActive(false);
             // MainMenu.SetActive(true);
             PlayButton.SetActive(true);
             PauseButton.SetActive(false);
             VideoPlayerLoaded = false;
             // BackGround.GetComponent<SpriteRenderer>().sprite = DefaultBackGround;
         }*/
        //  PlayerPrefs.DeleteKey("LastActiveScene");
        OnBackClicked = false;
        VideoManager = new List<GameObject>();
        if (PlayerPrefs2.GetBool("Sound") == true)
        {
            SoundOffButton.SetActive(false);
            SoundOnButton.SetActive(true);
        }
        else
        {
            SoundOffButton.SetActive(true);
            SoundOnButton.SetActive(false);
        }
    }
    /* public void Buy()
     {
         CompleteProject.StoreIAP.instance.BuyNonConsumable();
     }*/
    public void OpenCaution(string previosMenu)
    {
        previosMenu = PreviosMenu;
        if (previosMenu == "Stories")
        {
            StoriesMenu.SetActive(false);
        }
        if (previosMenu == "Games")
        {
            GamesMenu.SetActive(false);
        }
        Caution.SetActive(true);
    }
    public void ActivateMenu(GameObject Menu)
    {
        // ShareButton.SetActive(false);
        // ComunityButton.SetActive(false);
        // TemoHead.SetActive(false);
        MainMenu.SetActive(false);
        // ExitButton.SetActive(false);
        // ExitGlow.SetActive(false);
        // Sign.SetActive(false);
        if (Menu == LettersAndNumbersScreen)
        {
            PlayerPrefs.SetString("PreviosMainScreen", "DrawingLetters");
        }
        Menu.SetActive(true);
      /*  SeaOfNumbersText.text = ArabicFixer.Fix(PlayerPrefs.GetString("GameName"), true);
        PizzaCounterText.text = ArabicFixer.Fix("البيتزا والجمع", true);
        LearnToCountText.text = ArabicFixer.Fix("تيمو والاعداد", true);
        */
      // PizzaCounterText.text = ArabicFixer.Fix(PlayerPrefs.GetString("GameName"), true);
        // LearnToCountText.text = ArabicFixer.Fix(PlayerPrefs.GetString("GameName"), true);
        if (Menu == GamesScreen)
        {
            //  PreviosMenu = "Games";
            PlayerPrefs.SetString("PreviosMainScreen", "GamesScreen");
            Debug.Log(PreviosMenu);
            //  GamesScroll.horizontalNormalizedPosition = 0;
            //  GamesScroll.verticalNormalizedPosition = 0;
        }
        /*  else if (Menu.gameObject.name == "StoriesMenu")
          {
              PreviosMenu = "Stories";
              Debug.Log(PreviosMenu);

              // StoriesScroll.horizontalNormalizedPosition = 0;
              // StoriesScroll.verticalNormalizedPosition = 0;

          }*/
        PlayButtonSound();
    }
    void Update()
    {
        //if (Application.platform == RuntimePlatform.Android)
        {
            if (Input.GetKey(KeyCode.Escape))
            {
                Debug.Log("Back clicked");
                //if (LettersAndNumbersScreen.activeSelf)
                {
                    if (!OnBackClicked)
                    {
                        BackToMainMenu();
                        //ShareButton.SetActive(true);
                        // ExitButton.SetActive(true);
                        //ExitGlow.SetActive(true);
                        // TemoHead.SetActive(true);
                        //ComunityButton.SetActive(true);
                        LettersAndNumbersScreen.SetActive(false);
                        MainMenu.SetActive(true);
                        PlayButtonSound();
                        OnBackClicked = true;
                    }
                }
                /*  else if (StoriesAndSongsScreen.activeSelf)
                  {
                      if (!OnBackClicked)
                      {
                          StoriesAndSongsScreen.SetActive(false);
                          MainMenu.SetActive(true);
                          // TemoHead.SetActive(true);
                          //ShareButton.SetActive(true);
                          //ExitButton.SetActive(true);
                          //ExitGlow.SetActive(true);
                          // ComunityButton.SetActive(true);
                          PlayButtonSound();
                          OnBackClicked = true;
                      }
                  }
                  else if (GamesScreen.activeSelf)
                  {
                      if (!OnBackClicked)
                      {
                          GamesScreen.SetActive(false);
                          MainMenu.SetActive(true);
                          //ExitGlow.SetActive(true);
                          // ExitButton.SetActive(true);
                          PlayButtonSound();
                          OnBackClicked = true;
                      }
                  }
                  else if (Story.activeSelf)
                  {
                      if (!OnBackClicked)
                      {

                          Story.SetActive(false);
                          StoriesMenu.SetActive(true);
                          MainMenu.SetActive(false);
                          VideoID = 0;
                          for (int i = 0; i < DownloadVideos.Videos.Count; i++)
                          {
                              Destroy(DownloadVideos.Videos[i]);
                              // Destroy(MediaPlayerCtrl.seeker[i]);
                          }
                          VideoManager.Clear();
                          DownloadVideos.Videos.Clear();
                          // MediaPlayerCtrl.seeker.Clear();
                          PlayButtonSound();
                          OnBackClicked = true;
                      }
                  }
                  else if (MediaPlayer.activeSelf)
                  {
                      if (!OnBackClicked)
                      {
                          // BackGround.GetComponent<SpriteRenderer>().sprite = DefaultBackGround;
                          //MPC.Pause();
                          MediaPlayer.SetActive(false);
                          //  Story.SetActive(true);
                          PlayButton.SetActive(true);
                          MainMenu.SetActive(true);
                          StoriesMenu.SetActive(false);
                          PauseButton.SetActive(false);
                          Debug.Log(VideoID);
                          PlayButtonSound();
                          OnBackClicked = true;
                      }
                  }*/
                if (MainMenu.activeSelf)
                {
                    if (!OnBackClicked)
                    {
                        Application.Quit();
                        OnBackClicked = true;
                    }
                }
            }
            if (Input.GetKeyUp(KeyCode.Escape))
            {
                OnBackClicked = false;
            }
        }
        /*  if (AnimPlayed)
          {
              Bookanim.SetInteger("State", 1);
              AnimPlayed = false;
          }
          else
          {
              Bookanim.SetInteger("State", 0);
          }*/


        /* Debug.Log(DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>().Seeker.value);
         //Debug.Log(MediaPlayerCtrl.progress);
         Debug.Log("MaxValue" + MPC.GetDuration());*/
        //  Debug.Log(MPC.GetCurrentState());
        /* try
         {

             if (MPC.GetCurrentState() == MediaPlayerCtrl.MEDIAPLAYER_STATE.END)
             {
                 Debug.Log("Finish");
                 MPC.Stop();
                 MPC.SeekTo(0);
                 GoToNextStory();
                 if (VideoID == DownloadVideos.Videos.Count - 1)
                 {
                     {
                         Story.SetActive(true);
                         MediaPlayer.SetActive(false);
                         VideoID = 0;
                         MPC.Stop();
                         MPC.SeekTo(0);
                         PlayButton.SetActive(true);
                         PauseButton.SetActive(false);
                         BackGround.GetComponent<SpriteRenderer>().sprite = DefaultBackGround;
                     }
                 }
                 //  m_bFinish = false;
             }
         }
         catch (System.Exception)
         {

         }*/
        if (DownloadVideos.NoEnoughMemoryMenu)
        {
            NoEnoughMemorySign.SetActive(true);
            StoriesMenu.SetActive(false);
            Traffic.SetInteger("State", 0);
            DownloadVideos.NoEnoughMemoryMenu = false;
        }
    }
    public void SoundOn()
    {
        BackGroundMusic.Play();
        // BackGroundMusic.volume = .14f;
        FirstSoundOff = false;
        PlayerPrefs2.SetBool("Sound", true);
        Debug.Log("Soonde" + PlayerPrefs2.GetBool("Sound"));
        MusicOff.SetActive(false);
        MusicOn.SetActive(true);
    }
    public void SoundOff()
    {
        MusicOn.SetActive(false);
        MusicOff.SetActive(true);
        FirstSoundOff = true;
        PlayerPrefs2.SetBool("Sound", false);
        Debug.Log(PlayerPrefs2.GetBool("Sound"));
        BackGroundMusic.Pause();

    }
    public GameObject GamesScreen;
    public void BackToMainMenu()
    {
        if (LettersAndNumbersScreen.activeSelf || Input.GetKey(KeyCode.Escape))
        {
            ///ShareButton.SetActive(true);
            LettersAndNumbersScreen.SetActive(false);
            MainMenu.SetActive(true);
            PlayButtonSound();
            // ExitButton.SetActive(true);
            //ExitGlow.SetActive(true);
            // TemoHead.SetActive(true);
            // ComunityButton.SetActive(true);
        }
        if (StoriesAndSongsScreen.activeSelf || Input.GetKey(KeyCode.Escape))
        {
            StoriesAndSongsScreen.SetActive(false);
            MainMenu.SetActive(true);
            //ComunityButton.SetActive(true);
            PlayButtonSound();
            // TemoHead.SetActive(true);
            // ShareButton.SetActive(true);
            // ExitButton.SetActive(true);
            //ExitGlow.SetActive(true);
        }
        if (GamesScreen.activeSelf || Input.GetKey(KeyCode.Escape))
        {
            GamesScreen.SetActive(false);
            MainMenu.SetActive(true);
            //ComunityButton.SetActive(true);
            PlayButtonSound();
            // TemoHead.SetActive(true);
            // ShareButton.SetActive(true);
            // ExitButton.SetActive(true);
            //ExitGlow.SetActive(true);
        }

        if (ComunityWindow.activeSelf || Input.GetKey(KeyCode.Escape))
        {
            ComunityWindow.SetActive(false);
            MainMenu.SetActive(true);
            PlayButtonSound();
            //ExitGlow.SetActive(true);
            // ExitButton.SetActive(true);

        }
        if (ExitDialogue.activeSelf || Input.GetKey(KeyCode.Escape))
        {
            ExitDialogue.SetActive(false);
            //  BackGround.GetComponent<SpriteRenderer>().sprite = DefaultBackGround;
            MainMenu.SetActive(true);
            //ExitGlow.SetActive(true);
            // ExitButton.SetActive(true);
            PlayButtonSound();
        }
        /* if (Story.activeSelf || Input.GetKey(KeyCode.Escape))
         {
             Story.SetActive(false);
            // StoriesMenu.SetActive(true);
             VideoID = 0;
             for (int i = 0; i < DownloadVideos.Videos.Count; i++)
             {
                 Destroy(DownloadVideos.Videos[i]);
                 //  Destroy(MediaPlayerCtrl.seeker[i]);
             }
             VideoManager.Clear();
             DownloadVideos.Videos.Clear();
             // MediaPlayerCtrl.seeker.Clear();
             PlayButtonSound();
         }
         if (MediaPlayer.activeSelf || Input.GetKey(KeyCode.Escape))
         {
             // BackGround.GetComponent<SpriteRenderer>().sprite = DefaultBackGround;
             //MPC.Pause();
             if (PlayerPrefs2.GetBool("Sound") == true && !FirstSoundOff)
             {
                 BackGroundMusic.volume = .14f;
             }
             MediaPlayer.SetActive(false);
             //Story.SetActive(true);
             //PlayButton.SetActive(true);
             PauseButton.SetActive(false);
             Debug.Log(VideoID);
             PlayButtonSound();
         }*/
        PlayerPrefs.SetString("PreviosMainScreen", "");
    }
    public void GoToRight()
    {
        if (StoriesMenu.activeSelf)
        {
            StoriesList.transform.position += MoveOfsset;
        }
        if (GamesMenu.activeSelf)
        {
            GamesList.transform.position += MoveOfsset;
        }
        PlayButtonSound();
    }
    public void GoToLeft()
    {
        StoriesList.transform.position -= MoveOfsset;
        GamesList.transform.position -= MoveOfsset;
        PlayButtonSound();
    }
    public void PlayVideo()
    {
        //MPC.Play();
        m_bFinish = false;
        PlayButton.SetActive(false);
        PauseButton.SetActive(true);
    }
    public void PauseVideo()
    {
        // MPC.Pause();
        PauseButton.SetActive(false);
        PlayButton.SetActive(true);
    }
    public void PlaySound()
    {
        foreach (var item in DownloadVideos.Videos)
        {
            // item.GetComponent<MediaPlayerCtrl>().SetVolume(1.0f);
        }
        SoundOffButton.SetActive(false);
        SoundOnButton.SetActive(true);
    }
    public void PauseSound()
    {
        foreach (var item in DownloadVideos.Videos)
        {
            // item.GetComponent<MediaPlayerCtrl>().SetVolume(0.0f);
        }
        SoundOnButton.SetActive(false);
        SoundOffButton.SetActive(true);
    }
    public void GoToStory()
    {
        BackGroundMusic.volume = 0;
        foreach (GameObject go in DownloadVideos.Videos)
        {
            go.SetActive(false);
        }
        if (VideoID >= 0 && VideoID < DownloadVideos.Videos.Count)
        {
            //VideoID = 0;
            DownloadVideos.Videos[VideoID].SetActive(true);
            //  MPC = DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>();
            // MPC.Stop();
            // MPC.SeekTo(0);
            //m_bFinish = false;
            // DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>().Seeker = Seeker;
            // LoadVideo();
        }
        if (VideoID == DownloadVideos.Videos.Count - 1)
        {
            RightButton.SetActive(false);
            LeftButton.SetActive(true);
        }

        if (VideoID == 0)
        {
            LeftButton.SetActive(false);
            RightButton.SetActive(true);
        }
        // BackGround.GetComponent<SpriteRenderer>().sprite = MediaPlayerBackGround;
        ShareButton.SetActive(false);
        // ExitButton.SetActive(false);
        //ExitGlow.SetActive(false);

        ComunityButton.SetActive(false);
        // TemoHead.SetActive(false);
        MediaPlayer.SetActive(true);
        Story.SetActive(false);
        PlayButtonSound();
    }
    public void GoToNextStory()
    {
        Debug.Log("GoToNextStoryCalled");
        if (VideoID >= 0 && VideoID < DownloadVideos.Videos.Count - 1)
        {
            // MPC.Pause();
            //  MPC = DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>();
            //MPC.Stop();
            //MPC.SeekTo(0);
            // Debug.Log(MPC.GetCurrentState());
            Debug.Log(VideoID);
            VideoID++;
            Debug.Log(VideoID);
            //MPC.OnEnd += OnEnd;
            //MPC = DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>();
            //Debug.Log(MPC.GetCurrentState());
            // MPC.Play();
            // m_bFinish = false;
            // Debug.Log(DownloadVideos.Videos.Count);
            //  DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>().Seeker = Seeker;
            LoadVideo();
            PlayButtonSound();
            if (VideoPlayerLoaded)
            {
                StartCoroutine(WaitForLoadingVideo());
            }
            //Debug.Log(MPC.GetCurrentState());
            PlayButton.SetActive(true);
            PauseButton.SetActive(false);
            /* if (SoundOffButton.activeSelf)
             {
                 SoundOffButton.SetActive(false);
                 SoundOnButton.SetActive(true);
             }*/
            // Debug.Log(VideoID);
        }
        LeftButton.SetActive(true);
        if (VideoID == DownloadVideos.Videos.Count - 1)
        {
            RightButton.SetActive(false);
        }
    }
    public void GoToPerviosStory()
    {
        if (VideoID >= 0 && VideoID < DownloadVideos.Videos.Count)
        {
            //    Debug.Log(MPC.GetCurrentState());
            Debug.Log(VideoID);
            VideoID--;
            Debug.Log(VideoID);
            //MPC.OnEnd += OnEnd;
            //  MPC = DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>();
            // Debug.Log(MPC.GetCurrentState());
            // MPC.Play();
            // m_bFinish = false;
            // Debug.Log(DownloadVideos.Videos.Count);

            // DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>().Seeker = Seeker;
            LoadVideo();
            // MPC = DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>();
            // MPC.Stop();
            // MPC.SeekTo(0);
            //MPC.Stop();
            PlayButtonSound();
            if (VideoPlayerLoaded)
            {
                StartCoroutine(WaitForLoadingVideo());
            }
            //Debug.Log(MPC.GetCurrentState());
            //PlayButton.SetActive(true);
            //PauseButton.SetActive(false);
            /*if (SoundOffButton.activeSelf)
            {
                SoundOffButton.SetActive(false);
                SoundOnButton.SetActive(true);
            }*/
            // Debug.Log(VideoID);
        }
        /* MPC = DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>();
         MPC.Stop();
         VideoID--;
         MPC.Pause();
         MPC.OnEnd += OnEnd;
         MPC = DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>();
         DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>().Seeker = Seeker;
         LoadVideo();
         PlayButton.SetActive(true);
         PauseButton.SetActive(false);
         if (PlayButton.activeSelf)
         {
             MPC.Pause();
         }
         PauseButton.SetActive(false);
         if (SoundOffButton.activeSelf)
         {
             SoundOffButton.SetActive(false);
             SoundOnButton.SetActive(true);
         }
         //   Debug.Log(VideoID);
     }*/
        RightButton.SetActive(true);
        if (VideoID == 0)
        {
            LeftButton.SetActive(false);
        }
        PlayButtonSound();
    }
    public void LoadVideo()
    {
        if (DownloadVideos.Videos == null)
        {
            return;
        }
        if (!(VideoID >= 0 && VideoID < DownloadVideos.Videos.Count))
        {
            return;
        }
        if (DownloadVideos.Videos[VideoID] == null)
        {
            return;
        }
        HideVideos();
        DownloadVideos.Videos[VideoID].SetActive(true);
        VideoPlayerLoaded = true;
        //MPC = DownloadVideos.Videos[VideoID].GetComponent<MediaPlayerCtrl>();
        //MPC.Play();
        //m_bFinish = false;
    }
    private void HideVideos()
    {
        if (DownloadVideos.Videos == null)
        {
            return;
        }
        foreach (GameObject video in DownloadVideos.Videos)
        {
            if (video != null)
                video.SetActive(false);
        }
    }
    public void GoToStoryWindow()
    {
        ShareButton.SetActive(false);
        // ExitButton.SetActive(false);
        //ExitGlow.SetActive(false);
        ComunityButton.SetActive(false);
        //TemoHead.SetActive(false);
        // BackGround.GetComponent<SpriteRenderer>().sprite = MediaPlayerBackGround;
        Story.SetActive(true);
        StoriesMenu.SetActive(false);
        SoundOffButton.SetActive(false);
        SoundOnButton.SetActive(true);
        PlayButtonSound();

    }
    public void GoToComunityWindow()
    {
        // Head.SetInteger("State", 1);
        //Head.transform.position = Vector3.Lerp(Head.transform.position, new Vector3(Head.transform.position.x, 2.18f, Head.transform.position.z), 1);
        StartCoroutine(wait());
        ComunityWindow.SetActive(true);
        MainMenu.SetActive(false);
        StoriesMenu.SetActive(false);
        GamesMenu.SetActive(false);
        // ExitButton.SetActive(false);
        //  ExitGlow.SetActive(false);
        PlayButtonSound();
    }
    string PreviosMenu;
    public GameObject Caution;
    public void ExitCaution(string Previosmenu)
    {
        Previosmenu = PreviosMenu;
        if (Previosmenu == "Stories")
        {
            Caution.SetActive(false);
            StoriesMenu.SetActive(true);
        }
        else if (Previosmenu == "Games")
        {
            Caution.SetActive(false);
            GamesMenu.SetActive(true);
        }
    }
    public void StartAnimator()
    {
        AnimPlayed = true;
        Debug.Log(AnimPlayed);
    }
    /* public void ChangValueClick()
     {
         if (MPC.GetCurrentState() == MediaPlayerCtrl.MEDIAPLAYER_STATE.PLAYING || MPC.GetCurrentState() == MediaPlayerCtrl.MEDIAPLAYER_STATE.PAUSED)
         {
             Change = true;
             MPC.SeekTo((int)Seeker.value);
         }
     }
     public void ChangeValueDrag()
     {
         if (MPC.GetCurrentState() == MediaPlayerCtrl.MEDIAPLAYER_STATE.PLAYING || MPC.GetCurrentState() == MediaPlayerCtrl.MEDIAPLAYER_STATE.PAUSED)
         {
             Change = true;
             MPC.SeekTo((int)Seeker.value);
         }
     }*/
    /* public void ChangeValueUp()
     {
         if (MPC.GetCurrentState() == MediaPlayerCtrl.MEDIAPLAYER_STATE.PLAYING || MPC.GetCurrentState() == MediaPlayerCtrl.MEDIAPLAYER_STATE.PAUSED)
         {
             Change = false;
             MPC.SeekTo((int)Seeker.value);
         }

     }*/
    private void PlayButtonSound()
    {
        if (buttonSound != null)
            AudioSource.PlayClipAtPoint(buttonSound, Vector3.zero, 4f);//play the cheering sound effect
    }
    IEnumerator WaitForLoadingVideo()
    {
        yield return new WaitForSeconds(.1f);
        PlayVideo();
    }
    IEnumerator wait()
    {
        yield return new WaitForSeconds(.8f);
        // Head.transform.position = Vector3.Lerp(Head.transform.position, new Vector3(Head.transform.position.x, 1.11f, Head.transform.position.z), 2);
        Head.SetInteger("State", 0);
    }
    public void ConfirmExit()
    {
        Application.Quit();
        // PlayButtonSound();
    }
    public void BackFormExitDialogue()
    {
        ExitDialogue.SetActive(false);
        MainMenu.SetActive(true);
        // TemoHead.SetActive(true);
        ShareButton.SetActive(true);
        ComunityButton.SetActive(true);
        // ExitButton.SetActive(true);
        //ExitGlow.SetActive(true);
        PlayButtonSound();
        // BackGround.GetComponent<SpriteRenderer>().sprite = DefaultBackGround;

    }
    public void ExitGame()
    {
        ExitDialogue.SetActive(true);
        // ExitButton.SetActive(false);
        MainMenu.SetActive(false);
        // TemoHead.SetActive(false);
        ShareButton.SetActive(false);
        ComunityButton.SetActive(false);
        //ExitGlow.SetActive(false);
        //  BackGround.GetComponent<SpriteRenderer>().sprite = PopUpBackGround;
        PlayButtonSound();
    }
    void OnEnd()
    {
        m_bFinish = true;
    }
}