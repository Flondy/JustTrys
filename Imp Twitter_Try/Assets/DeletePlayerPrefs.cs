using UnityEngine;
using System.Collections;

public class DeletePlayerPrefs : MonoBehaviour {

   public bool delete;
	
	// Update is called once per frame
	void Update () {
	
        if(delete)
        {
            PlayerPrefs.DeleteAll();
                delete = false;
                Debug.Log("ALLE PLAYERPREFS WURDEN GELÖSCHT");
        }
	}
}
