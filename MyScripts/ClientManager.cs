using System.Security.Cryptography;
using System.Text;
using Unity.Netcode;
using UnityEngine.Networking;
using UnityEngine;
using Unity.Netcode.Transports.UTP;
using UnityEngine.UI;
using TMPro;
using System.Net;
using System.Text.RegularExpressions;

public class ClientManager : MonoBehaviour
{
    ushort port = 7777;//default port though it doesn't guarantee connection
    private string passwordInput; // Assume this is obtained from the user input
    public TextMeshProUGUI passwordInputFieldText;
    public TextMeshProUGUI RoomIdInputFieldText;
    public bool TryJoinHost(ulong roomid)
    {
        //get the port or roomid
        port = roomid != 0 ? (ushort)roomid : (ushort)7777;
        // Retrieve the password from the input field
        passwordInput = passwordInputFieldText.text;
        Debug.Log("Password submitted: " + passwordInput);
        string expectedHostIP;//holder
        if (passwordInput.Contains("."))
        {
            string modifiedString = passwordInput.Remove(passwordInput.Length - 1);
            expectedHostIP = modifiedString;
        }
        else
        {
            expectedHostIP = RetrieveIPFromPassword(passwordInput);
        }
        Debug.Log(expectedHostIP);
        if (expectedHostIP != null)
        {
            Debug.Log($"Attempting to join host at IP: {expectedHostIP}");
            UnityTransport unityTransport = NetworkManager.Singleton.GetComponent<UnityTransport>();

            unityTransport.SetConnectionData(expectedHostIP, port);
            // NetworkManager.Singleton. = expectedHostIP; // Set the IP address
            NetworkManager.Singleton.StartClient(); // Connect using the IP address
            return true;
        }
        else
        {
            Debug.Log("Invalid password. Cannot connect to host.");
            return false;
        }
    }


    public bool TryJoinOnlineHost(ulong roomid)//basically the same as our other function but we will pass external ip through here
    {
        //get the port or roomid
        port = roomid != 0 ? (ushort)roomid : (ushort)7777;
        // Retrieve the password from the input field
        passwordInput = passwordInputFieldText.text;
        Debug.Log("Password submitted: " + passwordInput);
        string expectedHostIP = DecodePasswordToExternalIP(passwordInput);
        Debug.Log(expectedHostIP);
        if (expectedHostIP != null)
        {
            Debug.Log($"Attempting to join host at IP: {expectedHostIP}");
            UnityTransport unityTransport = NetworkManager.Singleton.GetComponent<UnityTransport>();

            unityTransport.SetConnectionData(expectedHostIP, port);
            // NetworkManager.Singleton. = expectedHostIP; // Set the IP address
            NetworkManager.Singleton.StartClient(); // Connect using the IP address
            return true;
        }
        else
        {
            Debug.Log("Invalid password. Cannot connect to host.");
            return false;
        }
    }

    private static string CleanBase64String(string base64String)
    {
        // Remove any illegal characters (non-Base64)
        string cleanedString = Regex.Replace(base64String, @"[^A-Za-z0-9+/=]", string.Empty);

        // Adjust padding if the string length is not a multiple of 4
        int paddingCount = cleanedString.Length % 4;
        if (paddingCount > 0)
        {
            // Add padding characters '=' as necessary
            cleanedString += new string('=', 4 - paddingCount);
        }

        return cleanedString;
    }

    private static string DecodePasswordToExternalIP(string password)
    {
        string cleanedPassword = CleanBase64String(password);
        // Convert the base64 string back to bytes
        byte[] bytes = System.Convert.FromBase64String(cleanedPassword);
        // byte[] bytes = System.Convert.FromBase64String(cleanedPassword + "=="); // Add padding
        
        // Convert bytes back to an IP address
        IPAddress ip = new IPAddress(bytes);
        Debug.Log("The external ip address is " + ip.ToString());
        return ip.ToString();
    }


    private string RetrieveIPFromPassword(string password)
    {
        //setup string placeholders
        string targetHostIP;
        string testPassword;
        // Assuming all hosts use the same hashing algorithm
        // Here you would need to loop through potential addresses

        for (int i = 1; i <= 500; i++)
        {
            targetHostIP = $"192.168.1.{i}"; // Modify this range based on your network
            testPassword = GeneratePasswordFromIP(targetHostIP);
            //go trhough character by character and make sure they aren't different or that the value is a letter or number
            for (int y = 0; y < testPassword.Length; y++)
            {
                if (password.Length != testPassword.Length && password.Length - 1 != testPassword.Length)
                {
                    Debug.Log(password.Length + " is the password length and the testpassword length is " + testPassword.Length);
                    return null;
                }
                char char1 = y < password.Length ? password[y] : ' ';
                char char2 = y < testPassword.Length ? testPassword[y] : ' ';

                if (char1 != char2)
                {
                    Debug.Log($"Character at index {i}: String1: '{char1}' (Code: {(int)char1}), String2: '{char2}' (Code: {(int)char2})");

                    break;
                }
                else if (y == testPassword.Length - 1)
                {
                    Debug.Log(password.Length + " is the password length and the testpassword length is " + testPassword.Length);
                    return targetHostIP;

                }
            }
        }
        //handle local testing environment
        // targetHostIP = $"127.0.0.1"; // local ip
        //handle testing direct through router
        targetHostIP = $"207.191.196.222";//public ip
        testPassword = GeneratePasswordFromIP(targetHostIP);
        Debug.Log(password + " is the password we passed through the function");
        Debug.Log(testPassword + "is the test password for local machine");
        // Compare the strings character by character
        for (int i = 0; i < testPassword.Length; i++)
        {
            if (password.Length != testPassword.Length && password.Length - 1 != testPassword.Length)
            {
                return null;
            }
            char char1 = i < password.Length ? password[i] : ' ';
            char char2 = i < testPassword.Length ? testPassword[i] : ' ';

            if (char1 != char2)
            {
                Debug.Log($"Character at index {i}: String1: '{char1}' (Code: {(int)char1}), String2: '{char2}' (Code: {(int)char2})");
                return null;//if we get this far we should return null

            }
        }
        return targetHostIP;
        
        
    }
    //same algorithm as networkpasswordManager so we can verify the ip correctly
    public string GeneratePasswordFromIP(string ipAddress)
    {
        // Hash the IP address to generate a password
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(ipAddress));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2")); // Convert to hex
            }
            return builder.ToString();
        }
    }

   
    
    
    

}
