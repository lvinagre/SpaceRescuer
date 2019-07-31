using UnityEngine;
using System.Collections;
using System.Text.RegularExpressions;

public class AI_bossController : MonoBehaviour
{

    private bool ml = true, mr = false;
    private float bossSpeed, moveTimer;

    private void Start()
    {
        bossSpeed = GameObject.Find("playSettings").GetComponent<GB_playSettings>().PlayerSpeed * 0.5f;
    }

    private void Update()
    {
        moveTimer += Time.deltaTime;

        if (this.moveTimer >= Random.Range(1.0f, 6.0f))
        {
            if (this.mr)
            {
                this.MoveLeft();
                this.moveTimer = 0.0f;
            }
            else if (this.ml)
            {
                this.MoveRight();
                this.moveTimer = 0.0f;
            }
        }
    }

    private void FixedUpdate()
    {
        if (gameObject.transform.position.x <= Camera.main.ViewportToWorldPoint(Vector3.zero).x + GetComponent<Renderer>().bounds.extents.x)
        {
            this.MoveRight();
        }
        else if (gameObject.transform.position.x >= Camera.main.ViewportToWorldPoint(Vector3.one).x - GetComponent<Renderer>().bounds.extents.x)
        {
            this.MoveLeft();
        }

        if (this.mr)
        {
            gameObject.transform.position += new Vector3(bossSpeed, 0, 0);
        }
        else if (this.ml)
        {
            gameObject.transform.position += new Vector3(-bossSpeed, 0, 0);
        }
    }

    private void MoveLeft()
    {
        this.mr = false;
        this.ml = true;
    }

    private void MoveRight()
    {
        this.ml = false;
        this.mr = true;
    }
}
