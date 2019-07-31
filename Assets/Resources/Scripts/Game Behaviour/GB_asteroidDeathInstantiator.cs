using UnityEngine;
using System.Collections.Generic;

public class GB_asteroidDeathInstantiator : MonoBehaviour
{

    private GameObject small, medium, large;
    private List<GameObject> smallAsteroidsPool, mediumAsteroidsPool, largeAsteroidsPool;
    private int poolSize = 30;

    private void Awake()
    {
        small = Resources.Load("Prefabs/asteroid_small") as GameObject;
        medium = Resources.Load("Prefabs/asteroid_medium") as GameObject;
        large = Resources.Load("Prefabs/asteroid_large") as GameObject;
    }

    private void Start()
    {

        smallAsteroidsPool = new List<GameObject>();
        for (int i = 0; i < poolSize; i++)
        {
            GameObject tmpObj = GameObject.Instantiate(small) as GameObject;
            tmpObj.SetActive(false);
            tmpObj.AddComponent<GB_asteroidDeathController>();
            smallAsteroidsPool.Add(tmpObj);
        }

        mediumAsteroidsPool = new List<GameObject>();
        for (int i = 0; i < poolSize; i++)
        {
            GameObject tmpObj = GameObject.Instantiate(medium) as GameObject;
            tmpObj.SetActive(false);
            tmpObj.AddComponent<GB_asteroidDeathController>();
            mediumAsteroidsPool.Add(tmpObj);
        }

        largeAsteroidsPool = new List<GameObject>();
        for (int i = 0; i < poolSize; i++)
        {
            GameObject tmpObj = GameObject.Instantiate(large) as GameObject;
            tmpObj.SetActive(false);
            tmpObj.AddComponent<GB_asteroidDeathController>();
            largeAsteroidsPool.Add(tmpObj);
        }
    }

    public void SpawnOnDeath(string size, string type, Vector3 mypos, Quaternion myrotat)
    {
        if (size == "medium")
        {
            for (int j = 0; j < 2; j++)
            {
                for (int i = 0; i < smallAsteroidsPool.Count; i++)
                {
                    if (!smallAsteroidsPool[i].activeInHierarchy)
                    {
                        smallAsteroidsPool[i].transform.position = mypos;
                        smallAsteroidsPool[i].transform.rotation = myrotat;
                        ChangeAsteroidType(smallAsteroidsPool[i], 1, type);
                        smallAsteroidsPool[i].SetActive(true);
                        smallAsteroidsPool[i].GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 1.5f)), ForceMode2D.Impulse);
                        break;
                    }

                }
            }
        }
        else if (size == "large")
        {
            for (int j = 0; j < 2; j++)
            {
                for (int i = 0; i < mediumAsteroidsPool.Count; i++)
                {
                    if (!mediumAsteroidsPool[i].activeInHierarchy)
                    {
                        mediumAsteroidsPool[i].transform.position = mypos;
                        mediumAsteroidsPool[i].transform.rotation = myrotat;
                        ChangeAsteroidType(mediumAsteroidsPool[i], 2, type);
                        mediumAsteroidsPool[i].SetActive(true);
                        mediumAsteroidsPool[i].GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 1.5f)), ForceMode2D.Impulse);
                        break;
                    }

                }
            }
        }
        else if (size == "xlarge")
        {
            for (int j = 0; j < 2; j++)
            {
                for (int i = 0; i < largeAsteroidsPool.Count; i++)
                {
                    if (!largeAsteroidsPool[i].activeInHierarchy)
                    {
                        largeAsteroidsPool[i].transform.position = mypos;
                        largeAsteroidsPool[i].transform.rotation = myrotat;
                        ChangeAsteroidType(largeAsteroidsPool[i], 3, type);
                        largeAsteroidsPool[i].SetActive(true);
                        largeAsteroidsPool[i].GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 1.5f)), ForceMode2D.Impulse);
                        break;
                    }

                }
            }
        }
    }

    private void ChangeAsteroidType(GameObject asteroid2Change, int asteroidSize, string asteroidType)
    {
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
        tempRend = Resources.Load<Sprite>("Images/Asteroids/Asteroids_" + size2String + "_" + asteroidType);
        asteroid2Change.GetComponent<SpriteRenderer>().sprite = tempRend;
        asteroid2Change.GetComponent<GOD_SpaceObject>().HP = Mathf.RoundToInt(asteroid2Change.GetComponent<GOD_SpaceObject>().HP * (1.0f + (float.Parse(asteroidType.Substring(2, 1)) / 100.0f)));
    }
}
