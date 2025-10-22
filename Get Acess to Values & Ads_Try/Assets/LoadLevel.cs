using UnityEngine;
using System.Collections;

public class LoadLevel : MonoBehaviour {

	public void LoadNow () {
	
		if (Application.loadedLevelName == "szene1") {
						Application.LoadLevel ("szene2");
				} 
		else {
			Application.LoadLevel("szene1");
				}
	}
}
