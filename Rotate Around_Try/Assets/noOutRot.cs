using UnityEngine;
using System.Collections;

public class noOutRot : MonoBehaviour
{

    void Update()
    {
        //Rotiert dieses Objekt um die Position der Sphere
        transform.RotateAround(GameObject.Find("RotatingCube").GetComponent<cubeRot>().middlesphere.transform.position, Vector3.back, GameObject.Find("RotatingCube").GetComponent<cubeRot>().rotationSpeed * Time.deltaTime);
    }
}
