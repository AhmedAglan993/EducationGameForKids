using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class move : MonoBehaviour
{
    public GameObject RightArrow;
    public GameObject[] coins;
    public Vector3[] intialPosition;
    private float coinMoveVelocity;
    private float score = 0.0f;
    public Text scoreText;
    public Text highScore;
    private float MoveVelocity;
    public float verticalVelocity = 5.0f;
    public Animator anim;
    public float speed = 5f;
    Rigidbody2D rb;
    public static int currentCoinIndex;
    public static int currentCoinPositionIndex;
    private bool grounded = false;
    private bool Moving = false;

    // Use this for initialization
    void Start()
    {

        coins = new GameObject[30];
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        coins = GameObject.FindGameObjectsWithTag("Coins ");
        intialPosition = new Vector3[20];
        for (currentCoinIndex = 0; currentCoinIndex <= coins.Length - 1; currentCoinIndex++)
        {
            {
                intialPosition[currentCoinIndex] = coins[currentCoinIndex].transform.position;

                Debug.Log(intialPosition[currentCoinPositionIndex]);

            }

            Debug.Log(coins[currentCoinIndex].transform.position);





        }


    }

    // Update is called once per frame
    void Update()
    {
        MoveVelocity = 0;



        //Jump
        if (Input.GetKey(KeyCode.Space))
        {
            if (grounded)
            {

                GetComponent<Rigidbody2D>().linearVelocity = new Vector2(GetComponent<Rigidbody2D>().linearVelocity.x, verticalVelocity);
                anim.SetInteger("State", 2);
            }
            if (Moving)
            {
                anim.SetInteger("State", 5);
            }
            else
            {
                anim.SetInteger("State", 2);


            }
        }
        // the space button releasd
        if (Input.GetKeyUp(KeyCode.Space))
        {
           
                anim.SetInteger("State", 3);
            

        }

        //move to the right side
        if (Input.GetKey(KeyCode.RightArrow))
        {
            MoveVelocity = speed;
            transform.rotation = Quaternion.Euler(0, 0, 0);
            if (grounded)
            {
                Moving = true;

                anim.SetInteger("State", 1);
            }
        }
        // Move to the left side
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            Moving = true;
            MoveVelocity = -speed;
            transform.rotation = Quaternion.Euler(0, 180, 0);




            if (grounded)
            {

                anim.SetInteger("State", 1);
            }
        }
        // Releas the left button to change the animation state
        if (Input.GetKeyUp(KeyCode.LeftArrow))
        {
            anim.SetInteger("State", 0);
            Moving = false;
            print(Moving);

        }
        // Releas the Right button to change the animation state
        if (Input.GetKeyUp(KeyCode.RightArrow))
        {
            anim.SetInteger("State", 0);
            Moving = false;
        }
        rb.linearVelocity = new Vector2(MoveVelocity, rb.linearVelocity.y);

    }
    // The player hit some collider
    void OnTriggerEnter2D(Collider2D hit)
    {
        coinMoveVelocity = 0.0f;
        // the player reach the end point
        if (hit.gameObject.tag == ("Finish"))
        {

            Finish();
        }
        //the player collect a coin
        else if (hit.gameObject.tag == ("Coins "))
        {
            coinMoveVelocity = speed;
            hit.gameObject.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(coinMoveVelocity - 1.5f, verticalVelocity);

            Win();



        }
        // the player landed on the platform or the tree
        if (hit.gameObject.tag == ("Land") || hit.gameObject.tag == ("Obstacles"))
        {
            grounded = true;
        }
        // the player hit an enemy
        if (hit.gameObject.tag == ("Enemy"))
        {
            // the player has no coins 
            if (score < 1)
            {
                SceneManager.LoadScene("game");
            }
            // the player has at least one coin
            else
                for (currentCoinIndex = 0; currentCoinIndex < coins.Length; currentCoinIndex++)
                {
                    coins[currentCoinIndex].transform.position = intialPosition[currentCoinIndex];
                    Debug.Log(intialPosition[currentCoinIndex]);
                    coins[currentCoinIndex].GetComponent<Rigidbody2D>().isKinematic = true;
                   
                    Debug.Log(coins[currentCoinIndex].transform.position);


                }




        }
        Debug.Log(grounded);


    }
    // the player exit some colliders 
    void OnTriggerExit2D(Collider2D hit)
    {
        // the player isn't on the platform or tree
        if (hit.gameObject.tag == ("Land") || hit.gameObject.tag == ("Obstacles"))
        {
            grounded = false;
        }
        Debug.Log(grounded);


    }
    private void Death()
    {




    }
    // Called when the player reach the end 
    private void Finish()
    {
        gameObject.SetActive(false);
        for (currentCoinIndex = 0; currentCoinIndex < coins.Length; currentCoinIndex++)
        {
            coins[currentCoinIndex].SetActive(false);
        }

        Invoke("LoadNextScene", 2.0f);
        Debug.Log("SceneLoaded");



    }
    //Called when the player collect a coin
    private void Win()
    {
        score++;
        float scor = (int)score / 2;
        scoreText.text = ("Score: " + score);
    }
    private void LoadNextScene()
    {
        SceneManager.LoadScene("Movie");

    }

}
