using UnityEngine;

public class GB_destroyOnLeaveScreen : MonoBehaviour
{

    private bool gotVisible = false;
    private float timer = 0.0f;
    private GB_asteroidDeathController deathController;

    private void Awake()
    {
        deathController = this.GetComponent<GB_asteroidDeathController>();
    }

    private void OnBecameVisible()
    {
        this.gotVisible = true;
    }

    private void Update()
    {
        if (this.gotVisible)
        {
            if (this.gameObject.GetComponent<Renderer>().isVisible)
            {
                this.timer = 0.0f;
            }
            else
            {
                if (this.timer >= 2.0f)
                {
                    if (deathController != null)
                    {
                        deathController.Ready4Death = false;
                        GameObject.Destroy(deathController);
                    }
                    this.gameObject.SetActive(false);
                }
                else
                {
                    this.timer += Time.deltaTime;
                }
            }
        }
        else
        {
            if (this.timer >= 2.0f)
            {
                if (deathController != null)
                {
                    deathController.Ready4Death = false;
                    GameObject.Destroy(deathController);
                }
                this.gameObject.SetActive(false);
            }
            else
            {
                this.timer += Time.deltaTime;
            }
        }
    }
}
