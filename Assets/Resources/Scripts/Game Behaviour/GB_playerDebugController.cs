using UnityEngine;
using System.Collections;

public class GB_playerDebugController : MonoBehaviour {

	private GB_playerFireController fire;
	private GB_playerMovementController move;

	private void Awake() {
		fire = this.gameObject.GetComponent<GB_playerFireController>();
		move = this.gameObject.GetComponent<GB_playerMovementController>();
	}

	private void Update() {

		if (Input.GetKeyDown(KeyCode.LeftControl)) {
			fire.Fire("medkit");
		}

		if (Input.GetKeyDown(KeyCode.Space)) {
			fire.Fire("missile");
		}

		if (Input.GetKeyDown(KeyCode.LeftArrow)) {
			move.MoveLeft = true;
		}
		if (Input.GetKeyDown(KeyCode.RightArrow)) {
			move.MoveRight = true;
		}
		if (Input.GetKeyDown(KeyCode.UpArrow)) {
			move.MoveUp = true;
		}
		if (Input.GetKeyDown(KeyCode.DownArrow)) {
			move.MoveDown = true;
		}

		if (Input.GetKeyUp(KeyCode.LeftArrow)) {
			move.MoveLeft = false;
		}
		if (Input.GetKeyUp(KeyCode.RightArrow)) {
			move.MoveRight = false;
		}
		if (Input.GetKeyUp(KeyCode.UpArrow)) {
			move.MoveUp = false;
		}
		if (Input.GetKeyUp(KeyCode.DownArrow)) {
			move.MoveDown = false;
		}
	}
}
