using UnityEngine;
using System.Collections;

public class GB_astronautImpactController : MonoBehaviour {

	private AudioSource jukebox;
	private AudioClip teleport;
	
	private void Awake() {
		teleport = Resources.Load("Sounds/Teleport") as AudioClip;
		jukebox = GameObject.Find("jukebox").GetComponent<AudioSource>();
	}

	private void OnTriggerEnter2D(Collider2D collisionObj) {
		if (collisionObj.gameObject.tag == "Player") {
			jukebox.PlayOneShot(teleport);
			GameObject.Find("gameBrain").GetComponent<GB_endLevel>().DestroyTemp();
			GameObject.Find("gameBrain").GetComponent<GB_endLevel>().EndLevel(true);
			GameObject.Destroy(this.gameObject);
		}
	}
}
