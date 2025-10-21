using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class AgentWalking : MonoBehaviour
{
    public static bool TemoMazeLoaded = false;
    public AudioClip LosingSound;
    public List<Animator> CoinAnimator;
    public Animator anim;
    public AudioClip Eating;
    public AudioClip Winning;
    public AudioClip StartSound;
    public AudioClip CollectingCoin;
    public Text scoreText;
    public GameObject player;
    public GameObject scoreImage;
    private UnityEngine.AI.NavMeshAgent agent;
    private float distance;
    private float Nodedistance;
    public GameObject node;
    private Vector3 lastMousPosition = Vector3.zero;
    public static List<GameObject> drawnNodes;
    public static int drawnNode;
    public static bool Win = false;
    private Rigidbody rb;
    public GameOver gameOver;
    public WinTheGame winthegame;
    public static float score = 0.0f;
    public static bool moving;
    public static bool isDead;
    bool TheScoreOpenTheDoor;
    public AudioClip OpenTheDoorMusic;
    public static AgentWalking THIS;
    public string SceneName;
    int scoreToNextLevel;
    // Use this for initialization

    private void Awake()
    {
        TemoMazeLoaded = true;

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
    public GameObject Tutorial;
    IEnumerator Start()
    {
        THIS = this;
        SceneName = "TemoMaze";
        if (SceneManager.GetActiveScene().name == "TemoMazeLevelTwo")
        {
            scoreToNextLevel = 5;
        }
        else if (SceneManager.GetActiveScene().name == "TemoMaze")
        {
            scoreToNextLevel = 3;
        }
        else if (SceneManager.GetActiveScene().name == "TemoMazeLevelThree")
        {
            scoreToNextLevel = 7;
        }
        PlayerPrefs.SetString("LastActiveScene", "TemoMaze");
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        drawnNodes = new List<GameObject>();
        isDead = false;
        Node.isHitted = false;
        Win = false;
        moving = false;
        distance = 2 * node.GetComponent<MeshRenderer>().bounds.size.x;
        drawnNode = 0;
        TheScoreOpenTheDoor = false;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        PlayStartSound();
        yield return new WaitForSeconds(3);
        Tutorial.SetActive(false);
    }
    public GameObject DoorOpenParticle;
    // Update is called once per frame
    void Update()
    {
        StartCoroutine("SetTheAgentDestination");
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("MainMenu");
            TemoMazeLoaded = false;
        }
        if (score == 3)
        {
            if (!TheScoreOpenTheDoor)
            {
                AudioSource.PlayClipAtPoint(OpenTheDoorMusic, Vector3.zero, 4f);
                TheScoreOpenTheDoor = true;
                // Instantiate(DoorOpenParticle);
            }
        }
    }
    // Set the game again on mouse button down
    void OnMouseDown()
    {
        Node.isHitted = false;
        if (Timer.timerOn)
        {
            foreach (GameObject g in drawnNodes)
            {
                Destroy(g);
            }
            drawnNodes.Clear();
            drawnNode = 0;
            StartCoroutine("DrawPoints");
        }
    }
    // draw the path on mouse drag
    void OnMouseDrag()
    {
        if (!Node.isHitted)
        {
            StartCoroutine("DrawPoints");
        }
    }
    // draw the nodes of the path
    private IEnumerator DrawPoints()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.tag == "Obstacles" || hit.collider.tag == "Finish")
            {
                Node.isHitted = true;
            }
            if (hit.collider.tag == "Ground")
            {
                if (Vector3.Distance(lastMousPosition, hit.point) > distance)
                {
                    if (Timer.timerOn)
                    {
                        {
                            drawnNodes.Add(Instantiate(node, new Vector3(hit.point.x, .05f, hit.point.z), Quaternion.identity) as GameObject);
                            lastMousPosition = hit.point;
                        }
                    }
                }

                yield return new WaitForSeconds(0.2f);
            }
        }
    }
    // move the player to every node
    private void SetTheAgentDestination()
    {
        if (drawnNodes.Count == 0)
        {
            return;
        }
        if (drawnNode < drawnNodes.Count)
        {
            if (agent.remainingDistance < 0.4)
            {
                if (Timer.timerOn)
                {
                    agent.destination = drawnNodes[drawnNode].transform.position;
                    moving = true;
                }
                DeleteTheDrawnNodes();
            }
        }
    }
    // delete the nodes when the player start to move
    private void DeleteTheDrawnNodes()
    {
        if (drawnNodes.Count == 0)
        {
            return;
        }
        if (moving)
        {
            if (drawnNode >= 0 && drawnNode < drawnNodes.Count)
            {
                {
                    Destroy(drawnNodes[drawnNode]);
                    drawnNode++;
                }
            }
        }
    }
    // handle the collisions of the player 
    void OnTriggerEnter(Collider hit)
    {
        if (hit.gameObject.tag == "Coins") // if the player collect some goat
        {
            if (CollectingCoin != null)
                AudioSource.PlayClipAtPoint(CollectingCoin, Vector3.zero, 2.8f);
            hit.gameObject.SetActive(false);
            score++;
            scoreText.text = score.ToString();
            Debug.Log(score);
        }
        else if (hit.gameObject.tag == "Enemy") // if the player bited by the wolf
        {
            isDead = true;
            Timer.timerIsZero = true;
            Timer.timerOn = false;
            if (Eating != null)
                AudioSource.PlayClipAtPoint(Eating, Vector3.zero, 2.8f);
            moving = false;
            foreach (GameObject g in drawnNodes)
            {
                Destroy(g);
            }
            drawnNodes.Clear();
            drawnNode = 0;
            foreach (Animator a in CoinAnimator)
            {
                a.speed = 0;
            }
            player.SetActive(false);
            StartCoroutine(gameOver.ShowEndScreen());
            StartCoroutine(WaitForEndScreen());
        }
        else if (hit.gameObject.tag == "Finish") // if the player reach the home
        {
            if (score >= scoreToNextLevel)
            {
                Timer.timerOn = false;
                moving = false;
                EnemyMove.Walking = false;
                player.SetActive(false);
                if (Winning != null)
                    AudioSource.PlayClipAtPoint(Winning, Vector3.zero, 2.8f);
                // winthegame.ShowEndScreen();
                NextLevel();
                Win = true;
                foreach (GameObject g in drawnNodes)
                {
                    Destroy(g);
                }
                drawnNodes.Clear();
                drawnNode = 0;
                foreach (Animator a in CoinAnimator)
                {
                    a.speed = 0;
                }
            }
        }
    }
    public void NextLevel()
    {
        if (SceneManager.GetActiveScene().name == "TemoMazeLevelTwo")
        {
            SceneManager.LoadScene("TemoMazeLevelThree");
        }
        else if (SceneManager.GetActiveScene().name == "TemoMaze")
        {
            SceneManager.LoadScene("TemoMazeLevelTwo");
        }
        else if (SceneManager.GetActiveScene().name == "TemoMazeLevelThree")
        {
            SceneManager.LoadScene("MainMenu");
        }
        AgentWalking.score = 0;
    }

    public void PlayStartSound()
    {
        if (StartSound != null)
            AudioSource.PlayClipAtPoint(StartSound, Vector3.zero, 2.5f);
    }
    IEnumerator WaitForEndScreen()
    {
        yield return new WaitForSeconds(2);
        AudioSource.PlayClipAtPoint(LosingSound, Vector3.zero, 2.5f);
    }
}