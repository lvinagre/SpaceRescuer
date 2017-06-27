using UnityEngine;
using System.Collections;
using System.Text.RegularExpressions;

public class GB_pauseController : MonoBehaviour {

	private bool pause;
	private GameObject player;
	private AudioSource[] aSources;
	private GB_endLevel gameBrain;

	public bool IsPaused {
		get {
			return this.pause;
		}
	}

	private void Start(){
		player = GameObject.Find("player");
		gameBrain = GameObject.Find("gameBrain").GetComponent<GB_endLevel>();
	}

	public void Unpause() {
		this.pause = false;
		Time.timeScale = 1.0f;
		player.SetActive(true);
		aSources = GameObject.FindObjectsOfType<AudioSource>();
		foreach (AudioSource aSource in aSources) {
			aSource.Play();
		}
		this.StartParticles();
	}

	public void Pause() {
		this.pause = true;
		Time.timeScale = 0.0f;
		player.SetActive(false);
		aSources = GameObject.FindObjectsOfType<AudioSource>();
		foreach (AudioSource aSource in aSources) {
			aSource.Pause();
		}
		this.StopParticles();
	}

	private void StopParticles() {
		if (gameBrain.hasEnded == false) {
			if (Regex.IsMatch(Application.loadedLevelName,"AOGLevel_.*")) {
				if (GameObject.Find("starParticleSystem") != null) {
					GameObject.Find("starParticleSystem").GetComponent<ParticleSystem>().Stop();
				}
				if (GameObject.Find("sandParticleSystem") != null) {
					GameObject.Find("sandParticleSystem").GetComponent<ParticleSystem>().Stop();
				}
			}
			else if (Regex.IsMatch(Application.loadedLevelName,"BSNLevel_.*")) {
				if (GameObject.Find("nebulaParticleSystem") != null) {
					GameObject.Find("nebulaParticleSystem").GetComponent<ParticleSystem>().Stop();
				}
				if (GameObject.Find("weakNebulaParticleSystem") != null) {
					GameObject.Find("weakNebulaParticleSystem").GetComponent<ParticleSystem>().Stop();
				}
			}
		}
	}

	private void StartParticles() {
		if (gameBrain.hasEnded == false) {
			if (Regex.IsMatch(Application.loadedLevelName,"AOGLevel_.*")) {
				if (GameObject.Find("starParticleSystem") != null) {
					GameObject.Find("starParticleSystem").GetComponent<ParticleSystem>().Play();

				}
				if (GameObject.Find("sandParticleSystem") != null) {
					GameObject.Find("sandParticleSystem").GetComponent<ParticleSystem>().Play();
				}
			}
			else if (Regex.IsMatch(Application.loadedLevelName,"BSNLevel_.*")) {
				if (GameObject.Find("nebulaParticleSystem") != null) {
					GameObject.Find("nebulaParticleSystem").GetComponent<ParticleSystem>().Play();
				}
				if (GameObject.Find("weakNebulaParticleSystem") != null) {
					GameObject.Find("weakNebulaParticleSystem").GetComponent<ParticleSystem>().Play();
				}
			}
		}
	}
}
