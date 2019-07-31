using UnityEngine;

public class GB_asteroidDeathController : MonoBehaviour
{

    private int startingHP;
    private string size, type;
    private bool shouldCreate = true;
    private bool isQuitting;
    private GB_asteroidDeathInstantiator deathInstantiator;

    public bool Ready4Death
    {
        get
        {
            return this.shouldCreate;
        }

        set
        {
            this.shouldCreate = value;
        }
    }

    private void Start()
    {
        startingHP = this.gameObject.GetComponent<GOD_SpaceObject>().HP;
        deathInstantiator = GameObject.Find("asteroidDeathInstantiator").GetComponent<GB_asteroidDeathInstantiator>();
    }

    private void OnApplicationQuit()
    {
        this.isQuitting = true;
    }


    private void OnDisable()
    {
        if (!isQuitting && this.shouldCreate)
        {
            size = this.gameObject.name.Split(new char[] { '_' })[1].Split(new char[] { '(' })[0];
            if (size != "small")
            {
                type = this.gameObject.GetComponent<SpriteRenderer>().sprite.ToString().Split(new char[] { '_' })[2].Substring(0, 3);
                deathInstantiator.SpawnOnDeath(size, type, this.transform.position, this.transform.rotation);
            }
        }

        this.gameObject.GetComponent<GOD_SpaceObject>().HP = startingHP;
    }
}
