using UnityEngine;
using UnityEngine.Networking;
using System.Security.Cryptography;
using System.Text;
using Unity.VisualScripting;
using TMPro;

public class NetworkPasswordManager : MonoBehaviour
{
    [SerializeField]
    private TMP_InputField passwordText;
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

    // public string GetHostIP(bool grabbingLocalMacineIP) //old version 
    public string GetHostIP()
    {
        // Logic to obtain the host's IP address (similar to previous example)
        string localIPAddress = "";
        // if (!grabbingLocalMachineIP)
        // {
            var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    localIPAddress = ip.ToString();
                    Debug.Log(localIPAddress);
                    break;
                }
            }
        // }
        // else
        // {
        //     localIPAddress = $"127.0.0.1";
        // }
        return localIPAddress;
    }

    public bool ValidatePassword(string password, string hostIP)
    {
        string expectedPassword = GeneratePasswordFromIP(hostIP);
        return password == expectedPassword;
    }

    public void RunPasswordGenerationAndSetTextValueToIt()
    {
        // Example of generating a password
        string hostIP = GetHostIP();
        string password = GeneratePasswordFromIP(hostIP);

        Debug.Log($"Grabbed HostIP: {hostIP}");
        Debug.Log($"Generated Password: {password}");


        // Validation
        if (ValidatePassword(password, hostIP))
        {
            Debug.Log("Password is valid. You can join the host.");
            passwordText.text = password;
        }
        else
        {
            Debug.Log("Invalid password. Cannot join the host.");
        }
    }
    
}
