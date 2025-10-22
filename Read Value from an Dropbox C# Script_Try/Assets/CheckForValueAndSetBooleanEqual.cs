using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class CheckForValueAndSetBooleanEqual : MonoBehaviour {


	public Text showBooleanVal;

	public bool wertImGame;

	public bool wertInDropbox;

	
	// Update is called once per frame
	void Update () {

	showBooleanVal.text = "" + wertImGame;

	wertImGame = wertInDropbox;

	}
}
