using UnityEngine;

public class GB_astronautBehavior : MonoBehaviour
{

    private AudioSource jukebox;
    private AudioClip help;
    private ParticleSystem ps;
    private float timer = 0.0f;

    private void Awake()
    {
        help = Resources.Load("Sounds/Help") as AudioClip;
        jukebox = GameObject.Find("jukebox").GetComponent<AudioSource>();
        ps = this.gameObject.GetComponent<ParticleSystem>();
    }

    private void FixedUpdate()
    {
        if (this.gameObject.GetComponent<Renderer>().isVisible)
        {
            if (timer >= 3.0f)
            {
                if (!ps.isPlaying)
                {
                    PlayAstronautAnimation();
                    timer = 0.0f;
                }
            }
            else
            {
                timer += Time.deltaTime;
            }
        }

        if (this.gameObject.transform.position.y <= Camera.main.transform.position.y)
        {
            GameObject.Find("gameBrain").GetComponent<GB_endLevel>().DestroyTemp();
        }
    }

    private void PlayAstronautAnimation()
    {
        ps.Play();
        jukebox.PlayOneShot(help, 0.3f);
    }
}
