using UnityEngine;
using System.Collections;

public class GB_playerMovementController : MonoBehaviour {

	private float playerSpeed;
	private bool left = false, right = false, up = false, down = false;

	public bool MoveLeft {
		get {
			return left;
		}
		
		set {
			left = value;
		}
	}

	public bool MoveRight {
		get {
			return right;
		}
		
		set {
			right = value;
		}
	}

	public bool MoveUp {
		get {
			return up;
		}
		
		set {
			up = value;
		}
	}

	public bool MoveDown {
		get {
			return down;
		}
		
		set {
			down = value;
		}
	}

	private void Start() {
		playerSpeed = GameObject.Find("playSettings").GetComponent<GB_playSettings>().PlayerSpeed;
	}

	private void FixedUpdate() {
		if (MoveUp) {
			gameObject.transform.position += new Vector3(0,playerSpeed,0);
		}
		if (MoveDown) {
			gameObject.transform.position += new Vector3(0,-playerSpeed,0);
		}
		if (MoveLeft) {
			gameObject.transform.position += new Vector3(-playerSpeed,0,0);
		}
		if (MoveRight) {
			gameObject.transform.position += new Vector3(playerSpeed,0,0);
		}
	}
}