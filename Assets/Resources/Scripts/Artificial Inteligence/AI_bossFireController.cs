using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class AI_bossFireController : MonoBehaviour
{

    public Transform[] shootPos;
    private GameObject landmine, missile;
    private float objSpeed, fireTimer, landTimer;
    private int currentLvl;
    List<GameObject> shootingPool, landminePool;
    private int poolSize = 15, landminePoolSize = 6;
    private GB_playSettings playSettings;
    float minX, maxX, minY, maxY;

    private void Awake()
    {
        missile = Resources.Load("Prefabs/missile") as GameObject;
        landmine = Resources.Load("Prefabs/landmine") as GameObject;
    }

    private void Start()
    {
        minX = Camera.main.ViewportToWorldPoint(Vector3.zero).x;
        maxX = Camera.main.ViewportToWorldPoint(Vector3.right).x;
        minY = Camera.main.ViewportToWorldPoint(Vector3.zero).y;
        maxY = Camera.main.ViewportToWorldPoint(Vector3.one).y / 3;

        playSettings = GameObject.Find("playSettings").GetComponent<GB_playSettings>();
        objSpeed = playSettings.ShootSpeed;
        currentLvl = int.Parse(SceneManager.GetActiveScene().name.Split(new char[] { '_' })[1]);

        shootingPool = new List<GameObject>();
        landminePool = new List<GameObject>();

        for (int i = 0; i < poolSize; i++)
        {
            GameObject tmpObj = GameObject.Instantiate(missile) as GameObject;
            tmpObj.SetActive(false);
            tmpObj.AddComponent<GB_missileImpactController4Boss>();
            shootingPool.Add(tmpObj);
        }

        for (int i = 0; i < landminePoolSize; i++)
        {
            GameObject tmpObj = GameObject.Instantiate(landmine) as GameObject;
            tmpObj.SetActive(false);
            landminePool.Add(tmpObj);
        }


    }

    private IEnumerator Fire()
    {
        for (int times = 0; times < playSettings.Difficulty; times++)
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
            yield return new WaitForSeconds(0.5f);
        }
    }

    private void LandMines()
    {
        for (int landCounter = 1; landCounter <= 3 + playSettings.Difficulty; landCounter++)
        {
            Vector3 tempPos = new Vector3(Random.Range(minX, maxX), Random.Range(minY, maxY), 0);
            for (int i = 0; i < landminePool.Count; i++)
            {
                if (!landminePool[i].activeInHierarchy)
                {
                    landminePool[i].transform.position = tempPos;
                    landminePool[i].transform.rotation = Quaternion.identity;
                    landminePool[i].SetActive(true);
                    break;
                }
            }
        }
    }

    private void Update()
    {
        this.fireTimer += Time.deltaTime;
        this.landTimer += Time.deltaTime;

        if (this.fireTimer >= 3.0f)
        {
            StartCoroutine(this.Fire());
            this.fireTimer = 0.0f;
        }

        if (currentLvl == 10)
        {
            if (this.landTimer >= Random.Range(7.5f, 15.0f))
            {
                this.LandMines();
                this.landTimer = 0.0f;
            }
        }
    }
}
