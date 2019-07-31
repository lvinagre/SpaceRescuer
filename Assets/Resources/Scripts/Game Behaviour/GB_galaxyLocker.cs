using UnityEngine;

public class GB_galaxyLocker : MonoBehaviour
{

    private void Awake()
    {
        int galaxyLock = int.Parse(GB_tripController.LoadTrip().Split(new char[] { '_' })[0]);
        int levelLock = int.Parse(GB_tripController.LoadTrip().Split(new char[] { '_' })[1]);
        this.Unlocker(galaxyLock, levelLock);
        GameObject.Destroy(this);
    }

    private void Unlocker(int lastOpenGalaxy, int lastOpenLevel)
    {
        if (lastOpenGalaxy == 1)
        {
            GameObject.Find("blueStarNebulaPanel").SetActive(false);

            for (int lvl = 1; lvl <= 10; lvl++)
            {

                if (lvl <= lastOpenLevel)
                {
                    GameObject.Find("level" + lvl.ToString() + "_AOG").SetActive(true);
                }
                else
                {
                    GameObject.Find("level" + lvl.ToString() + "_AOG").SetActive(false);
                }
            }
        }
        else if (lastOpenGalaxy == 2)
        {
            GameObject.Find("blueStarNebulaPanel").SetActive(true);

            for (int lvl = 1; lvl <= 10; lvl++)
            {
                GameObject.Find("level" + lvl.ToString() + "_AOG").SetActive(true);
            }

            for (int lvl = 1; lvl <= 10; lvl++)
            {
                if (lvl <= lastOpenLevel)
                {
                    GameObject.Find("level" + lvl.ToString() + "_BSN").SetActive(true);
                }
                else
                {
                    GameObject.Find("level" + lvl.ToString() + "_BSN").SetActive(false);
                }
            }
        }
    }
}