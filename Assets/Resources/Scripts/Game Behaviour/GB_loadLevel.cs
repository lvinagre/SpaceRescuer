using UnityEngine;
using System.Collections;

public class GB_loadLevel : MonoBehaviour {

	private AudioSource jukebox;

	public void Awake() {
		jukebox = GameObject.Find("jukebox").GetComponent<AudioSource>();
	}

	public void LoadLevel(bool isPrev) {
		if (isPrev) {
			Application.LoadLevel(Application.loadedLevel - 1);
		}
		else {
			Application.LoadLevel(Application.loadedLevel + 1);
		}
	}

	public void LoadLevel(string LevelToLoad) {
		Application.LoadLevel(LevelToLoad);
	}

	public void LoadLevelAfterSound(bool isPrev) {
		StartCoroutine(LoadLevelCo(isPrev));
	}

	public void LoadLevelAfterSound(string LevelToLoad) {
		StartCoroutine(LoadLevelCo(LevelToLoad));
	}

	public void QuitGame () {
		Application.Quit();
	}

	IEnumerator LoadLevelCo(bool isPrev) {
		if (Time.timeScale == 0.0f) {
			Time.timeScale = 1.0f;
		}
		if (isPrev) {
			yield return new WaitForSeconds(jukebox.clip.length);
			Application.LoadLevel(Application.loadedLevel -1);
		}
		else {
			yield return new WaitForSeconds(jukebox.clip.length);
			Application.LoadLevel(Application.loadedLevel + 1);
		}
	}

	IEnumerator LoadLevelCo(string Level) {
		if (Time.timeScale == 0.0f) {
			Time.timeScale = 1.0f;
		}
		yield return new WaitForSeconds(jukebox.clip.length);
		Application.LoadLevel(Level);
	}
}