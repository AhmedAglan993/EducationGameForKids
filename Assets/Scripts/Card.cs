using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class Card : MonoBehaviour
{
    public static bool DO_NOT = false;
    [SerializeField]
    private int _state;
    [SerializeField]
    private int _cardValue;
    [SerializeField]
    private bool _intialized = false;
    private Sprite _cardBack;
    private Sprite _cardFace;
    private GameObject manager;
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
    void Start()
    {
        _state = 1;
        manager = GameObject.FindGameObjectWithTag("Manager");
    }
    public void SetUpGarphics()
    {
        _cardBack = manager.GetComponent<GameManagerr>().GetCardBack();
        _cardFace = manager.GetComponent<GameManagerr>().GetCardFace(cardValue);
        FlipCard();
    }
    public void FlipCard()
    {

        if (_state == 0)
        {
            _state = 1;
        }
        else if (_state == 1)
        {
            _state = 0;
        }
        if (_state == 0 && !DO_NOT)
        {
            GetComponent<Image>().sprite = _cardBack;
        }
        else if (_state == 1 && !DO_NOT)
        {
            GetComponent<Image>().sprite = _cardFace;
        }
    }
    public int cardValue
    {
        get { return _cardValue; }
        set { _cardValue = value; }
    }
    public int state
    {
        get { return _state; }
        set { _state = value; }
    }
    public bool intialized
    {
        get { return _intialized; }
        set { _intialized = value; }
    }
    public void FalseCheck(List<int> c)
    {
        StartCoroutine(Pause(c));
    }
    IEnumerator Pause(List<int> c)
    {
        yield return new WaitForSeconds(.5f);
        if (state == 0)
        {
            GetComponent<Image>().sprite = _cardBack;
            // c.Clear();
            Debug.Log("failed");
        }
        else if (state == 1)
            GetComponent<Image>().sprite = _cardFace;
        DO_NOT = false;
    }
}