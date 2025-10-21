using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using TheNextFlow.UnityPlugins;

[System.Serializable]
public class LoadTheScene : MonoBehaviour
{
    public Dictionary<int, WWW> www;
    public List<int> ButtonID;
    public string[] scenePath;
    public List<GameObject> LoadingImage;
    public List<Image> loadingBar;
    public List<string> AssetBundle;
    public static Dictionary<int, AssetBundle> assetBundle;
    public List<GameObject> GameButton;
    public List<GameObject> DownloadButton;
    public List<GameObject> BuySign;
    private bool Downloaded;
    public int version;
    public static bool Loaded = false;
    Stories myObject;
    public AudioClip buttonSound;
    int CurruntLoadingBar;
    public int baseTH = 6;
    public int basePPI = 210;
    public int dragTH = 0;
    public AudioClip FinishDownloadSound;
    long freeSize;
    public List<long> fileSize;
    public List<GameObject> ExitDownload;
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
        AssetBundle = new List<string>();
        ButtonID = new List<int>();
        assetBundle = new Dictionary<int, AssetBundle>();
        www = new Dictionary<int, WWW>();
        yield return new WaitForSeconds(.1f);
        string txt = PlayerPrefs.GetString("s");
        if (txt != null)
        {
            myObject = new Stories();
            myObject = JsonUtility.FromJson<Stories>(txt);
            for (int i = 0; i < myObject.stories.Count; i++)
            {
                if (myObject.stories[i].file_url.Contains("temoland.com") && myObject.stories[i].file_url != "")
                {
                    AssetBundle.Add(myObject.stories[i].file_url);
                    fileSize.Add(myObject.stories[i].file_filesize);
                    // Debug.Log("File Size: " + fileSize[i]);
                }
            }

            Debug.Log(AssetBundle.Count);
            for (int i = 0; i < DownloadButton.Count; i++)
            {
                if (Caching.IsVersionCached(AssetBundle[i], version))
                {
                    www.Add(i, WWW.LoadFromCacheOrDownload(AssetBundle[i], version));
                    yield return www[i];
                    
                    assetBundle.Add(i, www[i].assetBundle);
                }
            }
            for (int i = 0; i < DownloadButton.Count; i++)
            {
                if (Caching.IsVersionCached(AssetBundle[i], version))
                {
                    DownloadButton[i].SetActive(false);
                    LoadingImage[i].SetActive(false);
                    GameButton[i].GetComponent<Selectable>().interactable = true;
                    ExitDownload[i].SetActive(false);
                    Debug.Log("Cashed");
                }
                else
                {
                    DownloadButton[i].SetActive(true);
                    GameButton[i].GetComponent<Selectable>().interactable = false;
                    ExitDownload[i].SetActive(false);
                    LoadingImage[i].SetActive(false);
                    loadingBar[i].fillAmount = 0;
                    Debug.Log("Not Cashed");
                }
                if (i > 2)
                {
                    Debug.Log("i>2");
                    if (PlayerPrefs.GetString("user") == "free_user")
                    {
                        Debug.Log("free user");
                        DownloadButton[i].GetComponent<Selectable>().interactable = false;
                        BuySign[i - 3].SetActive(true);
                    }
                    else if (PlayerPrefs.GetString("user") == "premium_user")
                    {
                        Debug.Log("premium user");
                        DownloadButton[i].GetComponent<Selectable>().interactable = true;
                        BuySign[i - 3].SetActive(false);
                    }
                }
            }
        }
        for (int n = 0; n < DownloadButton.Count; n++)
        {
            if (AssetBundle[n].Contains("temoland.com"))
            {
                Debug.Log("downloadButton");
                Button b = DownloadButton[n].GetComponent<Button>();
                ButtonID.Add(n);
                AddListenr(b, AssetBundle[n], ButtonID[n]);
            }
        }
        for (int m = 0; m < DownloadButton.Count; m++)
        {
            Button b = GameButton[m].GetComponent<Button>();
            AddListener(b, ButtonID[m]);
        }
        for (int m = 0; m < DownloadButton.Count; m++)
        {
            Button b = ExitDownload[m].GetComponent<Button>();
            AddExitListener(b, ButtonID[m], AssetBundle[m]);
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
    void AddListenr(Button b, string url, int ButtonId)
    {
        b.onClick.AddListener(() => DownloadGame(url, ButtonId));
    }
    void AddListener(Button b, int ButtonId)
    {
        b.onClick.AddListener(() => GoToGame(ButtonId));
    }
    void AddExitListener(Button b, int ButtonId, string url)
    {
        b.onClick.AddListener(() => ExitDownloader(ButtonId, url));
    }
    public void ExitDownloader(int buttonId, string url)
    {
        StopCoroutine("Download");
        if (www[buttonId] != null)
        {
            www[buttonId].Dispose();
            //    www[buttonId] = null;
        }
        DownloadButton[buttonId].SetActive(true);
        DownloadButton[buttonId].GetComponent<Selectable>().interactable = true;
        ExitDownload[buttonId].SetActive(false);
        loadingBar[buttonId].fillAmount = 0;
        LoadingImage[buttonId].SetActive(false);
        www.Remove(buttonId);
    }

    public void DownloadGame(string url, int buttonID)
    {
        if (Application.internetReachability != NetworkReachability.NotReachable)
        {
            Debug.Log(buttonID);
            StartCoroutine(Download(url, buttonID));
            DownloadButton[buttonID].GetComponent<Selectable>().interactable = false;
            ExitDownload[buttonID].SetActive(true);
        }
        else
        {
            AndroidNativePopups.OpenToast("تأكد من الاتصال بالانترنت", AndroidNativePopups.ToastDuration.Short);
        }
    }

    public void GoToGame(int buttonid)
    {
        Debug.Log(assetBundle[buttonid].name);
        scenePath = assetBundle[buttonid].GetAllScenePaths();
        Debug.Log("line 1");
        SceneManager.LoadScene(Path.GetFileNameWithoutExtension(scenePath[0]));
        Debug.Log("line 2");
        MainMenuManager.MainMenuLoaded = false;
        Debug.Log("line 3");
        Loaded = true;
    }
    IEnumerator Download(string url, int buttonid)
    {
        PlayButtonSound();
        // if (fileSize[buttonid] < freeSize)
        {
            float startTime = Time.realtimeSinceStartup;
            while (!Caching.ready)
                yield return null;
            www.Add(buttonid, WWW.LoadFromCacheOrDownload(url, version));
            LoadingImage[buttonid].SetActive(true);
            while (!www[buttonid].isDone)
            {
                float m_CurrentValue = www[buttonid].progress;
                // if (CurruntLoadingBar >= 0 && CurruntLoadingBar <= loadingBar.Count)
                //{
                loadingBar[buttonid].fillAmount = m_CurrentValue;
                if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    AndroidNativePopups.OpenToast("تأكد من الاتصال بالانترنت", AndroidNativePopups.ToastDuration.Short);
                    break;
                }
                //}
                yield return null;
            }
            if (www[buttonid].isDone)
            {
                assetBundle.Add(buttonid, www[buttonid].assetBundle);
                PlayFinishDownloadSound();
                for (int i = 0; i < AssetBundle.Count; i++)
                {
                    if (AssetBundle[i] == url)
                    {
                        if (Caching.IsVersionCached(AssetBundle[i], version))
                        {
                            DownloadButton[i].SetActive(false);
                            LoadingImage[i].SetActive(false);
                            ExitDownload[i].SetActive(false);
                            GameButton[i].GetComponent<Selectable>().interactable = true;
                            Debug.Log(i);
                        }
                        else
                        {
                            DownloadButton[i].SetActive(true);
                            GameButton[i].GetComponent<Selectable>().interactable = false;
                            loadingBar[i].fillAmount = 0;
                        }
                    }
                }
            }
            yield return www[buttonid];
            {
                if (www[buttonid].error != null)
                    throw new Exception("There is an error: " + www[buttonid].error);
            }
            Loaded = true;
        }
        // else
        {
            //   Debug.Log("Free Some Space");
        }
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
}