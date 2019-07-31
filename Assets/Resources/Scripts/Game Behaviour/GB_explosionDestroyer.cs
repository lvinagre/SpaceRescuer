using UnityEngine;

public class GB_explosionDestroyer : MonoBehaviour
{

    private void Update()
    {
        if (!gameObject.GetComponent<ParticleSystem>().isPlaying)
        {
            GameObject.Destroy(this.gameObject);
        }
    }
}
