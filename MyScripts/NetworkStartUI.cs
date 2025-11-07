using UnityEngine;
using Unity.Netcode;
using System.Threading.Tasks;
using System.Net.Sockets;
using System.Threading;
using System;
using System.Collections;
using System.Net;
using TMPro;
using Unity.Netcode.Transports.UTP;
using System.Security.Cryptography;


using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Authentication;
using Unity.Services.Relay.Models;




using System.Text;



public class NetworkStartUI : MonoBehaviour
{
    private UIManager uiManager;
    private NetworkPasswordManager nwpm;
    private ClientManager clientManager;
    private UnityTransport transport;
    [SerializeField]
    private TextMeshProUGUI RoomIdText;
    [SerializeField]
    private TMP_InputField GeneratedExternalIPPasswordHolder;
    WWW externalIP;
    string externalIPString;
    
    private bool showNoHostMessage = false;
    private bool hideStartUpUI = false;
    // Find the UIManager and call the function to show the Play Card button
    async void Start()
    {
        uiManager = FindAnyObjectByType<UIManager>();
        nwpm = gameObject.GetComponent<NetworkPasswordManager>();
        clientManager = gameObject.GetComponent<ClientManager>();
        transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        // StartCoroutine(WaitToDecode());//not trying to do external ip connections rn

        await UnityServices.InitializeAsync();
        try
        {
            AuthenticationService.Instance.SignOut();
            Debug.Log("we successfully signed out?");
            // Optionally clear user data here
        }
        catch (Exception ex)
        {
        // Handle the error (e.g., log it or show a message)
            Debug.Log(ex.Message + "\n We couldn't sign out likely because we weren't signed in to begin with");
        }
        await AuthenticationService.Instance.SignInAnonymouslyAsync();
        Debug.Log("Unity Services Initialized");


    }

    async void CreateRelay()
    {
        Allocation allocation = await RelayService.Instance.CreateAllocationAsync(2);
        string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        GeneratedExternalIPPasswordHolder.text = "Code: " + joinCode;
        // var relayServerData = new RelayServerData(allocation, "dtls");
        
        var relayServerData = AllocationUtils.ToRelayServerData(allocation, "dtls");
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);

