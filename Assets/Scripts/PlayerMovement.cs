using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Timers;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    public float jumpSTR;
    public Animator Anim;
    private float scoreP = 1;
    public int score;
    public Text ScoreText;
    private int BestScore;
    public AudioSource JumpAudio;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ScoreText.text = $"счёт = {score}";
    }

    //&& - "И" // || - "Или" //

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PlayerJump();
        }
        if (rb.velocity.y > 0.01f)
        {
            Anim.Play("PlayerJump");
        }
        else if (rb.velocity.y < -0.01f)
        {
            Anim.Play("Fall");
        }
        else
        {
            Anim.Play("PlayerRun");
        }
        scorePlus();
    }
    public void PlayerJump()
    {
        if (rb.velocity.y < 0.01f && rb.velocity.y > -0.01f)
        {
            rb.velocity = new Vector2(0, jumpSTR);
            JumpAudio.Play();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
     if (collision.tag == "Enemy")
        {
            // Save() //
            BestScoreLoad();
            if (score > BestScore)
            {
                BestScore = score;
                SaveBScore();
            }
            SceneManager.LoadScene("Defeat");
            Debug.Log("Поражение");
        }   
    }
    public void SaveBScore()
    {
        PlayerPrefs.SetInt("BestScore", BestScore);
        PlayerPrefs.Save();
    }
    public void scorePlus()
    {
        scoreP -= Time.deltaTime;
        if (scoreP <= 0)
        {
            score++;
            scoreP = 1;
            ScoreText.text = $"счёт = {score}";
        }
    }
    public void BestScoreLoad()
    {
        if (PlayerPrefs.HasKey("BestScore"))
        {
            BestScore = PlayerPrefs.GetInt("BestScore");
        }
    }


}
