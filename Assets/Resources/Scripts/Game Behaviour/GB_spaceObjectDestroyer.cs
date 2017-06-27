using UnityEngine;
using System.Collections;

public class GB_spaceObjectDestroyer : MonoBehaviour {

	private void Update() {
		if (this.gameObject.GetComponent<GOD_SpaceObject>().HP <= 0) {
			if (this.gameObject.name == "player") {
				GameObject.Find("gameBrain").GetComponent<GB_endLevel>().EndLevel(false);
			}
			else if (this.gameObject.name == "boss") {
				GameObject.Find("gameBrain").GetComponent<GB_endLevel>().EndLevel(true);
			}
			else {
				this.gameObject.SetActive(false);
			}
		}
	}
}
