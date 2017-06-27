using UnityEngine;
using System.Collections;

public class GB_destroyOnLeaveScreen : MonoBehaviour {

	private bool gotVisible = false;
	private float timer = 0.0f;

	private void OnBecameVisible() {
		this.gotVisible = true;
	}

	public void Update () {
		if (this.gotVisible) {
			if (this.gameObject.GetComponent<Renderer>().isVisible) {
				this.timer = 0.0f;
			}
			else {
				if (this.timer >= 2.0f) {
					if (this.GetComponent<GB_asteroidDeathController>() != null) {
						this.GetComponent<GB_asteroidDeathController>().Ready4Death = false;
						GameObject.Destroy(this.GetComponent<GB_asteroidDeathController>());
					}
					this.gameObject.SetActive(false);
				}
				else {
					this.timer += Time.deltaTime;
				}
			}
		}
		else {
			if (this.timer >= 2.0f) {
				if (this.GetComponent<GB_asteroidDeathController>() != null) {
					this.GetComponent<GB_asteroidDeathController>().Ready4Death = false;
					GameObject.Destroy(this.GetComponent<GB_asteroidDeathController>());
				}
				this.gameObject.SetActive(false);
			}
			else {
				this.timer += Time.deltaTime;
			}
		}
	}
}
