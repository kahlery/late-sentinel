using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using System;

public class JoinOrHostOnStart : MonoBehaviour
{
    void Start()
    {
        NetworkManager.Singleton.OnClientDisconnectCallback += HandleDisconnect;
        NetworkManager.Singleton.StartClient();
    }

    private void HandleDisconnect(ulong obj)
    {
        NetworkManager.Singleton.OnClientDisconnectCallback -= HandleDisconnect;

        // If client disconnects, it might be because there was no server. So, start a server.
        NetworkManager.Singleton.StartServer();
    }

}

