using UnityEngine;

public class GB_playSettings : MonoBehaviour
{

    private int difMode = 2;
    private float camSpeed = 0.05f;
    private float playerSpeed = 0.15f;
    private float shootSpeed = 650.0f;

    public int Difficulty
    {
        get
        {
            return difMode;
        }

        set
        {
            difMode = value;
        }
    }

    public float CameraSpeed
    {
        get
        {
            return camSpeed;
        }

        set
        {
            camSpeed = value;
        }
    }

    public float PlayerSpeed
    {
        get
        {
            return playerSpeed;
        }

        set
        {
            playerSpeed = value;
        }
    }

    public float ShootSpeed
    {
        get
        {
            return shootSpeed;
        }

        set
        {
            shootSpeed = value;
        }
    }
}