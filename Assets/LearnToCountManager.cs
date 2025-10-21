using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LearnToCountManager : MonoBehaviour
{
    public int counter;
    int TheAskedNumber;
    List<int> TheAskedNumerPops;
    public int ModeNumber;
    public static LearnToCountManager THIS;
    public List<GameObject> Easters;
    public List<Vector2> StartPos;
    public bool NextQuistion;
    public Text NumberText;
    public Image WrongAnswer;
    public Image RightAnswer;
    // Use this for initialization
    private void Awake()
    {
        THIS = this;
    }
    // Use this for initialization
    void Start()
    {
        ModeNumber = PlayerPrefs.GetInt("ModeNumber");
        TheAskedNumerPops = new List<int>();
        StartPos = new List<Vector2>();
        for (int i = 0; i < ModeNumber; i++)
        {
            TheAskedNumerPops.Add(i + 1);
        }
        for (int i = 0; i < Easters.Count; i++)
        {
            StartPos.Add(Easters[i].transform.position);
        }
        NextQuistion = true;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            SceneManager.LoadScene("1LearnToCountMain");
        }
        if (NextQuistion)
        {
            counter = 0;
            for (int i = 0; i < Easters.Count; i++)
            {
                Easters[i].transform.position = StartPos[i];
                Debug.Log("Position of easter number " + i + ": " + Easters[i].transform.position);
            }
            TheAskedNumber = Random.Range(1, TheAskedNumerPops.Count);
            NumberText.text = TheAskedNumber.ToString();
            Debug.Log("The Asked Number: " + TheAskedNumber);
            NextQuistion = false;
        }
    }
    public void Check()
    {
        if (TheAskedNumber == counter)
        {
            Debug.Log("You are right");
            RightAnswer.gameObject.SetActive(true);
            PlayePositiveSound();
            // Answer.text = "Right Answer";
            Color myColor = new Color();
            ColorUtility.TryParseHtmlString("#14B073FF", out myColor);
            // Answer.color = myColor;
            StartCoroutine(WaitForNextStep());
        }
        else
        {
            WrongAnswer.gameObject.SetActive(true);
            PlayeNegativeSound();
            //Answer.text = "X";
            Color myColor = new Color();
            ColorUtility.TryParseHtmlString("#BB110CFF", out myColor);
            // Answer.color = myColor;
            StartCoroutine(WaitForNextRightStep());
            Debug.Log("Try Again");
        }
    }
    IEnumerator WaitForNextStep()
    {
        yield return new WaitForSeconds(3);
        RightAnswer.gameObject.SetActive(false);
        //Answer.gameObject.SetActive(false);
        //Answer.text = "";
        NextQuistion = true;
    }
    IEnumerator WaitForNextRightStep()
    {
        yield return new WaitForSeconds(3);
        WrongAnswer.gameObject.SetActive(false);
        //Answer.gameObject.SetActive(false);
        //Answer.text = "";
    }
    public void Exit()
    {
        SceneManager.LoadScene("1LearnToCountMain");
    }
    public AudioClip RightAnswerSound, WrongAnswerSound;
    void PlayePositiveSound()
    {
        AudioSource.PlayClipAtPoint(RightAnswerSound, Vector3.zero, 4f);//play the cheering sound effect
    }
    void PlayeNegativeSound()
    {
        AudioSource.PlayClipAtPoint(WrongAnswerSound, Vector3.zero, 4f);//play the cheering sound effect
    }
}
