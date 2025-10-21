using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PizzaCounterManager : MonoBehaviour
{
    int FirstItemCount, SecondItemCount;
    List<int> FirstItemProps, SecondItemProps;
    public Text FirstItem, SecondItem, Sum;
    public static PizzaCounterManager THIS;
    public int firstCounter, secondCounter;
    public List<GameObject> FirstItems, SecondItems;

    public enum FirstItemTyps
    {
        first,
        second,
        third
    }
    public FirstItemTyps firstItemTyps;
    public enum SecondItemTyps
    {
        first,
        second,
        third
    }
    bool added;
    public SecondItemTyps secondItemTyps;
    public List<Sprite> FirstItemImages, SecondItemImages;
    public List<int> FirstItemImagesIndexes, SecondItemImagesIndexes;
    int FirstItemImageIndex, SecondItemImageIndex;
    public Image FirstItemImage, SecondItemImage;
    public bool Ten = false;
    public bool nextQuestion;
    // Use this for initialization
    private void Awake()
    {
        THIS = this;
        Ten = PlayerPrefs2.GetBool("Ten");
    }
    void Start()
    {
        added = false;
        FirstItemProps = new List<int>();
        SecondItemProps = new List<int>();
        FirstItemImagesIndexes = new List<int>();
        SecondItemImagesIndexes = new List<int>();
        FirstItems = new List<GameObject>();
        SecondItems = new List<GameObject>();
        nextQuestion = true;

        if (Ten)
        {
            for (int i = 0; i < 10; i++)
            {
                FirstItemProps.Add(i + 1);
                SecondItemProps.Add(i + 1);
            }
        }
        else
        {
            for (int i = 0; i < 5; i++)
            {
                FirstItemProps.Add(i + 1);
                SecondItemProps.Add(i + 1);
            }
        }
        for (int i = 0; i < 3; i++)
        {
            FirstItemImagesIndexes.Add(i);
            SecondItemImagesIndexes.Add(i);
        }
        FirstItemImageIndex = Random.Range(0, FirstItemImagesIndexes.Count);
        SecondItemImageIndex = Random.Range(0, SecondItemImagesIndexes.Count);
        FirstItemImage.sprite = FirstItemImages[FirstItemImageIndex];
        SecondItemImage.sprite = SecondItemImages[SecondItemImageIndex];
        switch (FirstItemImageIndex)
        {
            case 0:
                firstItemTyps = FirstItemTyps.first;
                break;

            case 1:
                firstItemTyps = FirstItemTyps.second;
                break;
            case 2:
                firstItemTyps = FirstItemTyps.third;
                break;
        }
        switch (SecondItemImageIndex)
        {
            case 0:
                secondItemTyps = SecondItemTyps.first;
                break;

            case 1:
                secondItemTyps = SecondItemTyps.second;
                break;
            case 2:
                secondItemTyps = SecondItemTyps.third;
                break;
        }
        FirstItemCount = Random.Range(1, FirstItemProps.Count);
        SecondItemCount = Random.Range(1, SecondItemProps.Count);
        FirstItem.text = FirstItemCount.ToString();
        SecondItem.text = SecondItemCount.ToString();
    }
    int CountOne = 0, CountTwo = 0;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            SceneManager.LoadScene("1PizzaCounterMainMenu");
        }
        if (!added)
        {
            if ((GameObject.FindGameObjectWithTag("item1") != null) && (GameObject.FindGameObjectWithTag("item2") != null))
            {
                foreach (var item in GameObject.FindGameObjectsWithTag("item2"))
                {
                    SecondItems.Add(item);
                }
                foreach (var item in GameObject.FindGameObjectsWithTag("item1"))
                {
                    FirstItems.Add(item);
                }
                added = true;
            }
        }
        if (nextQuestion)
        {
            Sum.text = "";
            FirstSum.text = "";
            pluse.text = "";
            SecondSum.text = "";
            for (int i = 0; i < FirstItems.Count; i++)
            {
                if (FirstItems[i].GetComponent<Items>().Stop)
                {
                    CountOne = i;
                }
            }
            for (int i = 0; i < SecondItems.Count; i++)
            {
                if (SecondItems[i].GetComponent<Items>().Stop)
                {
                    CountTwo = i;
                }
            }
            if (CountOne == firstCounter && CountTwo == secondCounter)
            {
                firstCounter = 0;
                secondCounter = 0;
                for (int i = 0; i < FirstItems.Count; i++)
                {
                    FirstItems[i].GetComponent<Items>().Stop = false;
                }
                for (int i = 0; i < SecondItems.Count; i++)
                {
                    SecondItems[i].GetComponent<Items>().Stop = false;

                }
                FirstItemImageIndex = Random.Range(0, FirstItemImagesIndexes.Count);
                SecondItemImageIndex = Random.Range(0, SecondItemImagesIndexes.Count);
                FirstItemImage.sprite = FirstItemImages[FirstItemImageIndex];
                SecondItemImage.sprite = SecondItemImages[SecondItemImageIndex];
                foreach (var item in FirstItems)
                {
                    item.GetComponent<SpriteRenderer>().sprite = FirstItemImages[FirstItemImageIndex];
                }
                foreach (var item in SecondItems)
                {
                    item.GetComponent<SpriteRenderer>().sprite = SecondItemImages[SecondItemImageIndex];
                }
                FirstItemCount = Random.Range(1, FirstItemProps.Count);
                SecondItemCount = Random.Range(1, SecondItemProps.Count);
                FirstItem.text = FirstItemCount.ToString();
                SecondItem.text = SecondItemCount.ToString();
                nextQuestion = false;
            }
        }
    }
    public Text FirstSum, SecondSum, pluse;
    public Image TrueOrFalse;
    public Sprite TrueImage, FalseImage;
    public void Fire()
    {
        if ((firstCounter == FirstItemCount) && (secondCounter == SecondItemCount))
        {
            PlayePositiveSound();
            Debug.Log("Right answer");
            int firstSum = FirstItemCount;
            FirstSum.text = firstSum.ToString();
            int secondSum = SecondItemCount;
            SecondSum.text = secondSum.ToString();
            int sum = FirstItemCount + SecondItemCount;
            Sum.text = " = " + sum.ToString();
            pluse.text = "+";
            TrueOrFalse.gameObject.SetActive(true);
            TrueOrFalse.sprite = TrueImage;
            StartCoroutine(WaitForNextStep());
        }
        else
        {
            PlayeNegativeSound();
            TrueOrFalse.gameObject.SetActive(true);
            /*  Debug.Log("Wrong answer");
              int firstSum = firstCounter;
              FirstSum.text = firstSum.ToString();
              int secondSum = secondCounter;
              SecondSum.text = secondSum.ToString();
              int sum = FirstItemCount + SecondItemCount;
              Sum.text = " = " + sum.ToString();
              pluse.text = "+"*/
            TrueOrFalse.sprite = FalseImage;
            StartCoroutine(WitForRightStep());

        }
    }
    IEnumerator WaitForNextStep()
    {
        yield return new WaitForSeconds(3);
        nextQuestion = true;
        TrueOrFalse.gameObject.SetActive(false);
    }
    IEnumerator WitForRightStep()
    {
        yield return new WaitForSeconds(3);
        FirstSum.text = "";
        SecondSum.text = "";
        Sum.text = "";
        pluse.text = "";
        TrueOrFalse.gameObject.SetActive(false);
    }
    public void Exit()
    {
        SceneManager.LoadScene("1PizzaCounterMainMenu");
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
