using UnityEngine;
using System.Collections;
using Twitter;
using UnityEngine.UI;

public class MyImplementForTwitter : MonoBehaviour
{
    private const string PLAYER_PREFS_TWITTER_USER_ID = "TwitterUserID";
    private const string PLAYER_PREFS_TWITTER_USER_SCREEN_NAME = "TwitterUserScreenName";
    private const string PLAYER_PREFS_TWITTER_USER_TOKEN = "TwitterUserToken";
    private const string PLAYER_PREFS_TWITTER_USER_TOKEN_SECRET = "TwitterUserTokenSecret";
    public string CONSUMER_KEY;
    public string CONSUMER_SECRET;

    private AccessTokenResponse m_AccessTokenResponse;
    private RequestTokenResponse m_RequestTokenResponse;

    public string m_PIN = "Please enter your PIN here.";
    private string m_Tweet = "Please enter your tweet here.";

    public GameObject loginButton;
    public GameObject usernameText;
    public GameObject loginstatusText;
    public GameObject enterPinButton;
    public GameObject pininputField;
    public GameObject twitterenabledimage;
    public GameObject twitterConImage;

    public bool eingeloggt = false;

    public int dataSavedAlready = 0;


    private void Start()
    {
        //INITIALISIERE NEUES OBJEKT
        m_AccessTokenResponse = new AccessTokenResponse();
        //LADE WERT
        dataSavedAlready = PlayerPrefs.GetInt("dataSavedAlready");

        enterPinButton.SetActive(false);
        pininputField.SetActive(false);
    }

    public void Update()
    {
        //SPEICHERE WERT
        PlayerPrefs.SetInt("dataSavedAlready", dataSavedAlready);

        //SETZE PIN STRING ZU INPUT FIELD VALUE
        m_PIN = pininputField.GetComponent<InputField>().value;

        //SETZE TEXTE
        loginstatusText.GetComponent<Text>().text = "Loginstatus :\n" + eingeloggt;

        //WENN STRINGS NICHT NULL/EMPTY SIND DANN IST EINGELOGGT TRUE
        if (!string.IsNullOrEmpty(m_AccessTokenResponse.Token) &&
            !string.IsNullOrEmpty(m_AccessTokenResponse.ScreenName) &&
            !string.IsNullOrEmpty(m_AccessTokenResponse.Token) &&
            !string.IsNullOrEmpty(m_AccessTokenResponse.TokenSecret))
        {
            //SETZE EINGELOGGT AUF TRUE
            dataSavedAlready = 1;
            eingeloggt = true;
            usernameText.SetActive(true);
            enterPinButton.SetActive(false);
            pininputField.SetActive(false);
            twitterenabledimage.SetActive(true);
            //NUR WENN TWITTERCONIMAGE AKTIV IST SETZE TEXT
            if (twitterConImage.activeSelf == true)
            {
                //SETZE TEXTE
                loginButton.GetComponentInChildren<Text>().text = "Ausloggen";
                usernameText.GetComponent<Text>().text = "Username :\n" + m_AccessTokenResponse.ScreenName;
            }
        }
        //WENN STRINGS NULL/EMPTY SIND DANN IST EINGELOGGT FALSE
        else
        {
            //SETZE EINGELOGGT AUF TRUE
            eingeloggt = false;
            usernameText.SetActive(false);
            twitterenabledimage.SetActive(false);
            //NUR WENN TWITTERCONIMAGE AKTIV IST SETZE TEXT
            if (twitterConImage.activeSelf == true)
            {
                //SETZE TEXTE
                //loginButton.GetComponentInChildren<Text>().text = "Einloggen";
            }
        }
    }

    //EINFACHER LOGIN BUTTON 
    public void EasyLoginButton()
    {
        //WENN NICHT EINGELOGGT - LOGGE EIN
        if (!eingeloggt)
        {
            if (dataSavedAlready == 0)
            {
                twitterConImage.SetActive(true);
            }
            else
            {
                LoadTwitterUserInfo();
            }
        }
        //WENN EINGELOGGT - LOGGE AUS
        else
        {
            m_AccessTokenResponse.UserId = null;
            m_AccessTokenResponse.ScreenName = null;
            m_AccessTokenResponse.Token = null;
            m_AccessTokenResponse.TokenSecret = null;
            Debug.Log("Du wurdest ausgeloggt ! :)");
        }
    }

