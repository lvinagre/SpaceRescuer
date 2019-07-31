using UnityEngine;

public class GB_landmineExplosionImpactController : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collisionObj)
    {
        if (collisionObj.gameObject.name == "player")
        {
            collisionObj.GetComponent<GOD_SpaceObject>().HP -= (this.gameObject.GetComponent<GOD_SpaceObject>().DmP - collisionObj.GetComponent<GOD_SpaceObject>().DP);
        }
    }
}
