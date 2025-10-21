using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TheNextFlow.UnityPlugins;

public class SplashPopUp : MonoBehaviour
{
    public InputField PlayerName;
    string playername = "";
    public string Placeholder;
    public Text Loading;
    string LoadingString;

    IEnumerator Start()
    {
        LoadingString = "جارى التحميل...";
        PlayerName.onEndEdit.AddListener(delegate { WritArabic(PlayerName); });
        Debug.Log(PlayerName.placeholder.name);
        //PlayerName.placeholder.GetComponent<Text>().text = ArabicFixer.Fix(Placeholder);
        yield return new WaitForSeconds(5);
        gameObject.SetActive(true);
    }
    public void WritArabic(InputField PlayerName)
    {
        playername = PlayerName.text;
        PlayerPrefs.SetString("Name", playername);
        // TextMesh textMesh = test.GetComponent<TextMesh>();
      //  playername = ArabicFixer.Fix(PlayerPrefs.GetString("Name"), true);
        // test.GetComponent<TextMesh>().text = playername;
        PlayerName.text = playername;
    }
    public void Play()
    {
        if (playername.Length <= 15)
        {
            PlayerPrefs.SetString("ChildName", playername);
            //  SceneManager.LoadScene("MainMenu");
        }
        else
        {
            AndroidNativePopups.OpenToast("الاسم طويل جدا اكتب اسمك الاول فقط", AndroidNativePopups.ToastDuration.Short);
            return;
        }
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            AndroidNativePopups.OpenToast("تأكد من الاتصال بالانترنت", AndroidNativePopups.ToastDuration.Short);
        }
        else
        {
         //   Loading.text = ArabicFixer.Fix(LoadingString);

            gameObject.SetActive(false);
            SceneManager.LoadScene("MainMenu");
        }
        if (playername.Length == 0)
        {
          //  playername = ArabicFixer.Fix("صديقى", true);
            PlayerPrefs.SetString("ChildName", playername);
        }
    }
    public void Skip()
    {
       // playername = ArabicFixer.Fix("صديقى", true);
        PlayerPrefs.SetString("ChildName", playername);
        gameObject.SetActive(false);
        SceneManager.LoadScene("MainMenu");
    }
}