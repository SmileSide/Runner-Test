using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuScript : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject Panel;
    public GameObject Settings;
    private int BestScore;
    public Text BestScoreText;
    void Start()
    {
        Debug.Log(PlayerPrefs.GetInt("BestScore", BestScore));
        BestScoreLoad();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void OpenPanel()
    {
        Panel.SetActive(true);
        Settings.SetActive(false);
    }
    public void ClosePanel()
    {
        Panel.SetActive(false);
        Settings.SetActive(true);
    }
    public void GoToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
    public void Delete()
    {
        PlayerPrefs.DeleteAll();
        BestScore = 0;
        BestScoreText.text = $"Ћучший счЄт = {BestScore}";
        ClosePanel();
    }
    public void BestScoreLoad()
    {
        if (PlayerPrefs.HasKey("BestScore"))
        {
        BestScore = PlayerPrefs.GetInt("BestScore");
        }
        
        BestScoreText.text = $"Ћучший счЄт = {BestScore}";
    }
}
