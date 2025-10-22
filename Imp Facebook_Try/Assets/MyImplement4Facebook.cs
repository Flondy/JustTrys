using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class MyImplement4Facebook : MonoBehaviour
{
    public GameObject loginButton;
    public GameObject initButton;

    public GameObject loggedInAsUserIdText;
    public GameObject loggedInAsNameText;

    public GameObject profilbild;
    private Sprite userBild;

    public static List<object> friends = null;
    public static Dictionary<string, string> profile = null;
    public static List<object> scores = null;
    public static Dictionary<string, Texture> friendImages = new Dictionary<string, Texture>();

    public static Texture UserTexture;

    public static string username = null;
    public static string Username
    {
        get { return username; }
        set { username = value; }
    }

    void Start()
    {
        profilbild.SetActive(false);
        loggedInAsUserIdText.SetActive(false);
        loggedInAsNameText.SetActive(false);
    }

    public void Init()
    {
        // Initialize FB SDK
        FB.Init(SetInit, OnHideUnity);
    }

    // Update is called once per frame
    void Update()
    {
        //WENN PROFILBILD AKTIV DANN WEISE TEXTUR ZU
        if(profilbild.activeSelf == true)
        {
            profilbild.GetComponent<Image>().sprite = userBild;
        }
        if (FB.IsInitialized)
        {
            initButton.SetActive(false);
            loginButton.SetActive(true);
        }
        else
        {
            initButton.SetActive(true);
            loginButton.SetActive(false);
        }
        if (FB.IsLoggedIn)
        {
            //WEISE USERBILD EIN NEUES SPRITE AUS DEM TEXTURE ELEMENT AUS DEM GAMESTATEMANAGER ZU
            userBild = Sprite.Create((Texture2D)UserTexture, new Rect(0, 0, UserTexture.width, UserTexture.height), new Vector2(0.5f, 0.5f));
            profilbild.SetActive(true);
            loginButton.GetComponentInChildren<Text>().text = "Ausloggen";
            loggedInAsUserIdText.SetActive(true);
            loggedInAsUserIdText.GetComponent<Text>().text = "User ID :\n" + FB.UserId;
            loggedInAsNameText.SetActive(true);
            loggedInAsNameText.GetComponentInChildren<Text>().text = "Username :\n" + Username;
        }
        else
        {
            //WENN BUTTON AKTIV SETZE TEXT
            if (loginButton.activeSelf == true)
            {
                loginButton.GetComponentInChildren<Text>().text = "Einloggen";
            }
            profilbild.SetActive(false);
            loggedInAsUserIdText.SetActive(false);
            loggedInAsNameText.SetActive(false);
        }

    }

    public void LoggeEinUndAus()
    {
        if (FB.IsLoggedIn)
        {
            LogOut();
        }
        else
        {
            LogIn();
        }
    }

    public void LogIn()
    {
        FB.Login("email,publish_actions", LoginCallback);
    }

    public void LogOut()
    {
        FB.Logout();
    }

    void LoginCallback(FBResult result)
    {
        Util.Log("LoginCallback");

        if (FB.IsLoggedIn)
        {
            OnLoggedIn();
        }
    }

    private void SetInit()
    {
        Util.Log("SetInit");
        enabled = true; // "enabled" is a property inherited from MonoBehaviour                  
        if (FB.IsLoggedIn)
        {
            Util.Log("Already logged in");
            OnLoggedIn();
        }
    }

    private void OnHideUnity(bool isGameShown)
    {
        Util.Log("OnHideUnity");
        if (!isGameShown)
        {
            // pause the game - we will need to hide                                             
            Time.timeScale = 0;
        }
        else
        {
            // start the game back up - we're getting focus again                                
            Time.timeScale = 1;
        }
    }

    void OnLoggedIn()
    {
        Util.Log("Logged in. ID: " + FB.UserId);

        // Reqest player info and profile picture                                                                           
        FB.API("/me?fields=id,first_name,friends.limit(100).fields(first_name,id)", Facebook.HttpMethod.GET, APICallback);
        LoadPictureAPI(Util.GetPictureURL("me", 128, 128), MyPictureCallback);
    }

    void APICallback(FBResult result)
    {
        Util.Log("APICallback");
        if (result.Error != null)
        {
            Util.LogError(result.Error);
            // Let's just try again                                                                                                
            FB.API("/me?fields=id,first_name,friends.limit(100).fields(first_name,id)", Facebook.HttpMethod.GET, APICallback);
            return;
        }

        profile = Util.DeserializeJSONProfile(result.Text);
        Username = profile["first_name"];
        friends = Util.DeserializeJSONFriends(result.Text);
    }

    void MyPictureCallback(Texture texture)
    {
        Util.Log("MyPictureCallback");

        if (texture == null)
        {
            // Let's just try again
            LoadPictureAPI(Util.GetPictureURL("me", 128, 128), MyPictureCallback);
            return;
        }
        UserTexture = texture;
    }

    void LoadPictureAPI(string url, LoadPictureCallback callback)
    {
        FB.API(url, Facebook.HttpMethod.GET, result =>
        {
            if (result.Error != null)
            {
                Util.LogError(result.Error);
                return;
            }

            var imageUrl = Util.DeserializePictureURLString(result.Text);

            StartCoroutine(LoadPictureEnumerator(imageUrl, callback));
        });
    }

    IEnumerator LoadPictureEnumerator(string url, LoadPictureCallback callback)
    {
        WWW www = new WWW(url);
        yield return www;
        callback(www.texture);
    }

    delegate void LoadPictureCallback(Texture texture);
}