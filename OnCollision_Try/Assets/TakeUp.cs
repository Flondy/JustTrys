using UnityEngine;
using System.Collections;

public class TakeUp : MonoBehaviour
{
    void OnControllerColliderHit(ControllerColliderHit hitInfo)
    {
        if (hitInfo.gameObject.tag.Equals("Item"))
        {
            Destroy(hitInfo.gameObject);
            Debug.Log("Item wurde aufgenommen !");
        }
    }
}
