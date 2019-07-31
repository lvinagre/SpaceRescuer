using UnityEngine;

public class GB_missileImpactController4Player : MonoBehaviour
{

    private GOD_SpaceObject playerGod;
    private GameObject explosion, boss;
    private AudioSource jukebox;
    private AudioClip explosionSound;

    private void Awake()
    {
        playerGod = GameObject.Find("player").GetComponent<GOD_SpaceObject>();
        explosion = Resources.Load("Prefabs/explosion") as GameObject;
        explosionSound = Resources.Load("Sounds/explosion") as AudioClip;
        jukebox = GameObject.Find("jukebox").GetComponent<AudioSource>();
        boss = GameObject.Find("boss");
    }

    private void OnTriggerEnter2D(Collider2D collisionObj)
    {
        if (collisionObj.gameObject.tag == "missile")
        {
            if (collisionObj.GetComponent<GB_missileImpactController4Player>() == null)
            {
                if (this.gameObject.tag == "missile")
                {
                    this.DestroyObj(this.gameObject, explosionSound);
                }
            }
        }
        else if (collisionObj.gameObject.name == "boss")
        {
            boss.GetComponent<GOD_SpaceObject>().HP -= (playerGod.DmP - boss.GetComponent<GOD_SpaceObject>().DP);
            if (this.gameObject.tag == "missile")
            {
                this.DestroyObj(this.gameObject, explosionSound);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collisionObj)
    {
        if (collisionObj.gameObject.name == "boss")
        {
            boss.GetComponent<GOD_SpaceObject>().HP -= (playerGod.DmP - boss.GetComponent<GOD_SpaceObject>().DP);
            GameObject explosionInstance = GameObject.Instantiate(explosion, collisionObj.transform.position, collisionObj.transform.rotation) as GameObject;
            jukebox.PlayOneShot(explosionSound);
        }
    }

    private void DestroyObj(GameObject obj2Destroy, AudioClip destroySound)
    {
        obj2Destroy.SetActive(false);
        if (destroySound.name == "explosion")
        {
            GameObject explosionInstance = GameObject.Instantiate(explosion, obj2Destroy.transform.position, obj2Destroy.transform.rotation) as GameObject;
        }
        jukebox.PlayOneShot(destroySound);
    }
}
