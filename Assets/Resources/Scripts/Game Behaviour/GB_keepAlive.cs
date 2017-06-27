using UnityEngine;
using System.Collections;

public class GB_keepAlive : MonoBehaviour {

	public void Awake() {
		DontDestroyOnLoad(gameObject);
	}
}
