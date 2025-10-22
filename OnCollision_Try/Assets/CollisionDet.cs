using UnityEngine;
using System.Collections;

public class CollisionDet : MonoBehaviour
{
    void OnCollisionStay(Collision colInfo)
    {
        if (colInfo.gameObject.name.Equals("GroundTerrain"))
        {
            Debug.Log(gameObject.name + " berührt den Boden !");
        }
    }
}
