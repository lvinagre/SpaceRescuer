using UnityEngine;
using UnityEngine.SceneManagement;
using System.Text.RegularExpressions;

public class GB_endLevel : MonoBehaviour
{

    private GameObject player, gameCanvas, sucCanvas, overCanvas;
    private AudioSource jukebox;
    public bool hasEnded, tmpDestroyed;

    private void Start()
    {
        player = GameObject.Find("player");
        gameCanvas = GameObject.Find("canvas");
        sucCanvas = GameObject.Find("canvasWellDone");
        overCanvas = GameObject.Find("canvasGameOver");
        jukebox = GameObject.Find("jukebox").GetComponent<AudioSource>();
    }

    public void EndLevel(bool success)
    {
        if (!hasEnded)
        {
            GameObject.Find("MobileSingleStickControl").SetActive(false);

            if (success)
            {
                hasEnded = true;
                this.DestroyTemp();
                this.CleanParticles();
                player.SetActive(false);
                if (GameObject.Find("astronaut") != null)
                {
                    GameObject.Find("astronaut").SetActive(false);
                }
                gameCanvas.SetActive(false);
                GB_tripController.UpdateTrip();
                sucCanvas.GetComponent<Canvas>().enabled = true;
                jukebox.Stop();
                jukebox.clip = Resources.Load("Sounds/levelComplete") as AudioClip;
                jukebox.loop = false;
                jukebox.Play();
            }
            else
            {
                hasEnded = true;
                this.DestroyTemp();
                this.CleanParticles();
                player.SetActive(false);
                gameCanvas.SetActive(false);
                overCanvas.GetComponent<Canvas>().enabled = true;
                jukebox.Stop();
                jukebox.clip = Resources.Load("Sounds/gameOver") as AudioClip;
                jukebox.loop = false;
                jukebox.Play();
            }
        }
    }

    public void DestroyTemp()
    {
        if (!tmpDestroyed)
        {
            tmpDestroyed = true;
            GameObject.Destroy(Camera.main.GetComponent<GB_cameraController>());
            GameObject[] asteroids = GameObject.FindGameObjectsWithTag("asteroid");
            GameObject[] explosions = GameObject.FindGameObjectsWithTag("explosion");
            GameObject[] missiles = GameObject.FindGameObjectsWithTag("missile");
            GameObject[] lasers = GameObject.FindGameObjectsWithTag("laser");
            GameObject[] landmines = GameObject.FindGameObjectsWithTag("landmine");
            foreach (GameObject asteroid in asteroids)
            {
                if (asteroid.GetComponent<GB_asteroidDeathController>() != null)
                {
                    asteroid.GetComponent<GB_asteroidDeathController>().Ready4Death = false;
                }
                asteroid.SetActive(false);
            }
            foreach (GameObject explosion in explosions)
            {
                explosion.SetActive(false);
            }
            foreach (GameObject missile in missiles)
            {
                missile.SetActive(false);
            }
            foreach (GameObject laser in lasers)
            {
                laser.SetActive(false);
            }
            foreach (GameObject landmine in landmines)
            {
                if (landmine != null)
                {
                    landmine.SetActive(false);
                }
            }
            if (GameObject.Find("boss") != null)
            {
                GameObject.Find("boss").SetActive(false);
            }
        }
    }

    private void CleanParticles()
    {
        if (Regex.IsMatch(SceneManager.GetActiveScene().name, "AOGLevel_.*"))
        {
            if (GameObject.Find("starParticleSystem") != null)
            {
                GameObject.Find("starParticleSystem").GetComponent<ParticleSystem>().Stop();
                GameObject.Find("starParticleSystem").GetComponent<ParticleSystem>().Clear();
            }
            if (GameObject.Find("sandParticleSystem") != null)
            {
                GameObject.Find("sandParticleSystem").GetComponent<ParticleSystem>().Stop();
                GameObject.Find("sandParticleSystem").GetComponent<ParticleSystem>().Clear();
            }
        }
        else if (Regex.IsMatch(SceneManager.GetActiveScene().name, "BSNLevel_.*"))
        {
            if (GameObject.Find("nebulaParticleSystem") != null)
            {
                GameObject.Find("nebulaParticleSystem").GetComponent<ParticleSystem>().Stop();
                GameObject.Find("nebulaParticleSystem").GetComponent<ParticleSystem>().Clear();
            }
            if (GameObject.Find("weakNebulaParticleSystem") != null)
            {
                GameObject.Find("weakNebulaParticleSystem").GetComponent<ParticleSystem>().Stop();
                GameObject.Find("weakNebulaParticleSystem").GetComponent<ParticleSystem>().Clear();
            }
        }
    }
}