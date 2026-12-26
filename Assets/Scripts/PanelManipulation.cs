using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelManipulation : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject Panel;
    public GameObject Settings;
    void Start()
    {
        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OpenPanel()
    {
        Panel.SetActive(true);
        Settings.SetActive(false);
        Time.timeScale = 0;
    }
    public void ClosePanel()
    {
        Panel.SetActive(false);
        Settings.SetActive(true);
        Time.timeScale = 1;
    }
    public void GoToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
