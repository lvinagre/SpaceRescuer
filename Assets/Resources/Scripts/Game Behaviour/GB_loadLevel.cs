using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GB_loadLevel : MonoBehaviour
{

    private AudioSource jukebox;

    private void Awake()
    {
        jukebox = GameObject.Find("jukebox").GetComponent<AudioSource>();
    }

    public void LoadLevel(bool isPrev)
    {
        if (isPrev)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void LoadLevel(string LevelToLoad)
    {
        SceneManager.LoadScene(LevelToLoad);
    }

    public void LoadLevelAfterSound(bool isPrev)
    {
        StartCoroutine(LoadLevelCo(isPrev));
    }

    public void LoadLevelAfterSound(string LevelToLoad)
    {
        StartCoroutine(LoadLevelCo(LevelToLoad));
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    IEnumerator LoadLevelCo(bool isPrev)
    {
        if (Time.timeScale == 0.0f)
        {
            Time.timeScale = 1.0f;
        }
        if (isPrev)
        {
            yield return new WaitForSeconds(jukebox.clip.length);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        }
        else
        {
            yield return new WaitForSeconds(jukebox.clip.length);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    IEnumerator LoadLevelCo(string Level)
    {
        if (Time.timeScale == 0.0f)
        {
            Time.timeScale = 1.0f;
        }
        yield return new WaitForSeconds(jukebox.clip.length);
        SceneManager.LoadScene(Level);
    }
}