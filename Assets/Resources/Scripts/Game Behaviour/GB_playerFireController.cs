using UnityEngine;
using System.Collections.Generic;

public class GB_playerFireController : MonoBehaviour
{

    public Transform[] shootPos;
    public Sprite laserForm;
    private GameObject missile, laser;
    List<GameObject> shootingPool, laserPool;
    private int poolSize = 30;

    private float objSpeed;

    private void Awake()
    {
        missile = Resources.Load("Prefabs/missile") as GameObject;
        laser = Resources.Load("Prefabs/laser") as GameObject;
    }

    private void Start()
    {
        objSpeed = GameObject.Find("playSettings").GetComponent<GB_playSettings>().ShootSpeed;

        shootingPool = new List<GameObject>();
        laserPool = new List<GameObject>();
        if (GameObject.Find("canvas").transform.Find("missile") != null)
        {
            for (int i = 0; i < poolSize; i++)
            {
                GameObject tmpObj = GameObject.Instantiate(missile) as GameObject;
                tmpObj.SetActive(false);
                tmpObj.AddComponent<GB_missileImpactController4Player>();
                shootingPool.Add(tmpObj);
            }
        }
        if (GameObject.Find("canvas").transform.Find("laser") != null)
        {
            for (int i = 0; i < poolSize; i++)
            {
                GameObject tmpObj = GameObject.Instantiate(laser) as GameObject;
                tmpObj.SetActive(false);
                tmpObj.AddComponent<GB_missileImpactController4Player>();
                tmpObj.GetComponent<SpriteRenderer>().sprite = laserForm;
                laserPool.Add(tmpObj);
            }
        }
    }

    public void Fire(string obj2Fire)
    {
        if (obj2Fire == "missile")
        {
            for (int sp = 0; sp < shootPos.Length; sp++)
            {
                for (int i = 0; i < shootingPool.Count; i++)
                {
                    if (!shootingPool[i].activeInHierarchy)
                    {
                        shootingPool[i].transform.position = shootPos[sp].position;
                        shootingPool[i].transform.rotation = shootPos[sp].rotation;
                        shootingPool[i].SetActive(true);
                        shootingPool[i].GetComponent<Rigidbody2D>().AddForce(shootPos[sp].up * objSpeed);
                        break;
                    }
                }
            }
        }
        else if (obj2Fire == "laser")
        {
            for (int sp = 0; sp < shootPos.Length; sp++)
            {
                for (int i = 0; i < laserPool.Count; i++)
                {
                    if (!laserPool[i].activeInHierarchy)
                    {
                        laserPool[i].transform.position = shootPos[sp].position;
                        laserPool[i].transform.rotation = shootPos[sp].rotation;
                        laserPool[i].SetActive(true);
                        laserPool[i].GetComponent<Rigidbody2D>().AddForce(shootPos[sp].up * objSpeed);
                        break;
                    }
                }
            }
        }
    }
}