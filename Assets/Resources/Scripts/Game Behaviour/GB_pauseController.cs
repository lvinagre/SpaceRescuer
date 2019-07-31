using UnityEngine;
using UnityEngine.SceneManagement;
using System.Text.RegularExpressions;

public class GB_pauseController : MonoBehaviour
{

    private bool pause;
    private GameObject player;
    private AudioSource[] aSources;
    private GB_endLevel gameBrain;
    private Canvas joystick;

    public bool IsPaused
    {
        get
        {
            return this.pause;
        }
    }

    private void Start()
    {
        player = GameObject.Find("player");
        gameBrain = GameObject.Find("gameBrain").GetComponent<GB_endLevel>();
        joystick = GameObject.Find("MobileSingleStickControl")?.GetComponent<Canvas>();
    }

    public void Unpause()
    {
        this.pause = false;
        joystick.enabled = true;
        Time.timeScale = 1.0f;
        player.SetActive(true);
        aSources = GameObject.FindObjectsOfType<AudioSource>();
        foreach (AudioSource aSource in aSources)
        {
            aSource.Play();
        }
        this.StartParticles();
    }

    public void Pause()
    {
        this.pause = true;
        joystick.enabled = false;
        Time.timeScale = 0.0f;
        player.SetActive(false);
        aSources = GameObject.FindObjectsOfType<AudioSource>();
        foreach (AudioSource aSource in aSources)
        {
            aSource.Pause();
        }
        this.StopParticles();
    }

    private void StopParticles()
    {
        if (gameBrain.hasEnded == false)
        {
            if (Regex.IsMatch(SceneManager.GetActiveScene().name, "AOGLevel_.*"))
            {
                GameObject.Find("starParticleSystem")?.GetComponent<ParticleSystem>().Stop();
                GameObject.Find("sandParticleSystem")?.GetComponent<ParticleSystem>().Stop();
            }
            else if (Regex.IsMatch(SceneManager.GetActiveScene().name, "BSNLevel_.*"))
            {
                GameObject.Find("nebulaParticleSystem")?.GetComponent<ParticleSystem>().Stop();
                GameObject.Find("weakNebulaParticleSystem")?.GetComponent<ParticleSystem>().Stop();
            }
        }
    }

    private void StartParticles()
    {
        if (gameBrain.hasEnded == false)
        {
            if (Regex.IsMatch(SceneManager.GetActiveScene().name, "AOGLevel_.*"))
            {
                GameObject.Find("starParticleSystem")?.GetComponent<ParticleSystem>().Play();
                GameObject.Find("sandParticleSystem")?.GetComponent<ParticleSystem>().Play();
            }
            else if (Regex.IsMatch(SceneManager.GetActiveScene().name, "BSNLevel_.*"))
            {
                GameObject.Find("nebulaParticleSystem")?.GetComponent<ParticleSystem>().Play();
                GameObject.Find("weakNebulaParticleSystem")?.GetComponent<ParticleSystem>().Play();
            }
        }
    }
}
