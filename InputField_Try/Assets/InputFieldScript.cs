using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class InputFieldScript : MonoBehaviour {

    public InputField inp;
    public Text showString;

    public string imInputF;

    void Start()
    {
    inp.value = "";
    }
	
	// Update is called once per frame
	void Update () {

        imInputF = "" + inp.value;

        if (imInputF.Length == 0)
        {

            Debug.Log("String.lengh ist 0");

        }
	
	}
}
