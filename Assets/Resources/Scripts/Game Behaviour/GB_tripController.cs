using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Text.RegularExpressions;

public static class GB_tripController
{

    public static void UpdateTrip()
    {
        string levelName = SceneManager.GetActiveScene().name;

        int galaxyLock = int.Parse(GB_tripController.LoadTrip().Split(new char[] { '_' })[0]);
        int levelLock = int.Parse(GB_tripController.LoadTrip().Split(new char[] { '_' })[1]);
        int currentLvl = int.Parse(levelName.Split(new char[] { '_' })[1]);
        int currentGal = 1;

        if (Regex.IsMatch(levelName, "AOG.*"))
        {
            currentGal = 1;
        }
        else if (Regex.IsMatch(levelName, "BSN.*"))
        {
            currentGal = 2;
        }

        using (StreamWriter sw = new StreamWriter(Application.persistentDataPath + "/missionControl.dat", false, System.Text.Encoding.UTF8))
        {

            if (currentLvl == 10)
            {
                if (currentGal >= galaxyLock)
                {
                    sw.Write((galaxyLock + 1).ToString() + "_1");
                }
                else
                {
                    sw.Write(galaxyLock.ToString() + "_" + levelLock.ToString());
                }
            }
            else
            {
                if (currentGal >= galaxyLock)
                {
                    if (currentLvl >= levelLock)
                    {
                        sw.Write(currentGal.ToString() + "_" + (currentLvl + 1).ToString());
                    }
                    else
                    {
                        sw.Write(galaxyLock.ToString() + "_" + levelLock.ToString());
                    }
                }
                else
                {
                    sw.Write(galaxyLock.ToString() + "_" + levelLock.ToString());
                }
            }
        }
    }

    public static string LoadTrip()
    {
        if (File.Exists(Application.persistentDataPath + "/missionControl.dat"))
        {
            using (StreamReader sr = new StreamReader(Application.persistentDataPath + "/missionControl.dat", System.Text.Encoding.UTF8))
            {
                return sr.ReadToEnd();
            }
        }
        else
        {
            return "1_1";
        }
    }
}
