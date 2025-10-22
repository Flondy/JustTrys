using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Sfs2X;
using Sfs2X.Core;
using Sfs2X.Requests;
using Sfs2X.Entities;

public class GameStartScript : MonoBehaviour {

    //GUI 
    public GameObject connectToServer;
        public Slider loadingBarSlider;
        public float loadingSpeed;

    public GameObject cantConnect;

    public GameObject connected;

    public GameObject loggedIn;

    public GameObject loginNow;

    public GameObject registerNew;
    //GUI ENDE

    public string ServerIP = "127.0.0.1";
    public int ServerPort = 9933;
    public string EmailAdress = "";
    public string Password = "";

    public bool connectionStatus;
    public bool alreadyLoggedIn;

    public string savedEmail = "";
    public string savedPassword = "";
    

    SmartFox sfs;

	// Use this for initialization
	void Start () {
        savedEmail = PlayerPrefs.GetString("savedEmail");
        savedPassword = PlayerPrefs.GetString("savedPassword");
        sfs = new SmartFox();
        sfs.ThreadSafeMode = true;
        //sfs.AddEventListener(SFSEvent.CONNECTION, OnConnection);
        ConnectNowToServer();
	}

    // Update is called once per frame
    void Update()
    {
        PlayerPrefs.SetString("savedEmail", savedEmail);
        PlayerPrefs.SetString("savedPassword", savedPassword);
        connectionStatus = sfs.IsConnected;

        if(savedEmail.Length == 0 && savedPassword.Length == 0)
        {
            alreadyLoggedIn = true;
        }
        else
        {
            alreadyLoggedIn = false;
        }
        if (connectToServer.activeSelf == true && loadingBarSlider.value != 100)
        {
            loadingBarSlider.value += loadingSpeed;
        }

        if (connectToServer.activeSelf == true && loadingBarSlider.value == 100 && sfs.IsConnected == true)
        {
            TurnOffAll();
            connected.SetActive(true);
            if(alreadyLoggedIn)
            {
                sfs.Send(new LoginRequest(savedEmail, savedPassword, "BasicExamples"));
            }
            else
            {
                TurnOffAll();
                loginNow.SetActive(true);
            }
        }

        if (connectToServer.activeSelf == true && loadingBarSlider.value > 50 && sfs.IsConnected == false)
        {
            TurnOffAll();
            cantConnect.SetActive(true);
        }

        if(connectToServer.activeSelf == false && sfs.IsConnected == false)
        {
            TurnOffAll();
            cantConnect.SetActive(true);
        }

        if (connected.activeSelf == true && sfs.is == false)
        {
            TurnOffAll();
            cantConnect.SetActive(true);
        }
    }

    public void TurnOffAll()
    {
        connectToServer.SetActive(false);
        cantConnect.SetActive(false);
        connected.SetActive(false);
        loggedIn.SetActive(false);
        loginNow.SetActive(false);
        registerNew.SetActive(false);
    }

    public void GotoFlondyServerPage()
    {
        Application.OpenURL("http://flondy.com/");
    }

    public void ConnectNowToServer()
    {
        TurnOffAll();
        connectToServer.SetActive(true);
        loadingBarSlider.value = 0;
        sfs.Connect(ServerIP, ServerPort);
    }

    //// OnConnection
    //void OnConnection(BaseEvent e)
    //{
    //    if ((bool)e.Params["success"])
    //    {
    //        Debug.Log("Successfully connected");
    //    }
    //    else
    //    {
    //        Debug.Log("Connection failed");
    //    }
    //}

    void OnApplicationQuit()
    {
        if(sfs.IsConnected)
        {
            sfs.Disconnect();
        }
    }
}
