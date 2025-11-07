using System.IO;
using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using UnityEngine.SocialPlatforms;
using System.Collections.Generic;

public class ImageFolderLoader : MonoBehaviour
{
    public GameObject imagePrefab; // Assign your image prefab here
    //public string folderPath = "Assets/Images/StandardCardImages"; // Path to your images folder
    public Vector2 imageSize = new Vector2(240, 320); // Desired size for the images
    


    void Start()
    {
        // Debug.Log(CardInfo.card_info.GetLength(0));
        // Debug.Log(CardInfo.card_info.GetLength(1));
        LoadImagesFromFolder();
    }

    void LoadImagesFromFolder()
    {
        // Get all .jpg and .png files from the specified folder
        // string[] imageFiles = Directory.GetFiles(folderPath, "*.jpg");
        // List<string> imageFileList = new List<string>();
        for (int j = 0; j < CardInfo.card_info.GetLength(0); j++)
        {
            // imageFileList.Add(CardInfo.card_info[j,19]);
            byte[] fileData = File.ReadAllBytes(CardInfo.card_info[j, 19]);
            Texture2D texture = new Texture2D(2, 2);
            texture.LoadImage(fileData); // Automatically resizes the texture

            // Create a new sprite from the texture
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

            // Instantiate the image prefab and set the sprite
            GameObject newImage = Instantiate(imagePrefab, transform);
            newImage.GetComponent<Image>().sprite = sprite;
            newImage.GetComponent<card_index>().cardIndex = int.Parse(CardInfo.card_info[j, 0]);
            newImage.name = CardInfo.card_info[j, 2];
            //Debug.Log(newImage.GetComponent<card_index>().cardIndex);
        }

        //convert list to string array
        // string[] imageFiles = imageFileList.ToArray();

        // int i = 0;
        // foreach (var file in imageFiles)
        // {
        //     Debug.Log(file);
        //     // Load the image as a Texture2D
        //     byte[] fileData = File.ReadAllBytes(file);
        //     Texture2D texture = new Texture2D(2, 2);
        //     texture.LoadImage(fileData); // Automatically resizes the texture

        //     // Create a new sprite from the texture
        //     Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

        //     // Instantiate the image prefab and set the sprite
        //     GameObject newImage = Instantiate(imagePrefab, transform);
        //     newImage.GetComponent<Image>().sprite = sprite;
        //     newImage.name = "image" + i;
        //     i += 1;



        //     // Set the size of the image
        //     // RectTransform rectTransform = newImage.GetComponent<RectTransform>();
        //     // rectTransform.sizeDelta = imageSize; // Set the desired size
        // }
    }
}
