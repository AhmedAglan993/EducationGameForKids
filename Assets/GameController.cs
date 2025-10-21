using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;



public class GameController : MonoBehaviour
{
    public List<Button> FiveNumbersButtons, TenNumbersButtons;
    public List<int> ButtonId, ListOfRandomNumbers;
    int NumberOfElemntsOnScreen, numberOfQuestions, score;
    public bool five, ten;
    bool NextQuestion;
    public GameObject TenButtons, FiveButtons;
    public GameObject FiveButton, TenButton;
    // Use this for initialization
    public bool gameStarted = false;
    public Image BackGround;
    public Text scoreText, tryAgainText, CorrectAnswer;
    public Sprite MainBackGround, FiveBackGround, TenBackGround;
    public GameObject WellDoneAgainDialogue, correctAnswerDialogue;
    public Image TheAskedForImage, ScoreImage;
    public AudioClip RightAnswer, WrongAnswer;
    public void FromOneToFive()
    {
        PlayButtonSound();
        gameStarted = true;
        five = true;
        BackGround.sprite = FiveBackGround;
        BackGround.gameObject.transform.GetChild(0).gameObject.SetActive(false);
        TheAskedForImage.gameObject.SetActive(true);
        ScoreImage.gameObject.SetActive(true);
        Start();
    }
    private void PlayButtonSound()
    {
        if (buttonSound != null)
            AudioSource.PlayClipAtPoint(buttonSound, Vector3.zero, 4f);//play the cheering sound effect
    }
    public void FromOneToTen()
    {
        PlayButtonSound();
        gameStarted = true;
        ten = true;
        BackGround.sprite = TenBackGround;
        ScoreImage.gameObject.SetActive(true);
        TheAskedForImage.gameObject.SetActive(true);
        BackGround.gameObject.transform.GetChild(0).gameObject.SetActive(false);
        Start();
    }

