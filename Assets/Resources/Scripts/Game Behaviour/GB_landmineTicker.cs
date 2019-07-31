using UnityEngine;

public class GB_landmineTicker : MonoBehaviour
{

    private float timer = 0.0f;
    private GameObject landmineExplosion = null;
    private AudioClip explosionSound = null;


    private void Start()
    {
        this.landmineExplosion = Resources.Load("Prefabs/landmine_explosion") as GameObject;
        this.explosionSound = Resources.Load("Sounds/explosion") as AudioClip;
    }
    private void Update()
    {
        this.timer += Time.deltaTime;

        if (this.timer >= 5.0f)
        {
            this.Explode();
        }
    }

    private void Explode()
    {
        GameObject explosionInstance = GameObject.Instantiate(this.landmineExplosion, this.transform.position, this.transform.rotation) as GameObject;
        this.GetComponent<AudioSource>().PlayOneShot(explosionSound);
        this.gameObject.SetActive(false);
    }

}
