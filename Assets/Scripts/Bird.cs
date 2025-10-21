using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
public class Bird : MonoBehaviour
{
    public Text ScoreText;
    public Rigidbody2D rb2d;
    float Speed;
    public float force = 50;
    public static int ScoreCount;
    public GameObject CoinExplosion;
    private int difficultyLevel = 1;
    private double maxDifficultyLevel = 10000000000000;
    private int scoreToNextLevel = 10;
    // Use this for initialization
    AudioClip microphoneInput;
    bool microphoneInitialized;
    public float sensitivity;
    public bool flapped;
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
        ScoreCount = 0;
        Speed = 12;
        rb2d = GetComponent<Rigidbody2D>();
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        rb2d.linearVelocity = Vector2.right * Speed;


    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
    // Update is called once per frame
    void LateUpdate()
    {

        if (Input.GetMouseButtonDown(0))
        {
            GetComponent<Rigidbody2D>().AddForce(Vector2.up * force);

        }
        if (ScoreCount >= scoreToNextLevel)
        {
            LevelUp();
        }

        ScoreText.text = ScoreCount.ToString();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Obstacles" || other.gameObject.tag == "Land")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        if (other.gameObject.tag == "BigCoins")
        {
            Score(true);
        }
        else if (other.gameObject.tag == "SmallCoins")
        {
            Score(false);
        }
    }
    private void Score(bool BigCoinDetected)
    {
        if (BigCoinDetected)
        {
            ScoreCount += 5;
        }
        else
        {
            ScoreCount += 1;
        }
    }
    private void LevelUp()
    {

        if (difficultyLevel == maxDifficultyLevel)
        {
            return;
        }
        scoreToNextLevel *= 2;
        difficultyLevel += 2;
        Speed += 5;
        rb2d.linearVelocity = Vector2.right * Speed;
        Debug.Log(difficultyLevel);
    }
}