using UnityEngine;

public class GB_spaceObjectDestroyer : MonoBehaviour
{
    private GB_endLevel endLevel;
    private GOD_SpaceObject spaceObject;

    private void Awake()
    {
        endLevel = GameObject.Find("gameBrain").GetComponent<GB_endLevel>();
        spaceObject = this.gameObject.GetComponent<GOD_SpaceObject>();
    }

    private void Update()
    {
        if (spaceObject.HP <= 0)
        {
            if (this.gameObject.name == "player")
            {
                endLevel.EndLevel(false);
            }
            else if (this.gameObject.name == "boss")
            {
                endLevel.EndLevel(true);
            }
            else
            {
                this.gameObject.SetActive(false);
            }
        }
    }
}
