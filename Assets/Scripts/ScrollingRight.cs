using UnityEngine;
using System.Collections;

public class ScrollingRight : MonoBehaviour
{
    private Rigidbody2D rb2d;
    float Speed;
    private int difficultyLevel = 1;
    private double maxDifficultyLevel = 10000000000000;
    private int scoreToNextLevel = 50;
    void Start()
    {
        Speed = 12;
        rb2d = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb2d.linearVelocity = new Vector2(Speed, 0);

        if (Bird.ScoreCount >= scoreToNextLevel)
        {
            LevelUp();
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
        Speed += 1;
        Debug.Log(difficultyLevel);
    }
}
