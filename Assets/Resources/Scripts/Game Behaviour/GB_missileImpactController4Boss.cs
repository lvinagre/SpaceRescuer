using UnityEngine;

public class GB_missileImpactController4Boss : MonoBehaviour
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
        if (collisionObj.gameObject.tag == "missile" || collisionObj.gameObject.tag == "laser")
        {
            if (collisionObj.GetComponent<GB_missileImpactController4Boss>() == null)
            {
                this.DestroyObj(this.gameObject, explosionSound);
            }
        }
        else if (collisionObj.gameObject.tag == "Player")
        {
            playerGod.HP -= (boss.GetComponent<GOD_SpaceObject>().DmP - playerGod.DP);
            this.DestroyObj(this.gameObject, explosionSound);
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
