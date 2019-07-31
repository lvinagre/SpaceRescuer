using UnityEngine;
using UnityEngine.SceneManagement;
using System.Text.RegularExpressions;

public class GB_backButtonPress : MonoBehaviour
{

    public GameObject[] canvasMng;
    private string levelName;

    private void Start()
    {
        levelName = SceneManager.GetActiveScene().name;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (levelName == "mainMenu")
            {
                if (canvasMng[0].activeSelf)
                {
                    canvasMng[0].SetActive(false);
                }
                else
                {
                    Application.Quit();
                }
            }
            else if (levelName == "galaxyChooser")
            {
                if (canvasMng[0].GetComponent<Canvas>().enabled == true)
                {
                    gameObject.GetComponent<GB_loadLevel>().LoadLevel(true);
                }
                else
                {
                    canvasMng[0].GetComponent<Canvas>().enabled = true;
                    canvasMng[1].GetComponent<Canvas>().enabled = false;
                    canvasMng[2].GetComponent<Canvas>().enabled = false;
                }
            }
            else if (Regex.IsMatch(levelName, ".{3}Level_[0-9]{1,2}"))
            {
                if (this.gameObject.GetComponent<GB_pauseController>().IsPaused)
                {
                    this.canvasMng[1].GetComponent<Canvas>().enabled = false;
                    this.canvasMng[0].GetComponent<Canvas>().enabled = true;
                    this.gameObject.GetComponent<GB_pauseController>().Unpause();
                }
                else
                {
                    this.gameObject.GetComponent<GB_pauseController>().Pause();
                    this.canvasMng[0].GetComponent<Canvas>().enabled = false;
                    this.canvasMng[1].GetComponent<Canvas>().enabled = true;
                }
            }
        }
    }
}