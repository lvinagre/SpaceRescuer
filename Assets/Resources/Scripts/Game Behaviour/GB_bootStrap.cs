using UnityEngine;
using System.Collections;

public class GB_bootStrap : MonoBehaviour {

	public void Start() {
		Application.LoadLevel(Application.loadedLevel + 1);
	}
}