        NetworkManager.Singleton.StartHost();
    }

    async void JoinRelay()
    {
        var joinAllocation = await RelayService.Instance.JoinAllocationAsync(GeneratedExternalIPPasswordHolder.text);
        var relayServerData = AllocationUtils.ToRelayServerData(joinAllocation, "dtls");
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);

        NetworkManager.Singleton.StartClient();

    }
    
    public void SetHideButtons(bool newBool)
    {
        hideStartUpUI = newBool;
    }

    // private IEnumerator WaitToDecode()
    // {
    //     StartCoroutine(GrabExternalIp());
    //     yield return new WaitForSeconds(2f);
    //     Debug.Log(externalIP.text + "Is the external ip that we grabbed");
    //     string GeneratedPassword = GeneratePasswordFromExternalIP(externalIP.text);
    //     // yield return new WaitForSeconds(1f);
    //     Debug.Log(GeneratedPassword + "is the Generated Password from the external ip");
    //     // GeneratedExternalIPPasswordHolder.text = GeneratedPassword;
    //     // string decodedExternalIp = DecodePasswordToIP(GeneratedPassword);
    //     // yield return new WaitForSeconds(1f);
    //     // Debug.Log(decodedExternalIp + "is the decoded external ip");
    // }

    void OnGUI()
    {
        float w = Screen.width / 5f, h = Screen.width / 25f;
        float x = (Screen.width / 2) - (w / 2);
        // float x2 = (Screen.width / 2) - (w / 2);
        float y1 = (Screen.height / 2) - (h / 2) - (Screen.height / 10) - h * 1.2f;
        float y2 = (Screen.height / 2) - (h / 2) - (Screen.height / 10) + h * 1.2f;
        float y3 = (Screen.height / 2) - (h / 2) - (Screen.height / 10);
        float y4 = (Screen.height / 2) - (h / 2) - (Screen.height / 10) + h * 2.4f;
        float y5 = (Screen.height / 2) - (h / 2) - (Screen.height / 10) + h * 1.6f;
        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 20; // Change font size
        buttonStyle.fontStyle = FontStyle.Bold; // Make text bold

        //make sure we have an active network manager and then that we are not a client or server
        if (NetworkManager.Singleton && hideStartUpUI == false)
        {
            if (GUI.Button(new Rect(x, y1, w, h), "Host Local", buttonStyle))
            {
                ushort port = SetRoomidViaPortSetting() != 0 ? (ushort)SetRoomidViaPortSetting() : (ushort)7777;
                transport.SetConnectionData(nwpm.GetHostIP(), port);
                NetworkManager.Singleton.StartHost();
                Debug.Log("We pressed the Host Button and the state of the host is as such " + NetworkManager.Singleton.IsHost);
                if (uiManager != null)
                {
                    RotateCamera(90, 0, 0); // rotate camera to properly orientate for player2
                    uiManager.OnJoinedAsHostOrClient(true);
                    hideStartUpUI = true;//the host immediately does not need to see the startupui
                    nwpm.RunPasswordGenerationAndSetTextValueToIt(); //for now we are testing on local machine ip, eventually we will not do this
                }
                else
                {
                    Debug.LogError("UIManager not found in the scene.");
                }
            }
            if (GUI.Button(new Rect(x, y2, w, h), "Host Online", buttonStyle))
            {
                //external ip attempted implementation
                // ushort port = SetRoomidViaPortSetting() != 0 ? (ushort)SetRoomidViaPortSetting() : (ushort)7777;
                // Debug.Log(externalIP.text + " is the external ip we are about to try running through");
                // // transport.SetConnectionData(externalIP.text, port);
                // transport.SetConnectionData(nwpm.GetHostIP(), port);//same thing we dont run through the external ip
                // NetworkManager.Singleton.StartHost();
                //relay attempted implementation
                CreateRelay();
                Debug.Log("We pressed the Host Button and the state of the host is as such " + NetworkManager.Singleton.IsHost);
                if (uiManager != null)
                {
                    RotateCamera(90, 0, 0); // rotate camera to properly orientate for player2
                    uiManager.OnJoinedAsHostOrClient(true);
                    hideStartUpUI = true;//the host immediately does not need to see the startupui
                    // nwpm.RunPasswordGenerationAndSetTextValueToIt(); //for now we are testing on local machine ip, eventually we will not do this
                }
                else
                {
                    Debug.LogError("UIManager not found in the scene.");
                }
            }
            // if (GUI.Button(new Rect(x, y3, w, h), "End Hosting"))
            // {
            //     Unjoin();
            // }

            if (GUI.Button(new Rect(x, y3, w, h), "Join as Local Client", buttonStyle))
            {

                // CheckHostAvailability();

                if (JoinHost(true))
                {
                    StartCoroutine(WaitForPeriodThenCheckConnection());
                }
            }
            if (GUI.Button(new Rect(x, y4, w, h), "Join as Online Client", buttonStyle))
            {

                // CheckHostAvailability();

                JoinRelay(); 
                StartCoroutine(WaitForPeriodThenCheckConnection());
                
            }
            if (showNoHostMessage)
            {
                if (GUI.Button(new Rect((Screen.width - w * 3) / 2, (Screen.height - h * 3) / 2, w * 3, h * 3), "Failed To Find a Match!"))
                {
                    showNoHostMessage = false;
                    try
                    {
                        AuthenticationService.Instance.SignOut();
                        Debug.Log("we successfully signed out?");
                        // Optionally clear user data here
                    }
                    catch
                    {
                        Debug.Log("couldn't unjoin relay so probably wasn't connected anyways");
                    }
                }
            }


        }
    }
    
   
   
    
    private IEnumerator WaitForPeriodThenCheckConnection()
    {
        int runThroughs = 0;
        while (runThroughs < 30)
        {
            runThroughs += 1;
            yield return new WaitForSeconds(.15f);
            if (NetworkManager.Singleton && NetworkManager.Singleton.ConnectedClients.Count == 2)
            {
                hideStartUpUI = true;
                Debug.Log("We have two players");
                if (uiManager != null)
                {
                    RotateCamera(90, 180, 0); // Rotate camera to properly orient for player2
                    uiManager.OnJoinedAsHostOrClient(false); // Call the function to show the button
                    uiManager.WaitingForPlayerObject.SetActive(false);//just in case our other call is ahead of us
                }
                else
                {
                    Debug.LogError("UIManager not found in the scene.");
                }
                yield break;
            }
            
        }
        Unjoin(); //if we fail to join in the loop in time we will stop trying
    }

        // Now that the client is connected, check the number of connected clients
        
    

    
    private bool JoinHost(bool isLocalConnectionAttempt)
    {
        if (isLocalConnectionAttempt)
        {
            return clientManager.TryJoinHost(SetRoomidViaPortSetting());
        }
        else//online through external ip address
        {
            return false;
            // return JoinRelay()
            // return clientManager.TryJoinOnlineHost(SetRoomidViaPortSetting());
        }
        // NetworkManager.Singleton.StartClient();
    }

    public void Unjoin()
    {
        NetworkManager.Singleton.Shutdown();//end it all XD
        try
        {
            AuthenticationService.Instance.SignOut();
            Debug.Log("we successfully signed out?");
            // Optionally clear user data here
        }
        catch
        {
            Debug.Log("couldn't unjoin relay so probably wasn't connected anyways");
        }
        ShowNoHostMessage();
    }

    private ulong SetRoomidViaPortSetting()
    {
        string numberString = "";
        foreach (char c in RoomIdText.text)
        {
            if (char.IsDigit(c))
            {
                numberString += c;
            }
            else break;
        }
        if (ulong.TryParse(numberString, out ulong result))
        {
            return result;
        }
        else return 0;
    }



    // IEnumerator GrabExternalIp()
    // {
    //     WWW www = new WWW("https://api.ipify.org"); // Use a reliable service
    //     yield return www;
    //     if (string.IsNullOrEmpty(www.error))
    //     {
    //         Debug.Log("External IP Address: " + www.text);
    //         externalIP = www;
    //         externalIPString = "192.168.1.128";
    //     }
    //     else
    //     {
    //         Debug.LogError("Error retrieving IP: " + www.error);
    //     }
    // }


    // private static string GeneratePasswordFromExternalIP(string externalIP)
    // {
    //     // Convert the IP address to an array of bytes
    //     IPAddress ip = IPAddress.Parse(externalIP);
    //     byte[] bytes = ip.GetAddressBytes();

    //     // Convert bytes to a base64 string
    //     string password = Convert.ToBase64String(bytes);

    //     // Optionally, you can trim or modify this string if you need a specific length
    //     return password.Replace("=", "").Trim(); // Remove padding and trim spaces
    // }
    // private static string DecodePasswordToExternalIP(string password)
    // {
    //     // Convert the base64 string back to bytes
    //     byte[] bytes = Convert.FromBase64String(password + "=="); // Add padding
        
    //     // Convert bytes back to an IP address
    //     IPAddress ip = new IPAddress(bytes);
    //     Debug.Log("The external ip address is " + ip.ToString());
    //     return ip.ToString();
    // }


