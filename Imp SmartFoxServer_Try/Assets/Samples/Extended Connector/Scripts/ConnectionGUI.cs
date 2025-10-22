using UnityEngine;
using System;
using System.Collections.Generic;
using Sfs2X;
using Sfs2X.Core;
using Sfs2X.Logging;
using Sfs2X.Util;

public class ConnectionGUI : MonoBehaviour
{
	//----------------------------------------------------------
	// Setup variables
	//----------------------------------------------------------
	public string serverName = "127.0.0.1";		// Use Unity Inspector to change this value
	public int serverPort = 8888;				// Use Unity Inspector to change this value
	public LogLevel logLevel = LogLevel.INFO;	// Use Unity Inspector to change this value
	public GUISkin sfsSkin;
	
	private string statusMessage = "";
	private SmartFox smartFox;
	private List<string> logMessages = new List<string>();
	private Vector2 logScrollPosition;	

	//----------------------------------------------------------
	// Called when program starts
	//----------------------------------------------------------
	void Start()
	{
		smartFox = new SmartFox(UseWebSocket.WS, true);

		// Register for basic callbacks
		smartFox.AddEventListener(SFSEvent.CONNECTION, OnConnection);
		smartFox.AddEventListener(SFSEvent.CONNECTION_LOST, OnConnectionLost);
		smartFox.AddEventListener(SFSEvent.LOGIN, OnLogin);
		smartFox.AddEventListener(SFSEvent.LOGIN_ERROR, OnLoginError);
		smartFox.AddEventListener(SFSEvent.PING_PONG, OnPingPong);
		
		// Also register for all log messages from the API
		smartFox.Log.LoggingLevel = logLevel;
		smartFox.Log.EnableEventDispatching = true;
		smartFox.Log.EnableConsoleTrace = false;
		smartFox.AddLogListener(LogLevel.DEBUG, OnDebugMessage);
		smartFox.AddLogListener(LogLevel.INFO, OnInfoMessage);
		smartFox.AddLogListener(LogLevel.WARN, OnWarnMessage);
		smartFox.AddLogListener(LogLevel.ERROR, OnErrorMessage);

		statusMessage = "Not connected (client API v" + smartFox.Version + ")";
		logMessages.Add("LOG MESSAGES");
	}
	
	//----------------------------------------------------------
	// As Unity is not thread safe, we process the queued up callbacks every physics tick
	//----------------------------------------------------------
	void Update() {
		smartFox.ProcessEvents();
	}
	
	//----------------------------------------------------------
	// Draw GUI every frame
	//----------------------------------------------------------

	void OnGUI() {
		if (smartFox == null) return;

		GUI.skin = sfsSkin;
		
		// Lets just quickly set up some GUI layout variables
		float panelWidth = 400;
		float panelHeight = 300;
		float panelPosX = Screen.width/2 - panelWidth/2;
		float panelPosY = Screen.height/2 - panelHeight/2;
		
		// Draw the box
		GUILayout.BeginArea(new Rect(panelPosX, panelPosY, panelWidth, panelHeight));
		GUILayout.Box ("Connector", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
		GUILayout.BeginVertical();
		GUILayout.BeginArea(new Rect(20, 25, panelWidth-40, panelHeight-100), GUI.skin.customStyles[0]);

		// Show server log inside
		logScrollPosition = GUILayout.BeginScrollView(logScrollPosition, false, false);
		
		foreach (string message in logMessages) {
			GUILayout.Label(message);
		}
		
		GUILayout.EndScrollView();
		GUILayout.EndArea ();		
		
		GUILayout.BeginArea(new Rect(20, panelHeight-70, panelWidth-40, 80));
		
		// Display client status
		GUIStyle centeredLabelStyle = new GUIStyle(GUI.skin.label);
		centeredLabelStyle.alignment = TextAnchor.MiddleCenter;
		
		GUILayout.Label("Client status: " + statusMessage, centeredLabelStyle);
		
		// Center button
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();

		if (!smartFox.IsConnected) {
			// Connect button
			if (GUILayout.Button("CONNECT")) {
				smartFox.Connect(serverName, serverPort);
			}
		}
		else {
			// Show disconnect button
			if (GUILayout.Button("DISCONNECT")) {
				smartFox.Disconnect();
			}
		}

		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		
		GUILayout.EndArea ();		
		GUILayout.EndVertical();
		GUILayout.EndArea ();
	}

	//----------------------------------------------------------
	// Handle connection response from server
	//----------------------------------------------------------
	public void OnConnection(BaseEvent evt) {
		bool success = (bool)evt.Params["success"];
		if (success) {
			statusMessage = "Connection successful!";

			// Do login
			smartFox.Send(new Sfs2X.Requests.LoginRequest("", "", "BasicExamples"));
		} else {
			statusMessage = "Can't connect to server!";
		}
	}

	public void OnConnectionLost(BaseEvent evt) {
		statusMessage = "Connection lost; reason: " + (string)evt.Params["reason"];
	}
	
	public void OnLogin(BaseEvent evt) {
		statusMessage = "Login successful";

		// Enable lag monitor
		smartFox.EnableLagMonitor(true);
	}
	
	public void OnLoginError(BaseEvent evt) {
		logMessages.Add("Login error: " + (string)evt.Params["errorMessage"]);
	}
	
	public void OnPingPong(BaseEvent evt) {
		statusMessage = "Login successful (lag: " + (int)evt.Params["lagValue"] + "ms)";
	}
	
	//----------------------------------------------------------
	// Show the log messages both in window as well as console
	//----------------------------------------------------------
	public void OnDebugMessage(BaseEvent evt) {
		string message = (string)evt.Params["message"];
		ShowLogMessage("DEBUG", message);
	}

	public void OnInfoMessage(BaseEvent evt) {
		string message = (string)evt.Params["message"];
		ShowLogMessage("INFO", message);
	}
	
	public void OnWarnMessage(BaseEvent evt) {
		string message = (string)evt.Params["message"];
		ShowLogMessage("WARN", message);
	}
	
	public void OnErrorMessage(BaseEvent evt) {
		string message = (string)evt.Params["message"];
		ShowLogMessage("ERROR", message);
	}

	private void ShowLogMessage(string level, string message) {
		logMessages.Add(message);
		
		Debug.Log("[SFS>" + level + "] " + message);
	}
	
	//----------------------------------------------------------
	// Disconnect from the socket when shutting down the game
	//----------------------------------------------------------
	public void OnApplicationQuit() {
		smartFox.Disconnect();
	}
}