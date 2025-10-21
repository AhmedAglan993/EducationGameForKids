using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using UnityEngine.Networking;
using System.IO;
using UnityEngine.EventSystems;
using TheNextFlow.UnityPlugins;
//using ArabicSupport;

public class DownloadVideos : MonoBehaviour
{
    public Image StoryButtonImage;
    public List<Texture> VideoSplash;
    public static GameObject Video;
    public Dictionary<int, WWW> www;
    public static List<GameObject> Videos;
    public Slider Seeker;
    public GameObject VideoPlayer;
    private List<int> ButtonId;
    public List<GameObject> StoryButton;
    public List<GameObject> DownloadButton;
    public List<GameObject> ExitDownloadButton;
    public List<GameObject> BuySign;
    public List<GameObject> LoadingImage;
    public List<Image> loadingBar;
    public List<string> VideoUrl;
    List<bool> updated;
    public static List<string> VideoName;
    public List<string> path;
    List<string> EncodedURl;
    public List<int> VideoCount;
    public GameObject VideoManager;
    public GameObject mainMenuManager;
    public bool m_bFinish = false;
    public AudioClip buttonSound;
    public AudioClip FinishDownloadSound;
    public int baseTH = 6;
    public int basePPI = 210;
    public int dragTH = 0;
    long freeSize;
    public static bool NoEnoughMemoryMenu;
    public List<long> fileSize;
    public GameObject StoryPrefab;
    public RectTransform StoryPrefabParent;
    public List<GameObject> StroiesButtonsList;
    public List<GameObject> StroiesNamesList;
    public List<string> ImageUrls;
    public GameObject Loader;
    public static List<string> ImageName;
    // public List<string> ImageUrls;
    public List<string> StoriesNames;
    public List<Text> StoriesNamesText;
    int pagesCounter;
    // Use this for initialization
    private void Awake()
    {
        Application.logMessageReceived += HandleException;
    }
    private string m_Writer;
    private int m_ExceptionCount = 0;
    private void HandleException(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Exception)
        {
            m_ExceptionCount++;
            m_Writer = string.Format("{0}: {1}\n{2}", type, condition, stackTrace);
            Debug.Log("Exception! ");
        }
    }
    IEnumerator Start()
    {
        VideoUrl = new List<string>();
        VideoName = new List<string>();
        ButtonId = new List<int>();
        path = new List<string>();
        Videos = new List<GameObject>();
        EncodedURl = new List<string>();
        ImageUrls = new List<string>();
        VideoCount = new List<int>();
        updated = new List<bool>();
        StoryButton = new List<GameObject>();
        loadingBar = new List<Image>();
        LoadingImage = new List<GameObject>();
        DownloadButton = new List<GameObject>();
        ExitDownloadButton = new List<GameObject>();
        www = new Dictionary<int, WWW>();
        yield return new WaitForSeconds(.1f);
        ImageIcon = new List<Texture2D>();
        string txt = PlayerPrefs.GetString("s");
        wwwww = new List<WWW>();
        StoriesNames = new List<string>();
        Stories myObject = new Stories();
        StroiesNamesList = new List<GameObject>();
        StoriesNamesText = new List<Text>();
        ImageURls = new List<WWW>();
        ImageName = new List<string>();
        if (txt != null)
        {

            //Debug.Log(responses[n]);
            myObject = JsonUtility.FromJson<Stories>(txt);
            // Debug.Log(myObject.stories.Count);
            for (int i = 0; i < myObject.stories.Count; i++)
            {
                //Debug.Log(responses[n]);
                if (myObject.stories[i].videos_url != "")
                {
                    VideoUrl.Add(myObject.stories[i].videos_url);
                    ImageUrls.Add(myObject.stories[i].image_url);
                    Debug.Log(VideoUrl[i]);
                    StoriesNames.Add(myObject.stories[i].title);
                    fileSize.Add(myObject.stories[i].videos_filesize);
                    Debug.Log("File Size: " + fileSize[i]);
                    //Debug.Log(myObject.stories[i].file_url);
                    updated.Add(myObject.stories[i].updated);
                    Debug.Log("Updated: " + updated[i]);
                    EncodedURl.Add(Uri.EscapeUriString(myObject.stories[i].videos_url));
                    //Debug.Log(EncodedURl[i]);
                    VideoCount.Add(myObject.stories[i].videos_count);
                    Debug.Log(VideoCount[i]);
                    VideoName.Add(Path.GetFileName(myObject.stories[i].videos_url));
                    ImageName.Add(Path.GetFileName(myObject.stories[i].image_url));
                    Debug.Log(VideoName[i]);
                }
            }

            // "/ mnt / sdcard /"
        }
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Loader.SetActive(false);
        }
        else
        {
            for (int i = 0; i < ImageUrls.Count; i++)
            {

                StartCoroutine(SaveImages(ImageUrls[i], i));
                Debug.Log(ImageUrls[i]);
            }
        }
        for (int i = 0; i < VideoUrl.Count; i++)
        {
            StroiesButtonsList.Add(Instantiate(StoryPrefab));
            StroiesButtonsList[i].transform.SetParent(StoryPrefabParent.transform, false);
            DownloadButton.Add(StroiesButtonsList[i].transform.GetChild(1).gameObject);
            StoryButton.Add(StroiesButtonsList[i].transform.GetChild(0).gameObject);
            loadingBar.Add(StroiesButtonsList[i].transform.GetChild(4).gameObject.transform.GetChild(0).GetComponent<Image>());
            LoadingImage.Add(StroiesButtonsList[i].transform.GetChild(4).gameObject);
            StroiesNamesList.Add(StroiesButtonsList[i].transform.GetChild(2).gameObject);
            StoriesNamesText.Add(StroiesNamesList[i].transform.GetChild(0).gameObject.GetComponent<Text>());
            ExitDownloadButton.Add(StroiesButtonsList[i].transform.GetChild(3).gameObject);
        }
        for (int i = 0; i < StroiesButtonsList.Count; i++)
        {
            StroiesButtonsList[i].SetActive(false);
        }

        for (int i = 0; i < StoryButton.Count; i++)
        {
            StartCoroutine(DownloadImage(ImageUrls[i], i));
        }
        for (int i = 0; i < StoriesNames.Count; i++)
        {
         //   StoriesNamesText[i].text = ArabicFixer.Fix(StoriesNames[i]);
        }
        for (int i = 0; i < EncodedURl.Count; i++)
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                IntPtr obj_context = AndroidJNI.FindClass("android/content/ContextWrapper");
                using (AndroidJavaClass cls_UnityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    IntPtr method_getFilesDir = AndroidJNIHelper.GetMethodID(obj_context, "getFilesDir", "()Ljava/io/File;");
                    using (AndroidJavaObject obj_Activity = cls_UnityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                    {
                        IntPtr file = AndroidJNI.CallObjectMethod(obj_Activity.GetRawObject(), method_getFilesDir, new jvalue[0]);
                        IntPtr obj_file = AndroidJNI.FindClass("java/io/File");
                        IntPtr method_getAbsolutePath = AndroidJNIHelper.GetMethodID(obj_file, "getAbsolutePath", "()Ljava/lang/String;");
                        path.Add(AndroidJNI.CallStringMethod(file, method_getAbsolutePath, new jvalue[0]));
                        Debug.Log(path[i]);
                        // File.Delete(path[i] + VideoName[i]);
                    }
                }
            }
            else if (Application.platform == RuntimePlatform.IPhonePlayer)
            {
                path.Add(Application.dataPath.Replace("game.app/Data", "/Documents/"));
            }
        }
        for (int i = 0; i < path.Count; i++)
        {
            Debug.Log(path[i] + VideoName[i].Replace(".zip", ""));
            Debug.Log(File.Exists(path[i] + VideoName[i]));
            if ((!File.Exists(path[i] + VideoName[i])) || myObject.stories[i].updated == true)
            {
                DownloadButton[i].SetActive(true);
                StoryButton[i].GetComponent<Selectable>().interactable = false;
                loadingBar[i].fillAmount = 0;
                LoadingImage[i].SetActive(false);
            }
            else
            {
                DownloadButton[i].SetActive(false);
                LoadingImage[i].SetActive(false);
                StoryButton[i].GetComponent<Selectable>().interactable = true;
            }
            if (i > 2)
            {
                if (PlayerPrefs.GetString("user") == "free_user")
                {
                    DownloadButton[i].GetComponent<Selectable>().interactable = false;
                    BuySign[i - 3].SetActive(true);
                }
                else if (PlayerPrefs.GetString("user") == "premium_user")
                {
                    DownloadButton[i].GetComponent<Selectable>().interactable = true;
                    BuySign[i - 3].SetActive(false);
                }
            }
        }
        for (int n = 0; n < EncodedURl.Count; n++)
        {
            Button b = DownloadButton[n].GetComponent<Button>();
            ButtonId.Add(n);
            AddDownloadListener(b, EncodedURl[n], ButtonId[n]);
        }
        for (int m = 0; m < EncodedURl.Count; m++)
        {
            Button b = StoryButton[m].GetComponent<Button>();
            Debug.Log(path[m]);
            AddPlayListener(b, path[m], ButtonId[m], VideoCount[m]);
        }
        for (int m = 0; m < EncodedURl.Count; m++)
        {
            Button b = ExitDownloadButton[m].GetComponent<Button>();
            Debug.Log(path[m]);
            AddExitDownloadListener(b, ButtonId[m]);
        }

        if (Application.platform == RuntimePlatform.Android)
        {
            var jc = new AndroidJavaClass("android.os.Environment");
            var filee = jc.CallStatic<AndroidJavaObject>("getDataDirectory");
            var pathh = filee.Call<string>("getAbsolutePath");
            var stat = new AndroidJavaObject("android.os.StatFs", pathh);
            var blocks = stat.Call<long>("getAvailableBlocksLong");
            var blockSize = stat.Call<long>("getBlockSizeLong");
            freeSize = blocks * blockSize;
            Debug.Log("Free size: " + freeSize.ToString());
        }
    }
    public List<Texture2D> ImageIcon;
    int Counter = 0;
    List<WWW> wwwww;
    List<WWW> ImageURls;
    IEnumerator SaveImages(string url, int ImageID)
    {
        if (!File.Exists(path[ImageID] + ImageName[ImageID]))
        {
            Debug.Log(url + " " + ImageID);
            ImageURls.Add(new WWW(url));
            yield return ImageURls[ImageID];
            if (ImageURls[ImageID].isDone)
            {

                byte[] bytes = ImageURls[ImageID].bytes;
                FileStream video = new FileStream(path[ImageID] + ImageName[ImageID], FileMode.Create, FileAccess.ReadWrite);
                video.Write(bytes, 0, bytes.Length);
                video.Close();
                Debug.Log(Application.dataPath + "/" + ImageName[ImageID]);

            }
        }
    }
    IEnumerator DownloadImage(string URl, int ButtonId)
    {
        wwwww.Add(new WWW(URl));
        yield return wwwww[ButtonId];
        if (wwwww[ButtonId].isDone)
        {
            StroiesButtonsList[ButtonId].SetActive(true);
            Texture2D image = wwwww[ButtonId].texture;
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                if (File.Exists(path[ButtonId] + ImageName[ButtonId]))
                {
                    Debug.Log("Image has been found");
                    byte[] data = File.ReadAllBytes(path[ButtonId] + ImageName[ButtonId]);
                    Texture2D texture = new Texture2D(64, 64, TextureFormat.ARGB32, false);
                    texture.LoadImage(data);
                    StoryButton[ButtonId].GetComponent<Image>().sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100.0f);
                }
            }
            else
            {
                StoryButton[ButtonId].GetComponent<Image>().sprite = Sprite.Create(image, new Rect(0.0f, 0.0f, image.width, image.height), new Vector2(0.5f, 0.5f), 100.0f);
                Counter++;
                if (Counter == StoryButton.Count)
                {
                    Loader.SetActive(false);
                }
                Debug.Log("counter: " + Counter);

            }
        }
    }
    private void AddDownloadListener(Button b, string url, int ButtonID)
    {
        b.onClick.AddListener(() => DownloadVideo(url, ButtonID));
    }
    private void AddPlayListener(Button b, string path, int ButtonID, int VideoCount)
    {
        b.onClick.AddListener(() => CreatFile(path, ButtonID, VideoCount));
    }
    private void AddExitDownloadListener(Button b, int ButtonID)
    {
        b.onClick.AddListener(() => ExitDownloader(ButtonID));
    }
    public void ExitDownloader(int buttonId)
    {
        StopCoroutine("Downloadv");
        if (www[buttonId] != null)
        {
            www[buttonId].Dispose();
        }
        DownloadButton[buttonId].SetActive(true);
        DownloadButton[buttonId].GetComponent<Selectable>().interactable = true;
        ExitDownloadButton[buttonId].SetActive(false);
        loadingBar[buttonId].fillAmount = 0;
        www.Remove(buttonId);
    }
    private void Update()
    {

    }
    public void DownloadVideo(string url, int ButtonID)
    {
        if (Application.internetReachability != NetworkReachability.NotReachable)
        {
            StartCoroutine(Downloadv(url, ButtonID));
            DownloadButton[ButtonID].SetActive(false);
            ExitDownloadButton[ButtonID].SetActive(true);
            LoadingImage[ButtonID].SetActive(true);
            Debug.Log(url);
        }
        else
        {
            AndroidNativePopups.OpenToast("تأكد من الاتصال بالانترنت", AndroidNativePopups.ToastDuration.Short);
        }
    }
    private IEnumerator Downloadv(string url, int buttonID)
    {
        Stories x = new Stories();

        if (fileSize[buttonID] < freeSize + 20)
        {
            www.Add(buttonID, new WWW(url));
            PlayButtonSound();
            while (!www[buttonID].isDone)
            {
                float m_CurrentValue;
                m_CurrentValue = www[buttonID].progress;
                loadingBar[buttonID].fillAmount = m_CurrentValue;
                // Application.runInBackground = true;
                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    AndroidNativePopups.OpenToast("تأكد من الاتصال بالانترنت", AndroidNativePopups.ToastDuration.Short);
                    break;
                }
                yield return null;
            }
            if (www[buttonID].isDone)
            {
                PlayFinishDownloadSound();
                for (int i = 0; i < EncodedURl.Count; i++)
                {
                    if (EncodedURl[i] == url)
                    {
                        if (!File.Exists(path[i]) && www[buttonID].error == null)
                        {
                            Debug.Log("Downloaded: " + EncodedURl[i]);
                            DownloadButton[i].SetActive(false);
                            LoadingImage[i].SetActive(false);
                            ExitDownloadButton[i].SetActive(false);
                            StoryButton[i].GetComponent<Selectable>().interactable = true;
                        }
                        else
                        {
                            DownloadButton[i].SetActive(true);
                            StoryButton[i].GetComponent<Selectable>().interactable = false;
                            loadingBar[i].fillAmount = 0;
                        }
                    }
                }
                // updated[i] = false;
                x = JsonUtility.FromJson<Stories>(PlayerPrefs.GetString("s"));
                x.stories[buttonID].updated = false;
                string s = JsonUtility.ToJson(x);
                PlayerPrefs.SetString("s", s);
                Debug.Log(PlayerPrefs.GetString("s"));
            }
            yield return www[buttonID];
            {
                if (www[buttonID].error != null)
                {
                    AndroidNativePopups.OpenToast("تأكد من الاتصال بالانترنت", AndroidNativePopups.ToastDuration.Short);
                    throw new Exception("There is an error: " + www[buttonID].error);
                }
            }
        }
        else
        {
            Debug.Log("Free Some Space");
            DownloadButton[buttonID].SetActive(true);
            StoryButton[buttonID].GetComponent<Selectable>().interactable = false;
            loadingBar[buttonID].fillAmount = 0;
            NoEnoughMemoryMenu = true;
        }
    }
    public void CreatFile(string path, int buttonID, int VideoCount)
    {
        /*  Sprite ButtonSprite = StoryButton[buttonID].GetComponent<Image>().sprite;
          Debug.Log("Button Sprite: " + ButtonSprite.name);
          StoryButtonImage.GetComponent<Image>().sprite = ButtonSprite;

          // Directory.CreateDirectory("Videos/" + VideoName[buttonID].Replace(".zip", "") + "ex");
          if (VideoManager != null)
          {
              for (int i = 0; i < VideoCount; i++)
              {
                  Videos.Add(Instantiate(VideoManager));
                  Videos[i].transform.parent = VideoPlayer.transform;
                  mainMenuManager.GetComponent<MainMenuManager>().VideoManager.Add(Videos[i]);
              }
          }
          Videos[0].GetComponent<Renderer>().material.mainTexture = VideoSplash[buttonID];*/
        Debug.Log(File.Exists(path + VideoName[buttonID]));
        if (!File.Exists(path + VideoName[buttonID]))
        {
            byte[] bytes = www[buttonID].bytes;
            FileStream video = new FileStream(path + VideoName[buttonID], FileMode.Create, FileAccess.ReadWrite);
            video.Write(bytes, 0, bytes.Length);
            video.Close();
            FileInfo file = new FileInfo(path + VideoName[buttonID]);
            Debug.Log("File size on disk: " + file.Length);
            Handheld.PlayFullScreenMovie(path + VideoName[buttonID], Color.black, FullScreenMovieControlMode.Full, FullScreenMovieScalingMode.Fill);
            /* // File.WriteAllBytes(path, bytes);
             // mpc.Load("file:///sdcard/SongFiles/" + VideoName[buttonID]);
             // MediaPlayerCtrl.m_strFileName = "file:///sdcard/SongFiles/" + VideoName[buttonID];
             // Directory.Delete("/mnt/sdcard/" + VideoName[0].Replace(".zip", ""));
             if (fileSize[buttonID] == file.Length)
             {
                 ZipUtil.Unzip(path + VideoName[buttonID], path + "/" + VideoName[buttonID].Replace(".zip", "/"));
                 Debug.Log(path + "/" + VideoName[buttonID]);
                 var info = new DirectoryInfo(path + "/" + VideoName[buttonID].Replace(".zip", ""));
                 FileInfo[] fileinfo = info.GetFiles("*.*");
                 for (int i = 0; i < VideoCount; i++)
                 {
                     Debug.Log(fileinfo[i]);
                     Videos[i].GetComponent<MediaPlayerCtrl>().m_strFileName = "file:///" + path + "/" + VideoName[buttonID].Replace(".zip", "/" + fileinfo[i]);
                     //Debug.Log(File.Exists("/mnt/sdcard/" + VideoName[0].Replace(".zip", "/" + "10-10.mp4")));
                     //Debug.Log(Videos[i].GetComponent<MediaPlayerCtrl>().m_strFileName = "file:///sdcard/" + VideoName[0].Replace(".zip", "/" + "10-10.mp4"));
                 }
             }
             else
             {
                 DownloadButton[buttonID].SetActive(true);
                 StoryButton[buttonID].GetComponent<Selectable>().interactable = false;
                 loadingBar[buttonID].fillAmount = 0;
             }*/
        }
        else
        {
            FileInfo file = new FileInfo(path + VideoName[buttonID]);
            Debug.Log("File size on disk: " + file.Length);
            if (fileSize[buttonID] == file.Length)
            {
                Handheld.PlayFullScreenMovie(path + VideoName[buttonID], Color.black, FullScreenMovieControlMode.Full, FullScreenMovieScalingMode.Fill);
                //     var info = new DirectoryInfo(path + "/" + VideoName[buttonID].Replace(".zip", ""));
                //   FileInfo[] fileinfo = info.GetFiles("*.*");
                // Debug.Log(fileinfo.Length);
                /*for (int i = 0; i < VideoCount; i++)
                {
                    Debug.Log(fileinfo[i]);
                    Videos[i].GetComponent<MediaPlayerCtrl>().m_strFileName = "file:///" + path + "/" + VideoName[buttonID].Replace(".zip", "/" + fileinfo[i]);
                    // Debug.Log(Videos[i - 1].GetComponent<MediaPlayerCtrl>().m_strFileName);
                }*/
            }
            else
            {
                DownloadButton[buttonID].SetActive(true);
                StoryButton[buttonID].GetComponent<Selectable>().interactable = false;
                loadingBar[buttonID].fillAmount = 0;
            }
        }

        //byte[] bytes = www.bytes;
        //  "file:///sdcard/" + VideoName[i]
    }
    private void PlayButtonSound()
    {
        if (buttonSound != null)
            AudioSource.PlayClipAtPoint(buttonSound, Vector3.zero, 4f);//play the cheering sound effect
    }
    private void PlayFinishDownloadSound()
    {
        if (FinishDownloadSound != null)
            AudioSource.PlayClipAtPoint(FinishDownloadSound, Vector3.zero, 4f);//play the cheering sound effect
    }

    // Update is called once per frame

}