//     public static string GenerateRandomPassword(int length)
//     {
//         const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
//         char[] res = new char[length];
//         using (var rng = new RNGCryptoServiceProvider())
//         {
//             byte[] uintBuffer = new byte[4];
//             for (int i = 0; i < length; i++)
//             {
//                 rng.GetBytes(uintBuffer);
//                 var index = BitConverter.ToUInt32(uintBuffer, 0) % (uint)validChars.Length;
//                 res[i] = validChars[(int)index];
//             }
//         }
//         return new string(res);
//     }
//     public static bool VerifyPassword(string inputPassword, string storedPasswordHash)
// {
//     using (var hmac = new HMACSHA256())
//     {
//         var inputHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(inputPassword));
//         return Convert.ToBase64String(inputHash) == storedPasswordHash;
//     }
// }

    

    //function that sets our bool for showing our show no host available message and starts a coroutine to update this bool after a period of time so the message will be hidden
    private void ShowNoHostMessage()
    {
        showNoHostMessage = true;
        StartCoroutine(HideNoHostMessage(3f));
    }
    //after x seconds we set bool to false so that our no host available msg will be hidden
    private System.Collections.IEnumerator HideNoHostMessage(float delay)
    {
        yield return new WaitForSeconds(delay); // Wait for 3 seconds
        showNoHostMessage = false; // Hide the message
    }
    
    void RotateCamera(float x, float y, float z)
    {
        // Find the main camera
        Camera mainCamera = Camera.main;

        if (mainCamera != null)
        {
            // Rotate the camera 180 degrees around the Y-axis
            mainCamera.transform.Rotate(x,y,z);
        }
        else
        {
            Debug.LogError("Main camera not found!");
        }
    }
}

