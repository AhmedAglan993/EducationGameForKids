using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//using ArabicSupport;
using TheNextFlow.UnityPlugins;
using UnityEngine.Video;

public class Post : MonoBehaviour
{
    public WWW a;
    int timeStamp;
    public static float startTime;
    float endTime;
    Dictionary<string, int> myContacts;
    Dictionary<string, string> DeviceType;
    public GameObject PopUp;
    private string betaString;
    public Text beta;

    public void OpenDialog()
    {
        AndroidJavaClass unity = new AndroidJavaClass("com.approcks.androiddialogsforunity.AndroidNativePopups");
        //  AndroidJavaObject currentActivity = unity.GetStatic<AndroidJavaObject>("currentActivity");
        // a = POST("http://game.approcks.com/stori", myContacts);
        //unity.CallStatic("OpenAlertDialog", "خطأ فى الاتصال بالشبكة", "رجاء الاتصال بالانترنت واعادة المحاولة لتحميل الالعاب والقصص الجديدة", "اعادة ", () => { POST("https://temoland.com/stori", myContacts); });
    }
    void log()
    {
        Debug.Log("Called");
    }
    public static int GetVersionCode()
    {
        AndroidJavaClass contextCls = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject context = contextCls.GetStatic<AndroidJavaObject>("currentActivity");
        AndroidJavaObject packageMngr = context.Call<AndroidJavaObject>("getPackageManager");
        string packageName = context.Call<string>("getPackageName");
        AndroidJavaObject packageInfo = packageMngr.Call<AndroidJavaObject>("getPackageInfo", packageName, 0);
        return packageInfo.Get<int>("versionCode");
    }
    IEnumerator Popup()
    {
        yield return new WaitForSeconds(3);
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
    public VideoPlayer Video;
    void Start()
    {
        Handheld.PlayFullScreenMovie("gameintro.mp4");
        // AndroidNativePopups.OpenAlertDialog("خطأ فى الاتصال بالشبكة", "رجاء الاتصال بالانترنت واعادة المحاولة لتحميل الالعاب والقصص الجديدة", "اعادة المحاولة", () => POST("https://temoland.com/stori", myContacts));
        // PlayerPrefs.DeleteAll();
        // betaString = "نسخة تجريبية";
        // beta.text = ArabicFixer.Fix(betaString);
        myContacts = new Dictionary<string, int>();
        DeviceType = new Dictionary<string, string>();
        DeviceType.Add("type", "android");
        if (!PlayerPrefs.HasKey("s"))
        {
            myContacts.Add("timestamp", 0);
        }
        else
        {
            myContacts.Add("timestamp", PlayerPrefs.GetInt("timestamp"));
        }
        if (!PlayerPrefs.HasKey("Version code"))
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                //  OpenDialog();
                AndroidNativePopups.OpenAlertDialog("خطأ فى الاتصال بالشبكة", "رجاء الاتصال بالانترنت واعادة المحاولة لتحميل الالعاب والقصص الجديدة", "اعادة المحاولة", () => POST("https://temoland.com/stori", myContacts, DeviceType));
            }
            else
            {
                Debug.Log(startTime);
                foreach (var item in myContacts.Values)
                {
                    Debug.Log(item);
                }
                Debug.Log("SSSSSSSSSSSS");
                //  GET("https://www.somesite.com/someAPI.php?someaction=AWESOME");
                a = POST("https://temoland.com/stori", myContacts, DeviceType);
                //  string json = JsonUtility.ToJson(a);
                if (Application.platform == RuntimePlatform.Android)
                {
                    PlayerPrefs.SetInt("Version code", GetVersionCode());
                }
                Debug.Log(startTime);
                startTime = Time.timeSinceLevelLoad;
                Debug.Log(startTime);
                endTime = Time.timeSinceLevelLoad;
                Debug.Log(endTime - startTime);
            }
        }
        else
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                if (Application.platform == RuntimePlatform.Android)
                {
                    if (GetVersionCode() > PlayerPrefs.GetInt("Version code"))
                    {
                        PlayerPrefs.SetInt("Version code", GetVersionCode());
                        AndroidNativePopups.OpenAlertDialog("خطأ فى الاتصال بالشبكة", "برجاء الاتصال بالانترنت واعادة المحاولة لتحميل الالعاب والقصص الجديدة", "اعادة المحاولة", () => POST("https://temoland.com/stori", myContacts, DeviceType));
                        //OpenDialog();
                        Debug.Log("Version Code: " + PlayerPrefs.GetInt("Version code"));
                    }
                    else
                    {
                        Video.loopPointReached += EndReached;
                    }
                }

            }
            else
            {
                Debug.Log(startTime);
                foreach (var item in myContacts.Values)
                {
                    Debug.Log(item);
                }
                //  GET("http://www.somesite.com/someAPI.php?someaction=AWESOME");
                a = POST("https://temoland.com/stori", myContacts, DeviceType);
                //  string json = JsonUtility.ToJson(a);
                Debug.Log(startTime);
                startTime = Time.timeSinceLevelLoad;
                Debug.Log(startTime);
                endTime = Time.timeSinceLevelLoad;
                Debug.Log(endTime - startTime);
            }
        }
        // PopUp.SetActive(false);
    }
    void EndReached(VideoPlayer vp)
    {
        SceneManager.LoadScene("MainMenu");
        // vp.playbackSpeed = vp.playbackSpeed / 10.0F;
    }
    public WWW GET(string url)
    {
        WWW www = new WWW(url);
        StartCoroutine(WaitForRequest(www));
        return www;
    }

    public WWW POST(string url, Dictionary<string, int> post, Dictionary<string, string> deviceType)
    {
        WWWForm form = new WWWForm();
        foreach (KeyValuePair<string, int> post_arg in post)
        {
            form.AddField(post_arg.Key, post_arg.Value);
        }
        foreach (KeyValuePair<string, string> post_arg in deviceType)
        {
            form.AddField(post_arg.Key, post_arg.Value);
        }
        WWW www = new WWW(url, form);
        StartCoroutine(WaitForRequest(www));
        return www;
    }
    private IEnumerator WaitForRequest(WWW www)
    {
        yield return www;
        // check for errors
        List<string> OldVideosUrl = new List<string>();
        List<string> NewVideosUrl = new List<string>();
        if (www.error == null)
        {
            Stories myObject = new Stories();
            myObject = JsonUtility.FromJson<Stories>(www.text);
            Debug.Log("WWW Ok!: " + www.text);
            if (www.text != PlayerPrefs.GetString("s") && myObject.stories.Count != 0)
            {
                //PlayerPrefs.DeleteAll();
                //  PlayerPrefs.SetString("s", PlayerPrefs.GetString("s") + "+" + www.text);
            }
            JsonObject json = new JsonObject();
            json.description = "";
            json.file_filesize = 0;
            json.file_url = "";
            json.image_url = "";
            json.scenes_count = 0;
            json.title = "";
            json.videos_count = 0;
            json.videos_filesize = 0;
            json.videos_url = "";
            json.songs = "";
            json.songsImages = "";
            json.songTitle = "";
            Stories CashedObject = new Stories();
            CashedObject.stories = new List<JsonObject>();
            // CashedObject.stories.Add(json);
            if (PlayerPrefs.HasKey("s") && PlayerPrefs.GetString("s") != "")
            {
                Debug.Log(PlayerPrefs.GetString("s"));
                char[] delimiterChars = { '+' };
                string[] responses = PlayerPrefs.GetString("s").Split(delimiterChars, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < responses.Length; i++)
                {
                    CashedObject = new Stories();
                    CashedObject = JsonUtility.FromJson<Stories>(responses[i]);
                }
            }
            List<int> itemsToRemove = new List<int>();
            List<JsonObject> itemsToAdd = new List<JsonObject>();
            for (int i = 0; i < myObject.stories.Count; i++)
            {
                for (int j = 0; j < CashedObject.stories.Count; j++)
                {
                    Debug.Log(i + " , " + j);
                    if ((CashedObject.stories[j].id == myObject.stories[i].id))
                    {
                        //   OldVideosUrl[j] = CashedObject.stories[j].videos_url;
                        //  NewVideosUrl[i] = myObject.stories[i].videos_url;
                        // OldVideosUrl[j] = NewVideosUrl[i];
                        CashedObject.stories[j] = myObject.stories[i];
                        // NewVideosUrl.RemoveAt(i);
                        Debug.Log(myObject.stories[i].title);
                        //           myObject.stories.RemoveAt(i);
                        itemsToRemove.Add(i);
                        Debug.Log(myObject);
                    }
                }
            }
            for (int i = 0; i < CashedObject.stories.Count; i++)
            {
                Debug.Log("I'm mr messekes look at mee");

                for (int j = 0; j < myObject.deletedStories.Count; j++)
                {
                    Debug.Log("I'm mr messekes look at mee");

                    Debug.Log(i + " , " + j);
                    if ((CashedObject.stories[i].id == myObject.deletedStories[j].id))
                    {
                        Debug.Log("I'm mr messekes look at mee");
                        //   OldVideosUrl[j] = CashedObject.stories[j].videos_url;
                        //  NewVideosUrl[i] = myObject.stories[i].videos_url;
                        // OldVideosUrl[j] = NewVideosUrl[i];
                        CashedObject.stories.RemoveAt(i);
                        // NewVideosUrl.RemoveAt(i);
                        // Debug.Log(myObject.stories[i].title);
                        //           myObject.stories.RemoveAt(i);
                        //  itemsToRemove.Add(i);
                        Debug.Log(myObject);
                    }
                }
            }

            for (int i = 0; i < myObject.stories.Count; i++)
            {
                if (!itemsToRemove.Contains(i))
                {
                    CashedObject.stories.Add(myObject.stories[i]);
                }
            }
            // myObject.stories = itemsToAdd;
            string NewCashed = JsonUtility.ToJson(CashedObject);

            PlayerPrefs.SetString("s", NewCashed);
            Debug.Log("CashedObject: " + PlayerPrefs.GetString("s"));
            timeStamp = myObject.timestamp;
            PlayerPrefs.SetInt("timestamp", timeStamp);
            Debug.Log(PlayerPrefs.GetInt("timestamp"));
            // Debug.Log(myObject.image_url.ToString());
            StartCoroutine(Popup());

        }
        else
        {
            Debug.Log("WWW Error: " + www.error);
            // OpenDialog();
            AndroidNativePopups.OpenAlertDialog("خطأ فى الاتصال بالشبكة", "رجاء الاتصال بالانترنت واعادة المحاولة لتحميل الالعاب والقصص الجديدة", "اعادة المحاولة", () => POST("https://temoland.com/stori", myContacts, DeviceType));
        }
    }
}