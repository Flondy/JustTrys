using UnityEngine;
using System.Collections;

public class FauxGravityBody : MonoBehaviour 
{
    public FauxGravityAttractor attractor;
    private Transform myTransform;

    void Start()
    {
        rigidbody.useGravity = false;
        rigidbody.constraints = RigidbodyConstraints.FreezeRotation;

        myTransform = transform;
    }

    void FixedUpdate()
    {
        if(attractor)
        {
            attractor.Attract(myTransform);
        }
    }
}
