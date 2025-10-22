using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class SaveScores : MonoBehaviour {

	public Text deathsshown;
	public Text scoreshown;

	public int savedscore;
	public int saveddeaths;

	void Start () {
	DontDestroyOnLoad(transform.gameObject);
	}

	// Update is called once per frame
	void Update () {


	if (Application.loadedLevelName == "szene1") {
			deathsshown = GameObject.Find("DeathsScoreText").GetComponent<Text>() as Text;
			scoreshown = GameObject.Find("ScoreText").GetComponent<Text>() as Text;

			
			scoreshown.text = "" + savedscore;
			deathsshown.text = "" + saveddeaths;
				}



		if (Application.loadedLevelName == "szene2") {
			deathsshown = GameObject.Find("DeathsScoreText").GetComponent<Text>() as Text;
			scoreshown = GameObject.Find("ScoreText").GetComponent<Text>() as Text;
			
			
			scoreshown.text = "" + savedscore;
			deathsshown.text = "" + saveddeaths;
		}
	
	}
}
