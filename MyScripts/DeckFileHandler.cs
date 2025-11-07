using System;
using System.IO;
using UnityEngine;

public class DeckFileHandler
{
    // string targetDeckPath = ""
    public static void CheckForTxtFiles(string folderPath)
    {
        // Ensure the directory exists
        if (Directory.Exists(folderPath))
        {
            // Get all .txt files in the directory
            string[] txtFiles = Directory.GetFiles(folderPath, "*.txt");

            // Check if any files were found
            if (txtFiles.Length > 0)
            {
                Console.WriteLine("Found .txt files:");
                foreach (var file in txtFiles)
                {
                    Console.WriteLine(Path.GetFileName(file)); // Print the file name
                }
            }
            else
            {
                Console.WriteLine("No .txt files found.");
            }
        }
        else
        {
            Console.WriteLine("Specified directory does not exist.");
        }
    }

    // Example usage
    public static void Main(string[] args)
    {
        string folderPath = @"C:\Your\Folder\Path"; // Change to your directory path
        CheckForTxtFiles(folderPath);
    }
}

