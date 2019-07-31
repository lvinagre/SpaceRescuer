using UnityEngine;

public class GB_asteroidImpactController : MonoBehaviour
{

    private GOD_SpaceObject playerGod;
    private GameObject explosion;
    private AudioSource jukebox;
    private AudioClip explosionSound, medkitDie, laserImpact;
    private GOD_SpaceObject mSpaceObject;

    private void Awake()
    {
        playerGod = GameObject.Find("player").GetComponent<GOD_SpaceObject>();
        explosion = Resources.Load("Prefabs/explosion") as GameObject;
        explosionSound = Resources.Load("Sounds/explosion") as AudioClip;
        medkitDie = Resources.Load("Sounds/medkitDie") as AudioClip;
        laserImpact = Resources.Load("Sounds/laser") as AudioClip;
        jukebox = GameObject.Find("jukebox").GetComponent<AudioSource>();
        mSpaceObject = this.GetComponent<GOD_SpaceObject>();
    }

    private void OnTriggerEnter2D(Collider2D collisionObj)
    {
        if (collisionObj.gameObject.tag == "missile")
        {
            mSpaceObject.HP -= (playerGod.DmP - mSpaceObject.defensePoints);
            this.DestroyObj(collisionObj.gameObject, explosionSound);
        }
        else if (collisionObj.gameObject.tag == "Player")
        {
            if (mSpaceObject.DmP > playerGod.DP)
            {
                playerGod.HP -= (mSpaceObject.DmP - playerGod.DP);
                this.DestroyObj(this.gameObject, explosionSound);
            }
            else
            {
                this.DestroyObj(this.gameObject, explosionSound);
            }
        }
        else if (collisionObj.gameObject.tag == "medkit")
        {
            this.DestroyObj(collisionObj.gameObject, medkitDie);
        }
        else if (collisionObj.gameObject.tag == "laser")
        {
            jukebox.PlayOneShot(laserImpact);
        }
    }

    private void OnTriggerStay2D(Collider2D collisionObj)
    {
        if (collisionObj.gameObject.tag == "laser")
        {
            mSpaceObject.HP -= (playerGod.DmP - mSpaceObject.defensePoints);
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