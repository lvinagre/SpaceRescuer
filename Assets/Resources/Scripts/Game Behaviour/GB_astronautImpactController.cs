using UnityEngine;

public class GB_astronautImpactController : MonoBehaviour
{

    private AudioSource jukebox;
    private AudioClip teleport;
    private GB_endLevel endLevel;

    private void Awake()
    {
        teleport = Resources.Load("Sounds/Teleport") as AudioClip;
        jukebox = GameObject.Find("jukebox").GetComponent<AudioSource>();
        endLevel = GameObject.Find("gameBrain").GetComponent<GB_endLevel>();
    }

    private void OnTriggerEnter2D(Collider2D collisionObj)
    {
        if (collisionObj.gameObject.tag == "Player")
        {
            jukebox.PlayOneShot(teleport);
            endLevel.DestroyTemp();
            endLevel.EndLevel(true);
            GameObject.Destroy(this.gameObject);
        }
    }
}
