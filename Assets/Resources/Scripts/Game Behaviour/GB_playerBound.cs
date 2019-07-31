using UnityEngine;
using UnityEngine.SceneManagement;

// Thanks to Jorjon
public class GB_playerBound : MonoBehaviour
{

    private int currentLvl;
    private float left, right, top, bottom, x, y;

    private void Start()
    {
        left = Camera.main.ViewportToWorldPoint(Vector3.zero).x;
        right = Camera.main.ViewportToWorldPoint(Vector3.one).x;
        top = Camera.main.ViewportToWorldPoint(Vector3.zero).y;
        bottom = Camera.main.ViewportToWorldPoint(Vector3.one).y;
        x = gameObject.transform.position.x;
        y = gameObject.transform.position.y;
        currentLvl = int.Parse(SceneManager.GetActiveScene().name.Split(new char[] { '_' })[1]);
    }

    private void Update()
    {
        left = Camera.main.ViewportToWorldPoint(Vector3.zero).x;
        right = Camera.main.ViewportToWorldPoint(Vector3.one).x;
        top = Camera.main.ViewportToWorldPoint(Vector3.zero).y;
        bottom = Camera.main.ViewportToWorldPoint(Vector3.one).y;
        x = gameObject.transform.position.x;
        y = gameObject.transform.position.y;

        if (currentLvl % 5 == 0)
        {
            bottom /= 3;
        }


        if (transform.position.x <= left + GetComponent<Renderer>().bounds.extents.x)
        {
            x = left + GetComponent<Renderer>().bounds.extents.x;
        }
        else if (transform.position.x >= right - GetComponent<Renderer>().bounds.extents.x)
        {
            x = right - GetComponent<Renderer>().bounds.extents.x;
        }
        if (transform.position.y <= top + GetComponent<Renderer>().bounds.extents.y)
        {
            y = top + GetComponent<Renderer>().bounds.extents.y;
        }
        else if (transform.position.y >= bottom - GetComponent<Renderer>().bounds.extents.y)
        {
            y = bottom - GetComponent<Renderer>().bounds.extents.y;
        }

        gameObject.transform.position = new Vector3(x, y, gameObject.transform.position.z);
    }
}
