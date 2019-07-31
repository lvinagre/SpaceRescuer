using UnityEngine;

public class GB_cameraController : MonoBehaviour
{

    private float camSpeed;

    private void Start()
    {
        camSpeed = GameObject.Find("playSettings").GetComponent<GB_playSettings>().CameraSpeed;
    }

    private void FixedUpdate()
    {
        Camera.main.transform.position += new Vector3(0, camSpeed, 0);
    }
}
