using UnityEngine;
using System.Collections;

public class GB_commitDifficulty : MonoBehaviour {

	private GB_playSettings temp, real;

	public void Start() {
		temp = GameObject.Find("gameBrain").GetComponent<GB_playSettings>();
		real = GameObject.Find("playSettings").GetComponent<GB_playSettings>();
	}

	public void Commit() {
		real.Difficulty = temp.Difficulty;
	}
}
