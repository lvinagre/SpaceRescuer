using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GB_healthBarController : MonoBehaviour {

	public GOD_SpaceObject spaceObect;

	private void Start() {
		gameObject.GetComponent<Slider>().maxValue = spaceObect.HP;
		gameObject.GetComponent<Slider>().value = spaceObect.HP;
	}

	private void Update() {
		gameObject.GetComponent<Slider>().value = spaceObect.HP;
	}
}