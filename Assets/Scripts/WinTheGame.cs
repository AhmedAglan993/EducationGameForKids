using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class WinTheGame : MonoBehaviour
{
    public GameObject scor;
    public Image BackGroundImage;
    private bool isShown = false;
    private float transition = 0.0f;
    public Text scorText;
    // Use this for initialization
    void Start()
    {
        try
        {
            gameObject.SetActive(false);
        }
        catch (System.Exception)
        {

            throw;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!isShown)
            return;
        transition += Time.deltaTime;


    }
    public void ShowEndScreen()
    {

        {
            gameObject.SetActive(true);
            scor.SetActive(false);
            isShown = true;
            scorText.text = AgentWalking.score.ToString();
        }
    }

}
