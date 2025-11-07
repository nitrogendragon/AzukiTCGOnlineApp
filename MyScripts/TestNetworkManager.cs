using UnityEngine;
using Unity.Netcode;

public class TestNetworkManager : MonoBehaviour
{
    public GameObject playerPrefab; // Assign your player prefab in the inspector

    private void Start()
    {
        // Start the host or client based on your logic
        if (IsHost())
        {
            StartHost();
        }
        else
        {
            StartClient();
        }
    }

    private bool IsHost()
    {
        // Logic to determine if this instance should be a host
        return true; // Change this based on your game logic
    }

    private void StartHost()
    {
        NetworkManager.Singleton.StartHost();
        Debug.Log("Host started");
    }

    private void StartClient()
    {
        NetworkManager.Singleton.StartClient();
        Debug.Log("Client started");
    }

    private void OnEnable()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        // Instantiate the player object for the newly connected client
        GameObject playerObject = Instantiate(playerPrefab);
        playerObject.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);
        Debug.Log($"Player instantiated for client {clientId}");
    }
}



