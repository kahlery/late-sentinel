using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

// singleton class
public class Connection : MonoBehaviourPunCallbacks
{
    public static Connection Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Keep this object alive throughout the game
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Start()
    {
        Debug.Log("Connecting to server...");

        // Connect to the Photon server using the settings saved in PhotonServerSettings (a .asset file in this project)
        PhotonNetwork.ConnectUsingSettings();
        PhotonNetwork.NickName = "Player" + Random.Range(0, 1000);
    }

    #region Server Callbacks ==================================================================================

    // This method is called when the client is connected to the Photon server
    public override void OnConnectedToMaster()
    {
        Debug.Log("Connected to master server.");
        Debug.Log(PhotonNetwork.LocalPlayer.NickName);

        // Join the default lobby
        PhotonNetwork.JoinLobby();
    }

    // This method is called when the client is disconnected from the Photon server
    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.Log("Disconnected from server for reason " + cause.ToString());
    }

    #endregion Server Callbacks ===============================================================================

    #region Room Callbacks ====================================================================================

    public override void OnJoinedLobby()
    {
        Debug.Log("Joined lobby.");

        // Join a random room or create one if none exists
        JoinRandomOrCreateRoom();
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        Debug.Log("Received room list update.");

        foreach (RoomInfo room in roomList)
        {
            Debug.Log("Room Name: " + room.Name + " | Players: " + room.PlayerCount + "/" + room.MaxPlayers);
        }
    }

    public void JoinRandomOrCreateRoom()
    {
        // set room options
        RoomOptions roomOptions = new()
        {
            MaxPlayers = 2
        };

        // Join a random room or create one if none exists
        PhotonNetwork.JoinRandomOrCreateRoom(roomOptions: roomOptions);

        Debug.Log("Joining random room...");
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("Joined room " + PhotonNetwork.CurrentRoom.Name);

        // Call the UI update method when connected and joined
        WaitingForOpponentDialog waitingDialog = FindObjectOfType<WaitingForOpponentDialog>();
        if (waitingDialog != null)
        {
            waitingDialog.OnConnectedAndJoined();
        }
    }

    public int GetPlayerCount()
    {
        if (PhotonNetwork.CurrentRoom == null)
        {
            return -1;
        }

        return PhotonNetwork.CurrentRoom.PlayerCount;
    }

    // This method is called from the WaitingForOpponentDialog script to check if there are 2 players in the room
    public bool IsThereAnOpponent()
    {
        return PhotonNetwork.CurrentRoom != null && PhotonNetwork.CurrentRoom.PlayerCount == 2;
    }

    public string GetRoomName()
    {
        return PhotonNetwork.CurrentRoom.Name;
    }

    public bool IsHost()
    {
        return PhotonNetwork.IsMasterClient;
    }

    #endregion Room Callbacks =================================================================================

    #region Player Callbacks ==================================================================================

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log("Player " + newPlayer.NickName + " joined room " + PhotonNetwork.CurrentRoom.Name);
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        Debug.Log("Player " + otherPlayer.NickName + " left room " + PhotonNetwork.CurrentRoom.Name);
    }

    #endregion Player Callbacks ===============================================================================

    public GameObject InstantiateAnObject(string prefabName, Vector3 position, Quaternion rotation)
    {
        return PhotonNetwork.Instantiate(prefabName, position, rotation);
    }

    public bool IsMine(GameObject gameObject)
    {
        return gameObject.GetPhotonView().IsMine;
    }

    public void Disconnect()
    {
        PhotonNetwork.Disconnect();
    }


}