    //FÜHRE AUS BEI LOGIN TO TWITTER - BUTTON CLICK
    public void LogInAndOut()
    {
        //WENN NICHT EINGELOGGT - LOGGE EIN
        if (!eingeloggt)
        {
            //WENN BOOL FALSE IST DANN MUSS ERST AUTHENTIFIZIERT WERDEN 
            if (dataSavedAlready == 0)
            {
                StartCoroutine(API.GetRequestToken(CONSUMER_KEY, CONSUMER_SECRET, OnRequestTokenCallback));
                enterPinButton.SetActive(true);
                pininputField.SetActive(true);
            }
            //WENN DATEN SCHON GESPEICHERT WURDEN ALSO BOOL TRUE IST DANN FÜHRE METHODE AUS UND LADE WERTE
            else
            {
                LoadTwitterUserInfo();
            }
        }
        //WENN EINGELOGGT - LOGGE AUS (SETZE ALLE STRINGS NULL)
        else
        {
            m_AccessTokenResponse.UserId = null;
            m_AccessTokenResponse.ScreenName = null;
            m_AccessTokenResponse.Token = null;
            m_AccessTokenResponse.TokenSecret = null;
            Debug.Log("Du wurdest ausgeloggt ! :)");
        }
    }


    public void EnterPinButtonPressed()
    {
        StartCoroutine(API.GetAccessToken(CONSUMER_KEY, CONSUMER_SECRET, m_RequestTokenResponse.Token, m_PIN,
                OnAccessTokenCallback));
    }



    private void LoadTwitterUserInfo()
    {
        m_AccessTokenResponse.UserId = PlayerPrefs.GetString(PLAYER_PREFS_TWITTER_USER_ID);
        m_AccessTokenResponse.ScreenName = PlayerPrefs.GetString(PLAYER_PREFS_TWITTER_USER_SCREEN_NAME);
        m_AccessTokenResponse.Token = PlayerPrefs.GetString(PLAYER_PREFS_TWITTER_USER_TOKEN);
        m_AccessTokenResponse.TokenSecret = PlayerPrefs.GetString(PLAYER_PREFS_TWITTER_USER_TOKEN_SECRET);

        if (!string.IsNullOrEmpty(m_AccessTokenResponse.Token) &&
            !string.IsNullOrEmpty(m_AccessTokenResponse.ScreenName) &&
            !string.IsNullOrEmpty(m_AccessTokenResponse.Token) &&
            !string.IsNullOrEmpty(m_AccessTokenResponse.TokenSecret))
        {
            string log = "LoadTwitterUserInfo - succeeded";
            log += "\n    UserId : " + m_AccessTokenResponse.UserId;
            log += "\n    ScreenName : " + m_AccessTokenResponse.ScreenName;
            log += "\n    Token : " + m_AccessTokenResponse.Token;
            log += "\n    TokenSecret : " + m_AccessTokenResponse.TokenSecret;
            Debug.Log(log);
        }
    }

    private void OnRequestTokenCallback(bool success, RequestTokenResponse response)
    {
        if (success)
        {
            string log = "OnRequestTokenCallback - succeeded";
            log += "\n    Token : " + response.Token;
            log += "\n    TokenSecret : " + response.TokenSecret;
            print(log);

            m_RequestTokenResponse = response;

            API.OpenAuthorizationPage(response.Token);
        }
        else
        {
            print("OnRequestTokenCallback - failed.");
        }
    }

    private void OnAccessTokenCallback(bool success, AccessTokenResponse response)
    {
        if (success)
        {
            string log = "OnAccessTokenCallback - succeeded";
            log += "\n    UserId : " + response.UserId;
            log += "\n    ScreenName : " + response.ScreenName;
            log += "\n    Token : " + response.Token;
            log += "\n    TokenSecret : " + response.TokenSecret;
            print(log);

            m_AccessTokenResponse = response;


            PlayerPrefs.SetString(PLAYER_PREFS_TWITTER_USER_ID, response.UserId);
            PlayerPrefs.SetString(PLAYER_PREFS_TWITTER_USER_SCREEN_NAME, response.ScreenName);
            PlayerPrefs.SetString(PLAYER_PREFS_TWITTER_USER_TOKEN, response.Token);
            PlayerPrefs.SetString(PLAYER_PREFS_TWITTER_USER_TOKEN_SECRET, response.TokenSecret);
        }
        else
        {
            print("OnAccessTokenCallback - failed.");
        }
    }

    private void OnPostTweet(bool success)
    {
        print("OnPostTweet - " + (success ? "succedded." : "failed."));
    }
}
