using Unity.Netcode;
using UnityEngine;

public class MyNetworkManager : NetworkManager
{
    public static MyNetworkManager Instance { get; private set; }

    private void Awake()
    {
        // Check if there is already an instance of this manager
        if (Instance != null && Instance != this)
        {
            // Destroy this instance if there is already one
            Destroy(gameObject);
            return;
        }

        // Assign this instance
        Instance = this;

        // Optional: Make sure the NetworkManager persists across scenes
        DontDestroyOnLoad(gameObject);
    }

    
}
