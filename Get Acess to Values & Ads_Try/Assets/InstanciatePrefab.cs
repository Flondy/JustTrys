using UnityEngine;
using System.Collections;

public class InstanciatePrefab : MonoBehaviour {

	public GameObject dasprefab;

	// Use this for initialization
	void Instanciate () {
	}
	
	// Update is called once per frame
	void Update () {
		if(!GameObject.FindWithTag("sm")) {
		Instantiate(dasprefab, new Vector3 (0, 0, 0), Quaternion.identity);
		}
	}
}
