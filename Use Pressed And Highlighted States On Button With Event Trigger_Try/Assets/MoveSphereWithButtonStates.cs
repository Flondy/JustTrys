using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class MoveSphereWithButtonStates : MonoBehaviour {


	public GameObject sphere;

	public bool highlighted, pressed;
	
	public float x, z;

	public Text showcordstext;




	public void ButtonHighlighted () {
	highlighted = true;
	}


	public void ButtonNotHighlightedAnymore () {
	highlighted = false;
	}


	public void ButtonPressed () {
	pressed = true;
	}


	public void ButtonNotPressedAnymore () {
	pressed = false;
	}







	void Update(){

	showcordstext.text = "SPHERE KOORDINATEN\n" + "X = "+ x + "\tY = 1" + "\tZ = " + z;
	
	sphere.transform.position = new Vector3 (x, 1f, z);

	if(highlighted == false & pressed == false){
			x = 0f;
			z = 0f;
	}




	if (highlighted == true) {
		    x = -2f;
			z = 0f;
	}




	if (pressed == true) {
			x = 2f;
	}
	






	}




	// MERKE !!! STATUS HIGHLIGHTED SPRINGT AUF FALSE WENN STATUS PRESSED AKTIV WIRD !!!!



}
