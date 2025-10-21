using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class BuildingMove : MonoBehaviour
{
    public GameObject[] Skys;
    int ScoreCount;
    int FallCounter;
    int StablizedId = 0;
    int Counter = 0;
    public GameObject Coin;
    public GameObject Building;
    public GameObject Holder;
    public Animator anim;
    public Text ScoreText;
    public GameObject MainCamera;
    public GameObject Base;
    public List<GameObject> Buildings;
    public static Dictionary<int, bool> Stabilized;
    public static bool clicked;
    public static bool Instans;
    public static int BuildingID = -1;
    public static float distance;
    private double maxDifficultyLevel = 10000000000000;
    private int scoreToNextLevel = 100;
    private int difficultyLevel = 1;
    private bool isDead = false;
    float BuiuldingHight;
    float BuildingSize;
    float speed = 0.0f;
    //  public List<Texture> BuildingTexture;
    bool Collided;
    bool falling;
    bool death;
    bool stable;
    bool headed;
    bool fall;
    public Sprite OneHeart, TwoHearts;
    public GameObject Hearts;
    public static float SkySpeed = 1f;
    public static bool Deleted;
    public GameObject BackGround;
    float BackGroundHight;
    float initialBackGroundHight;
    public GameObject BackGroundCamera;
    public List<GameObject> backGrounds;
    int numberOfSkysInArray;
    bool backGroundCreated;
    float rotationOffset;
    int backGroundId;
    float HolderSpeed;
    float gravitySpeed;
    bool isLerping;
    Rigidbody2D rb2d;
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
        distance = Building.GetComponent<MeshRenderer>().bounds.size.y;
        clicked = false;
        rb2d = MainCamera.GetComponent<Rigidbody2D>();
        Instans = false;
        falling = false;
        Deleted = false;
        death = false;
        stable = false;
        fall = false;
        backGrounds = new List<GameObject>();
        backGroundCreated = false;
        Screen.orientation = ScreenOrientation.Portrait;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        headed = false;
        isLerping = false;
        //anim.SetInteger("State", 0);
        FallCounter = 0;
        BuildingID = -1;
        StablizedId = 0;
        backGroundId = -1;
        numberOfSkysInArray = 3;
        Stabilized = new Dictionary<int, bool>();
        BuildingSize = CalculateBuildingWidth();
        BuiuldingHight = CalculateBuildingHight();
        HolderSpeed = 50f;
        gravitySpeed = 60;
        BackGroundHight = BackGround.GetComponent<Renderer>().bounds.size.y;
        initialBackGroundHight = BackGroundHight;
        rotationOffset = 180.0f;
    }
    private void FixedUpdate()
    {
        Holder.transform.position = new Vector3(Mathf.PingPong(HolderSpeed * Time.time, 80), MainCamera.transform.position.y + 56, Holder.transform.position.z);
        if (MainCamera.transform.position.y > .5f * BackGroundHight)
        {
            if (!backGroundCreated)
            {
                backGrounds.Add(Instantiate(BackGround, new Vector3(BackGround.transform.position.x, BackGround.transform.position.y + BackGroundHight, BackGround.transform.position.z), Quaternion.Euler(BackGround.transform.localRotation.x, BackGround.transform.localRotation.y, BackGround.transform.localRotation.z + rotationOffset)) as GameObject);
                backGroundId++;
                Debug.Log(backGroundId);
                Skys = GameObject.FindGameObjectsWithTag("Sky");
                for (int i = 0; i < Skys.Length; i++)
                {
                    if (i + 1 > numberOfSkysInArray)
                    {
                        Debug.Log(i);
                        if (backGrounds[backGroundId].transform.localRotation == Quaternion.Euler(Skys[i].transform.localRotation.x, Skys[i].transform.localRotation.y, 180))
                        {
                            Debug.Log("divided");
                            Skys[i].transform.localRotation = Quaternion.Euler(Skys[i].transform.localRotation.x, Skys[i].transform.localRotation.y, 180);
                        }
                        else
                        {
                            Debug.Log("not divided");
                            Skys[i].transform.localRotation = Quaternion.Euler(Skys[i].transform.localRotation.x, Skys[i].transform.localRotation.y, 0);
                        }
                    }
                }

                numberOfSkysInArray += 3;
                BackGroundHight = BackGroundHight + initialBackGroundHight;
                rotationOffset = rotationOffset + 180.0f;
                backGroundCreated = true;
            }
            StartCoroutine(WaitForRefalse());
        }
        if (backGrounds.Count > 6)
        {
            Destroy(backGrounds[0]);
            backGrounds.RemoveAt(0);
        }
    }
    IEnumerator WaitForSkyOne()
    {
        yield return new WaitForSeconds(5);
        Debug.Log("hshshshh");
        BackGroundCamera.GetComponent<Rigidbody>().AddForce(new Vector2(BackGroundCamera.transform.position.x, 80) * 30);
    }
    IEnumerator WaitForRefalse()
    {
        yield return new WaitForSeconds(1);
        backGroundCreated = false;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("MainMenu");
        }

        if (speed <= 1)
        {
            speed += Time.deltaTime * 1;
        }
        {
            if (isLerping)
            {
                rb2d.AddForce(new Vector2(MainCamera.transform.position.x, 85) * 30);
                Holder.transform.position = new Vector3(Holder.transform.position.x, MainCamera.transform.position.y + 55, Holder.transform.position.z);
                //   Coin.transform.position = Vector3.Lerp(Coin.transform.position, new Vector3(Coin.transform.position.x, Coin.transform.position.y + distance, Coin.transform.position.z), speed);
                isLerping = false;
            }
        }
        if (Buildings.Count > 1)
        {
            if (MainCamera.transform.position.y - Buildings[BuildingID - 1].transform.position.y >= 85)
            {
                rb2d.linearVelocity = Vector2.zero;
                BackGroundCamera.GetComponent<Rigidbody>().linearVelocity = Vector2.zero;
            }
        }
        if (ScoreCount >= scoreToNextLevel)
        {
            LevelUp();
        }
        if (Input.GetMouseButtonDown(0))
        {
            Initialize();
        }
        if (BuildingBehavior.Collided)
        {
            if (BuildingID > 0 && BuildingID < Buildings.Count)
            {
                if (Buildings[BuildingID] != null && Buildings[BuildingID - 1] != null)
                {
                    GlobalFreezing();
                }
            }
            else if (BuildingID == 0)
            {
                InitialFreezing();
            }
        }
        if (falling)
        {
            if (!fall)
            {
                GlobalFalling();
            }
            falling = false;
        }
        if (Buildings.Count > 9)
        {
            if (!Deleted)
            {
                DeleteBuildings();
                Deleted = true;
            }
        }
        if (!Instans)
        {
            CheckVelocity();
        }
        if (BuildingID > 0 && BuildingID < Buildings.Count)
        {
            GlobalDeath();
        }
        else if (BuildingID == 0)
        {
            if (Buildings[BuildingID].transform.position.y < Base.transform.position.y + (.5f * BuiuldingHight))
            {
                InitialDeath();
            }
        }
        if (FallCounter == 1)
        {
            Hearts.GetComponent<SpriteRenderer>().sprite = TwoHearts;
        }
        else if (FallCounter == 2)
        {
            Hearts.GetComponent<SpriteRenderer>().sprite = OneHeart;
        }
        if (FallCounter == 3)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
    void InitialFreezing()
    {
        //  PlayePositiveSound();
        if ((Buildings[BuildingID].transform.position.x) >= (Base.transform.position.x - (1.1f * BuildingSize)) && (Buildings[BuildingID].transform.position.x) <= (Base.transform.position.x + (1.1f * BuildingSize)))
        {
            Buildings[BuildingID].GetComponent<Animator>().SetInteger("State", 1);
            Buildings[BuildingID].transform.localRotation = Base.transform.localRotation;
            Buildings[BuildingID].GetComponent<Rigidbody>().isKinematic = true;
        }
        if ((Buildings[BuildingID].transform.position.x) >= (Base.transform.position.x - (.1f * BuildingSize)) && (Buildings[BuildingID].transform.position.x) <= (Base.transform.position.x + (.1f * BuildingSize)))
        {
            Buildings[BuildingID].GetComponent<Animator>().SetInteger("State", 1);
            Buildings[BuildingID].GetComponent<Rigidbody>().isKinematic = true;
            headed = true;
        }
    }
    void GlobalFalling()
    {
        if (BuildingID > 0 && BuildingID < Buildings.Count)
        {
            FallCounter += 1;
            Stabilized.Remove(BuildingID);
            Buildings.RemoveAt(BuildingID);
            if (Buildings.Count > 9)
            {
                StablizedId--;
            }
            BuildingID--;
            fall = true;
        }
    }
    void GlobalFreezing()
    {
        // PlayePositiveSound();
        if (Mathf.Abs(Buildings[BuildingID].transform.position.x) == Mathf.Abs(Buildings[BuildingID - 1].transform.position.x))
        {
            Buildings[BuildingID].GetComponent<Rigidbody>().isKinematic = true;
            Buildings[BuildingID].GetComponent<Animator>().SetInteger("State", 1);
            headed = true;
        }
        else if ((Buildings[BuildingID].transform.position.x) >= (Buildings[BuildingID - 1].transform.position.x - (1.1f * BuildingSize)) && (Buildings[BuildingID].transform.position.x) <= (Buildings[BuildingID - 1].transform.position.x + (1.1f * BuildingSize)))
        {
            Buildings[BuildingID].GetComponent<Rigidbody>().isKinematic = true;
            Buildings[BuildingID].GetComponent<Animator>().SetInteger("State", 1);
            headed = false;
        }
        else
        {
            Buildings[BuildingID].GetComponent<Rigidbody>().linearVelocity = new Vector3(-20, -100, 0);
        }
        if ((Buildings[BuildingID].transform.position.x) >= (Buildings[BuildingID - 1].transform.position.x - (.1f * BuildingSize)) && (Buildings[BuildingID].transform.position.x) <= (Buildings[BuildingID - 1].transform.position.x + (.1f * BuildingSize)))
        {
            Buildings[BuildingID].GetComponent<Rigidbody>().isKinematic = true;
            Buildings[BuildingID].GetComponent<Animator>().SetInteger("State", 1);
            headed = true;
        }
    }
    void InitialDeath()
    {
        Destroy(Buildings[BuildingID]);
        FallCounter += 1;
        Buildings.RemoveAt(0);
        Stabilized.Remove(0);
        BuildingID = -1;
        StablizedId = 0;
        clicked = false;
        BuildingBehavior.Collided = false;
        falling = true;
    }
    void Initialize()
    {
        if (!clicked)
        {
            Buildings.Add(Instantiate(Building, new Vector3(Holder.transform.position.x, Holder.transform.position.y - distance, Holder.transform.position.z), Quaternion.identity) as GameObject);
            BuildingID++;
            //  Buildings[BuildingID].GetComponent<MeshRenderer>().material.mainTexture = BuildingTexture[Random.Range(0, BuildingTexture.Count)];
            stable = false;
            Instans = false;
            falling = false;
            fall = false;
            Stabilized.Add(BuildingID, false);
            Deleted = false;
            Buildings[BuildingID].GetComponent<Rigidbody>().linearVelocity = new Vector3(0, -gravitySpeed, 0);
            clicked = true;
        }
    }
    void GlobalDeath()
    {
        if ((Buildings[BuildingID].transform.position.y) < (Buildings[BuildingID - 1].transform.position.y - (2f * BuiuldingHight)))
        {
            Destroy(Buildings[BuildingID]);
            clicked = false;
            BuildingBehavior.Collided = false;
            falling = true;
        }


    }
    
    private void DeleteBuildings()
    {
        Destroy(Buildings[StablizedId]);
        StablizedId++;
    }
    private float CalculateBuildingWidth()
    {
        float CenterPoint = Base.GetComponent<MeshRenderer>().bounds.size.x / 2;
        return CenterPoint;
    }
    private float CalculateBuildingHight()
    {
        float CenterPoint = Base.GetComponent<MeshRenderer>().bounds.size.y / 2;
        return CenterPoint;
    }
    private void CheckVelocity()
    {
        if (BuildingBehavior.Collided)
        {
            if (Buildings != null)
            {
                if (Mathf.Abs(Buildings[BuildingID].GetComponent<Rigidbody>().linearVelocity.x) < 0.5f && Mathf.Abs(Buildings[BuildingID].GetComponent<Rigidbody>().linearVelocity.y) < 0.5f && Mathf.Abs(Buildings[BuildingID].GetComponent<Rigidbody>().linearVelocity.z) < 0.5f)
                {
                    Counter++;
                }
                else
                {
                    Counter = 0;
                }
            }
        }
        if (Counter >= 20)
        {
            Stabilized[BuildingID] = true;
            Buildings[BuildingID].GetComponent<Rigidbody>().isKinematic = true;
            clicked = false;
            BuildingBehavior.Collided = false;
            if (BuildingID > 0 && BuildingID < Buildings.Count)
            {
                isLerping = true;
            }
            else if (BuildingID == 0)
            {
                MainCamera.transform.position = new Vector3(MainCamera.transform.position.x, Base.transform.position.y + 70, MainCamera.transform.position.z);
                Holder.transform.position = new Vector3(Holder.transform.position.x, MainCamera.transform.position.y + 55, Holder.transform.position.z);
                BackGroundCamera.transform.position = new Vector3(BackGroundCamera.transform.position.x, Base.transform.position.y + 50, BackGroundCamera.transform.position.z);
            }
            Counter = 0;
            if (!stable)
            {
                if (headed)
                {
                    ScoreText.text = Score(true);
                }
                else
                {
                    ScoreText.text = Score(false);
                }
                stable = true;
            }
            Instans = true;
        }
    }
    string Score(bool Stable)
    {
        if (Stable)
        {
            ScoreCount += 10;

        }
        else
        {
            ScoreCount += 6;
        }
        return ScoreCount.ToString();
    }
    private void LevelUp()
    {
        if (difficultyLevel == maxDifficultyLevel)
        {
            return;
        }
        scoreToNextLevel *= 2;
        difficultyLevel += 2;
        HolderSpeed = HolderSpeed + 10f;
        gravitySpeed += 2;
        SkySpeed += .02f;
    }
}