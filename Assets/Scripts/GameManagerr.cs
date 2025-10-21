using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
public class GameManagerr : MonoBehaviour
{
    public Sprite[] cardFaces;
    public Sprite cardBack;
    public List<GameObject> cards;
    private bool init = false;
    private int matches = 10;
    bool Clicked;
    private void Awake()
    {
        Application.logMessageReceived += HandleException;

    }
    private void Start()
    {
        Clicked = false;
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
    // Update is called once per frame
    void Update()
    {
        if (!init)
            IntializeCards();
        if (Input.GetMouseButtonUp(0))
        {
            if (!Clicked)
            {
                CheckCards();
            }

        }
        if (Input.GetMouseButtonDown(0))
        {
            Clicked = false;
        }
    }
    void IntializeCards()
    {
        for (int id = 0; id < 2; id++)
        {
            for (int i = 1; i < 11; i++)
            {
                bool test = false;
                int choice = 0;
                while (!test)
                {
                    choice = Random.Range(0, cards.Count);
                    test = !(cards[choice].GetComponent<Card>().intialized);
                }
                cards[choice].GetComponent<Card>().cardValue = i;
                cards[choice].GetComponent<Card>().intialized = true;
            }
        }
        foreach (GameObject c in cards)
            c.GetComponent<Card>().SetUpGarphics();
        if (!init)
            init = true;
    }
    public Sprite GetCardBack()
    {
        return cardBack;
    }
    public Sprite GetCardFace(int i)
    {
        return cardFaces[i - 1];
    }
    void CheckCards()
    {
        List<int> c = new List<int>();
        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i].GetComponent<Card>().state == 1)
            {
                c.Add(i);
                Debug.Log(i);
            }
            if (c.Count == 2)
            {
                CardComparison(c);
            }
        }
    }
    void CardComparison(List<int> c)
    {
        Card.DO_NOT = true;
        int x = 0;
        if (cards[c[0]].GetComponent<Card>().cardValue == cards[c[1]].GetComponent<Card>().cardValue)
        {
            Debug.Log(cards[c[0]].GetComponent<Card>().cardValue + " equals " + cards[c[1]].GetComponent<Card>().cardValue);
            x = 2;
            Debug.Log(c.Count);
            // StartCoroutine(HideCards(c));
            matches--;


        }
        for (int i = 0; i < c.Count; i++)
        {
            cards[c[i]].GetComponent<Card>().state = x;
            cards[c[i]].GetComponent<Card>().FalseCheck(c);
        }
    }
    IEnumerator HideCards(List<int> c)
    {
        yield return new WaitForSeconds(.5f);
        Destroy(cards[c[0]].gameObject);
        cards.RemoveAt(c[0]);
        Destroy(cards[c[1]].gameObject);
        cards.RemoveAt(c[1]);
    }
}