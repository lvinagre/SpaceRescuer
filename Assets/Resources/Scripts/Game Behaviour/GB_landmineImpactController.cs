using UnityEngine;

public class GB_landmineImpactController : MonoBehaviour
{

    private GameObject explosion;
    private AudioSource jukebox;
    private AudioClip explosionSound;

    private void Awake()
    {
        explosion = Resources.Load("Prefabs/explosion") as GameObject;
        explosionSound = Resources.Load("Sounds/explosion") as AudioClip;
        jukebox = GameObject.Find("jukebox").GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collisionObj)
    {
        if (collisionObj.gameObject.tag == "missile")
        {
            if (collisionObj.gameObject.GetComponent<GB_missileImpactController4Player>() != null)
            {
                collisionObj.gameObject.SetActive(false);
                GameObject explosionInstance = GameObject.Instantiate(explosion, this.transform.position, this.transform.rotation) as GameObject;
                jukebox.PlayOneShot(explosionSound);
                this.gameObject.SetActive(false);
            }
        }
        else if (collisionObj.gameObject.tag == "laser")
        {
            GameObject explosionInstance = GameObject.Instantiate(explosion, this.transform.position, this.transform.rotation) as GameObject;
            jukebox.PlayOneShot(explosionSound);
            this.gameObject.SetActive(false);
        }
    }
}
