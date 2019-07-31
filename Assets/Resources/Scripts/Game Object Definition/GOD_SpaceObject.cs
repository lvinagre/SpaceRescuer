using UnityEngine;

public class GOD_SpaceObject : MonoBehaviour
{

    public int healthPoints, defensePoints, damagePoints;

    public int HP
    {
        get
        {
            return healthPoints;
        }

        set
        {
            healthPoints = value;
        }
    }

    public int DP
    {
        get
        {
            return defensePoints;
        }

        set
        {
            defensePoints = value;
        }
    }

    public int DmP
    {
        get
        {
            return damagePoints;
        }

        set
        {
            damagePoints = value;
        }
    }
}