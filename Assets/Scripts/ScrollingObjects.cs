using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollingObjects : MonoBehaviour
{
    private Rigidbody2D rb2d;
    float Speed;
    private int difficultyLevel = 1;
    private double maxDifficultyLevel = 10000000000000;
    private int scoreToNextLevel = 10;
    void Start()
    {
        Speed = 12;
        rb2d = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        rb2d.linearVelocity = new Vector2(-Speed, 0);

      
    }
   
}