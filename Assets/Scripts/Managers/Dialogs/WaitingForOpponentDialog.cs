using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WaitingForOpponentDialog : MonoBehaviour
{
    [SerializeField] private GameObject timerText, roomNameText;
    [SerializeField] private GameObject waitingForOpponentDialogPanel;

    private bool connectedAndJoined = false; // To track if connected and joined

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Timer(60));
    }

    public void OnCancelButtonClicked()
    {
        SceneManager.LoadScene("MainMenuScene");

        Connection.Instance.Disconnect();
    }

    private IEnumerator Timer(int duration)
    {
        Debug.Log("Waiting for opponents...");

        while (duration > 0)
        {
            timerText.GetComponent<TMPro.TextMeshProUGUI>().text = duration.ToString();
            yield return new WaitForSeconds(1);
            duration--;

            // Check if connected and joined
            if (connectedAndJoined && Connection.Instance.IsThereAnOpponent())
            {
                // log the player count
                Debug.Log("Player count: " + Connection.Instance.GetPlayerCount().ToString());
                Debug.Log("Two players in the room. Starting the game...");

                StartGame();
                yield break; // Exit the coroutine
            }
        }

        Debug.Log("Timer expired. Returning to main menu.");
        SceneManager.LoadScene("MainMenuScene");
    }

    private GameObject _player;
    private GameObject _spawnPoint;
    private Vector3 _spawnPointPosition;
    private Quaternion _spawnPointRotation;
    private void StartGame()
    {
        // start the game
        Debug.Log("Starting the game...");

        // instantiate the player according to the host/client host is 0, client is 1
        if (Connection.Instance.IsHost())
        {
            _spawnPoint = GameObject.Find("SpawnPoint0");
            _spawnPointRotation = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            _spawnPoint = GameObject.Find("SpawnPoint1");
            _spawnPointRotation = Quaternion.Euler(0, 0, 0);
        }

        _spawnPointPosition = _spawnPoint.transform.localPosition;
        _player = Connection.Instance.InstantiateAnObject("Prefabs/Player", _spawnPointPosition, _spawnPointRotation);

        // set active false to the waiting dialog
        waitingForOpponentDialogPanel.SetActive(false);

        // set sided properties
        SetSidedProperties();
    }

    // This method is called when the client is connected to the Photon server and joined a room
    public void OnConnectedAndJoined()
    {
        connectedAndJoined = true;

        // Set room name text
        roomNameText.GetComponent<TMPro.TextMeshProUGUI>().text = "Room ID: " + Connection.Instance.GetRoomName();
    }

    public static bool IsHost = false;
    private void SetSidedProperties()
    {
        // find the player side
        string side = Connection.Instance.IsHost() ? "0" : "1";

        IsHost = Connection.Instance.IsHost();

        // set the player name
        _player.name = "Player" + side;

        // set active false other player's camera
        GameObject.Find("Camera" + (Connection.Instance.IsHost() ? "1" : "0")).SetActive(false);

    }

}
