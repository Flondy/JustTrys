using UnityEngine;
using System.Collections;

public class DeleteCube : MonoBehaviour {

    public bool deleteNow = false;
	
	// Update is called once per frame
	void Update () {


        if (deleteNow)
        {
            deleteNow = false;
            Destroy(gameObject);
        }
	
	}




}
