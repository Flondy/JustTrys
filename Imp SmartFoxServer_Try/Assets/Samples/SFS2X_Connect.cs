using UnityEngine;
using System.Collections;
using Sfs2X;
using Sfs2X.Core;
using Sfs2X.Requests;
using Sfs2X.Entities;

/// <summary>
/// SF s2 x_ connect.
/// </summary>

public class SFS2X_Connect : MonoBehaviour
{

    // Variables start_______________________________

    public string ServerIP = "127.0.0.1";
    public int ServerPort = 9933;
    public string ZoneName = "La Isla";
    public string UserName = "";
    public string RoomName = "Lobby";

    SmartFox sfs;

    // Variables end_________________________________


    // Use this for initialization
    void Start()
    {
        sfs = new SmartFox();
        sfs.ThreadSafeMode = true;
        sfs.AddEventListener(SFSEvent.CONNECTION, OnConnection);
        sfs.AddEventListener(SFSEvent.LOGIN, OnLogin);
        sfs.AddEventListener(SFSEvent.LOGIN_ERROR, OnLoginError);
        sfs.AddEventListener(SFSEvent.ROOM_JOIN, OnJoinRoom);
        sfs.AddEventListener(SFSEvent.ROOM_JOIN_ERROR, OnJoinRoomError);
        sfs.AddEventListener(SFSEvent.PUBLIC_MESSAGE, OnPublicMessage);
        sfs.Connect(ServerIP, ServerPort);
    }

    // OnLogin
    void OnLogin(BaseEvent e)
    {
        Debug.Log("Logged in: " + e.Params["user"]);
        sfs.Send(new JoinRoomRequest(RoomName));
    }

    void OnJoinRoom(BaseEvent e)
    {
        Debug.Log("Joined room: " + e.Params["room"]);
        sfs.Send(new PublicMessageRequest("Hello World!"));
    }

    void OnPublicMessage(BaseEvent e)
    {
        Room room = (Room)e.Params["room"];
        User sender = (User)e.Params["sender"];
        Debug.Log("[" + room.Name + "] " + sender.Name + ": " + e.Params["message"]);
    }

    void OnJoinRoomError(BaseEvent e)
    {
        Debug.Log("Join room error: (" + e.Params["errorCode"] + "): " + e.Params["errorMessage"]);
    }

    // OnLoginError
    void OnLoginError(BaseEvent e)
    {
        Debug.Log("Login error: (" + e.Params["errorCode"] + "): " + e.Params["errorMessage"]);
    }

    // OnConnection
    void OnConnection(BaseEvent e)
    {
        if ((bool)e.Params["success"])
        {
            Debug.Log("Successfully connected");
            sfs.Send(new LoginRequest(UserName, "", ZoneName));
        }
        else
        {
            Debug.Log("Connection failed");
        }
    }

    // Update is called once per frame
    void Update()
    {
        sfs.ProcessEvents();
    }

    // Application quit
    void OnApplicationQuit()
    {
        if (sfs.IsConnected)
            sfs.Disconnect();
    }
}
