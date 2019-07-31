using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

public class GB_playerMovementController : MonoBehaviour
{

    private float playerSpeed, vertical, horizontal;
    private bool left = false, right = false, up = false, down = false;

    public bool MoveLeft
    {
        get
        {
            return left;
        }

        set
        {
            left = value;
        }
    }

    public bool MoveRight
    {
        get
        {
            return right;
        }

        set
        {
            right = value;
        }
    }

    public bool MoveUp
    {
        get
        {
            return up;
        }

        set
        {
            up = value;
        }
    }

    public bool MoveDown
    {
        get
        {
            return down;
        }

        set
        {
            down = value;
        }
    }

    private void Start()
    {
        playerSpeed = GameObject.Find("playSettings").GetComponent<GB_playSettings>().PlayerSpeed;
    }

    private void FixedUpdate()
    {
        vertical = CrossPlatformInputManager.GetAxisRaw("Vertical");
        horizontal = CrossPlatformInputManager.GetAxisRaw("Horizontal");

        if (vertical > 0.0f && vertical > 0.2f)
            gameObject.transform.position += new Vector3(0, playerSpeed, 0);
        else if (vertical < 0.0f && vertical < -0.2f)
            gameObject.transform.position += new Vector3(0, -playerSpeed, 0);

        if (horizontal > 0.0f && horizontal > 0.2f)
            gameObject.transform.position += new Vector3(playerSpeed, 0, 0);
        else if (horizontal < 0.0f && horizontal < -0.2f)
            gameObject.transform.position += new Vector3(-playerSpeed, 0, 0);
    }
}