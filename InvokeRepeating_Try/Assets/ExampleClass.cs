using UnityEngine;
using System.Collections;

public class ExampleClass : MonoBehaviour
{
    public Transform projectile;

    void Start()
    {
        Example();
    }

    void LaunchProjectile()
    {
        //Transform instance = Instantiate(projectile);
            
        //Destroy(instance);

        //instance.velocity = Random.insideUnitSphere * 5;
    }
    
    void Example()
    {
        InvokeRepeating("LaunchProjectile", 2, 0.3F);
    }
}
