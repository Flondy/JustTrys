using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ChangeXvalueOfEmptyObj : MonoBehaviour {

	public float x, y, z; 

	public float xWertImVector;

	public GameObject empty;

	public Slider derSlider;

	public Text showcordsT;



	// Update is called once per frame
	void Update () {

	x = empty.transform.position.x;
	y = empty.transform.position.y; // Speichert die Werte des positions x, y, z in den variablen um sie als Sting anzuszeigen.
	z = empty.transform.position.z; 
	

	showcordsT.text = "SPHERE KOORDINATEN\n" + "X = "+ x + "\tY = " + y + "\tZ = " + z; //Zeigt die Koordinaten von "position" des Empty Objects oben an 






	empty.transform.position = new Vector3 (xWertImVector, empty.transform.position.y, empty.transform.position.z); //Ändert jedes Frame den "position" Wert 

	xWertImVector = transform.position.x + derSlider.value; // Setzt den X Wert des Vectors gleich dem Wert "value" des Sliders. (Geht von -100 bis 100)
	


	

	}





}
