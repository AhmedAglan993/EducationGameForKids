using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
public class SplashScreen : MonoBehaviour
{
    private void Awake()
    {
        Application.logMessageReceived += HandleException;
    }
    IEnumerator Start()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene("MainMenu");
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
}