    public void BackToMain()
    {
        PlayButtonSound();
        if (FiveButton.activeSelf)
        {
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            gameStarted = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            FiveButton.SetActive(true);
            TenButton.SetActive(true);
            FiveButtons.SetActive(false);
            TenButtons.SetActive(false);
            ScoreImage.gameObject.SetActive(false);
            TheAskedForImage.gameObject.SetActive(false);
            BackGround.sprite = MainBackGround;
            BackGround.gameObject.transform.GetChild(0).gameObject.SetActive(true);
        }

    }
    void Start()
    {
        if (gameStarted)
        {
            FiveButton.SetActive(false);
            TenButton.SetActive(false);
            NextQuestion = true;
            Debug.Log(FiveNumbersButtons.Count);
            ButtonId = new List<int>();
            gos = new List<GameObject>();
            score = 0;
            numberOfQuestions = 0;
            if (five)
            {
                FiveButtons.SetActive(true);
                TenButtons.SetActive(false);
                for (int i = 0; i < FiveNumbersButtons.Count; i++)
                {
                    Button b = FiveNumbersButtons[i].GetComponent<Button>();
                    ButtonId.Add(i + 1);
                    ListOfRandomNumbers.Add(i + 1);
                    AddFiveMatchListener(b, ButtonId[i]);
                }
            }
            else if (ten)
            {
                TenButtons.SetActive(true);
                FiveButtons.SetActive(false);
                for (int i = 0; i < TenNumbersButtons.Count; i++)
                {
                    Button b = TenNumbersButtons[i].GetComponent<Button>();
                    ButtonId.Add(i + 1);
                    ListOfRandomNumbers.Add(i + 1);
                    AddTenMatchListener(b, ButtonId[i]);
                }
            }
        }
    }
    void AddFiveMatchListener(Button b, int id)
    {
        b.onClick.AddListener(() => CheckMatch(id, b));
    }
    void AddTenMatchListener(Button b, int id)
    {
        b.onClick.AddListener(() => CheckMatch(id, b));
    }
    // Update is called once per frame
    List<GameObject> gos;
    public List<GameObject> itemsPrefab;
    GameObject itemPrefab;
    public List<GameObject> positions;
    int index;
    public List<int> lastPos;
    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            BackToMain();
        }
        if ((five || ten) && NextQuestion)
        {
            NumberOfElemntsOnScreen = Random.Range(1, ListOfRandomNumbers.Count);
            index = Random.Range(0, itemsPrefab.Count);
            itemPrefab = itemsPrefab[index];
            lastPos = new List<int>();
            for (int i = 0; i < NumberOfElemntsOnScreen; i++)
            {
                int pos = Random.Range(0, positions.Count);
                while (lastPos.Contains(pos))
                {
                    pos = Random.Range(0, positions.Count);
                }
                Debug.Log("Postion index: " + pos);
                gos.Add(Instantiate(itemPrefab, positions[pos].transform.position, Quaternion.identity));
                lastPos.Add(pos);
            }
            TheAskedForImage.sprite = gos[0].GetComponent<SpriteRenderer>().sprite;
            Debug.Log("Number Of Elemnts On Screen: " + NumberOfElemntsOnScreen);
            if (correctAnswerDialogue.activeSelf)
            {
                foreach (var item in gos)
                {
                    item.SetActive(false);
                }
            }
            counter = 2;
            NextQuestion = false;
        }
    }
    public GameObject TryAgainPopUp;
    int counter = 2;
    public AudioClip buttonSound;

    void CheckMatch(int buttonid, Button fiveButton)
    {
        PlayButtonSound();

        if (buttonid == NumberOfElemntsOnScreen)
        {
            Debug.Log("That's alright");
            PlayePositiveSound();
            WellDoneAgainDialogue.SetActive(true);
            score += 1;
            numberOfQuestions += 1;
            for (int i = 0; i < gos.Count; i++)
            {
                Destroy(gos[i]);
            }
            gos.Clear();
            StartCoroutine(WellDone());
        }
        else
        {
            TryAgainPopUp.SetActive(true);
            PlayeNegativeSound();
            foreach (var item in gos)
            {
                item.SetActive(false);
            }
            if (counter == 1)
            {
                // tryAgainDialogue.SetActive(true);
                numberOfQuestions += 1;
            }
            if (counter == 0)
            {
                correctAnswerDialogue.SetActive(true);

                CorrectAnswer.text = "The correct answer was: " + NumberOfElemntsOnScreen;
                // correctAnswerDialogue.SetActive(true);
                NextQuestion = true;
                foreach (var item in gos)
                {
                    item.SetActive(false);
                }
                for (int i = 0; i < gos.Count; i++)
                {
                    Destroy(gos[i]);
                }
                gos.Clear();
            }
            Debug.Log("try Again");
        }
        Debug.Log(score + "/" + numberOfQuestions);
        scoreText.text = score + "/" + numberOfQuestions;

    }
    public IEnumerator WellDone()
    {
        yield return new WaitForSeconds(1.5f);
        NextQuestion = true;
        foreach (var item in gos)
        {
            item.SetActive(true);
        }
        WellDoneAgainDialogue.SetActive(false);
    }
    public void TryAgain()
    {
        PlayButtonSound();
        counter -= 1;
        foreach (var item in gos)
        {
            item.SetActive(true);
        }
        TryAgainPopUp.SetActive(false);
        Debug.Log("sssssss");
    }
    public void CorrectAnswerButton()
    {
        PlayButtonSound();
        correctAnswerDialogue.SetActive(false);
        TryAgainPopUp.SetActive(false);
        foreach (var item in gos)
        {
            item.SetActive(true);
        }
    }
    void PlayePositiveSound()
    {
        AudioSource.PlayClipAtPoint(RightAnswer, Vector3.zero, 4f);//play the cheering sound effect
    }
    void PlayeNegativeSound()
    {
        AudioSource.PlayClipAtPoint(WrongAnswer, Vector3.zero, 4f);//play the cheering sound effect
    }
}
