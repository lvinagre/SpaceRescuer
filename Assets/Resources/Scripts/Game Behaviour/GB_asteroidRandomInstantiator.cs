using UnityEngine;
using System.Collections.Generic;

public class GB_asteroidRandomInstantiator : MonoBehaviour
{

    private int astMultip = 0;
    private float timer = 0.0f;
    private GameObject sizeGO = null;

    private List<GameObject> asteroidsPool;
    private int poolSize = 50;

    private void Start()
    {
        this.astMultip = GameObject.Find("playSettings").GetComponent<GB_playSettings>().Difficulty;

        asteroidsPool = new List<GameObject>();
        for (int i = 0; i < poolSize; i++)
        {
            GameObject tmpObj = GetRandomAsteroid();
            tmpObj.SetActive(false);
            tmpObj.AddComponent<GB_asteroidDeathController>();
            asteroidsPool.Add(tmpObj);
        }
    }

    private void FixedUpdate()
    {
        if (this.timer * (1 + this.astMultip / 10) >= Random.Range(Mathf.Pow(2.0f, 2.0f / (float)astMultip), 5.0f))
        {
            for (int asteroidQnty = 1; asteroidQnty <= astMultip; asteroidQnty++)
            {
                while (true)
                {
                    int randomAst = Random.Range(0, asteroidsPool.Count);
                    if (!asteroidsPool[randomAst].activeInHierarchy)
                    {
                        asteroidsPool[randomAst].transform.position = GetRandomPosition();
                        asteroidsPool[randomAst].transform.rotation = this.gameObject.transform.rotation;
                        asteroidsPool[randomAst].SetActive(true);
                        break;
                    }
                }
            }
            this.timer = 0.0f;
        }
        else
        {
            this.timer += Time.deltaTime;
        }
    }

    private GameObject GetRandomAsteroid()
    {
        GameObject asteroid;
        int size = Random.Range(1, 5);

        if (size == 1)
        {
            sizeGO = Resources.Load("Prefabs/asteroid_small") as GameObject;
        }
        else if (size == 2)
        {
            sizeGO = Resources.Load("Prefabs/asteroid_medium") as GameObject;
        }
        else if (size == 3)
        {
            sizeGO = Resources.Load("Prefabs/asteroid_large") as GameObject;
        }
        else
        {
            sizeGO = Resources.Load("Prefabs/asteroid_xlarge") as GameObject;
        }

        asteroid = GameObject.Instantiate(sizeGO) as GameObject;
        ChangeAsteroidType(asteroid, size);
        return asteroid;
    }

    private Vector3 GetRandomPosition()
    {
        Vector3 tempPos;
        float randomX = Random.Range(Camera.main.ViewportToWorldPoint(new Vector3(0, 0, Camera.main.nearClipPlane)).x, Camera.main.ViewportToWorldPoint(new Vector3(1, 0, Camera.main.nearClipPlane)).x);
        float randomY = Camera.main.ViewportToWorldPoint(new Vector3(0, 1, Camera.main.nearClipPlane)).y + Random.Range(2.0f, 5.0f);
        tempPos = new Vector3(randomX, randomY, 0);
        return tempPos;
    }

    private void ChangeAsteroidType(GameObject asteroid2Change, int asteroidSize)
    {
        int type = Random.Range(1, 9);
        string size2String = null;

        if (asteroidSize == 1)
        {
            size2String = "32x32";
        }
        else if (asteroidSize == 2)
        {
            size2String = "64x64";
        }
        else if (asteroidSize == 3)
        {
            size2String = "128x128";
        }
        else
        {
            size2String = "256x256";
        }

        Sprite tempRend = null;
        tempRend = Resources.Load<Sprite>("Images/Asteroids/Asteroids_" + size2String + "_00" + type.ToString());
        asteroid2Change.GetComponent<SpriteRenderer>().sprite = tempRend;
        asteroid2Change.GetComponent<GOD_SpaceObject>().HP = Mathf.RoundToInt(asteroid2Change.GetComponent<GOD_SpaceObject>().HP * (1.0f + (type / 100.0f)));
    }
}