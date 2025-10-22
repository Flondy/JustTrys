using UnityEngine;
using System.Collections;

public class ToChangeValuesWithButtons : MonoBehaviour {


	// Use this for initialization
	public void ChangeDeaths () {
	if (GameObject.FindWithTag ("sm")) {

						GameObject.FindWithTag("sm").GetComponent<SaveScores>().saveddeaths += 1;
	}
	}


	// Use this for initialization
	public void ChangeScore () {
		if (GameObject.FindWithTag ("sm")) {
		
							GameObject.FindWithTag("sm").GetComponent<SaveScores>().savedscore += 1;
	}
	}
}
