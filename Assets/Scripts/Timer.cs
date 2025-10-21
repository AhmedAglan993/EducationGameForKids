using UnityEngine;
using System.Collections;
using System.Collections.Generic;

using UnityEngine.UI;
public class Timer : MonoBehaviour
{
    public List<Animator> CoinAnimator;
    public Text TimerText;
    public float timer = 10;
    public GameOver gameover;
    public int timer1;
    public static bool timerIsZero;
    public static bool timerOn;
    public static bool SoundPlayed;
    public static bool EndSoundPlayed;
    public AudioClip SpeedUpSound;
    public AudioClip LosingSound;
    // Use this for initialization
    void Start()
    {
        try
        {
            TimerText.text = timer.ToString();
            timerOn = true;
            SoundPlayed = false;
            EndSoundPlayed = false;
        }
        catch (System.Exception)
        {
            throw;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (timerOn)
        {
            timer -= Time.deltaTime;
            timer1 = Mathf.FloorToInt(timer);
            TimerText.text = timer1.ToString();
        }
        if (timer1 == 0)
        {

            timerOn = false;
            foreach (Animator a in CoinAnimator)
            {
                a.StopPlayback();
            }
            StartCoroutine(gameover.ShowEndScreen());
            AgentWalking.moving = false;
            if (!EndSoundPlayed)
            {
                AudioSource.PlayClipAtPoint(LosingSound, Vector3.zero, 2.5f);
                EndSoundPlayed = true;
            }
        }
        if (timer1 == 15)
        {
            if (!SoundPlayed)
            {
                AudioSource.PlayClipAtPoint(SpeedUpSound, Vector3.zero, 2.5f);
                SoundPlayed = true;
            }


        }






    }
}
