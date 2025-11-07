using UnityEngine;
using TMPro;
using System.IO;
using System.Collections.Generic;
using System;

public class MMDeckSelectorInfo : MonoBehaviour
{
    private int[] indexMapping = new int[]{ 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 5000, 5000, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67, 68, 69, 70, 71, 72, 73, 74, 75, 76, 77, 78, 79, 80, 81, 82, 83, 84, 85, 86, 87, 88, 89, 90, 91, 92, 93, 94, 95, 0, 1, 0, 1, 2, 3};

    public TextMeshProUGUI DeckName;
    public string DeckPath;
    private GameObject CardDataManager;
    private GameObject EndGameMenu;
    void Start()
    {
        // quantity = 1;
        CardDataManager = GameObject.Find("CardDataManager");
        EndGameMenu = GameObject.Find("EndGameContainer");
        if(gameObject.name == "PersistentDeckPathHolder")
        {

            if (PlayerPrefs.HasKey("DeckPath"))
            {
                // PlayerPrefs.DeleteAll();
                // PlayerPrefs.Save();
                DeckPath = PlayerPrefs.GetString("DeckPath");
                string[] splitPath = DeckPath.Split('\\');
                DeckName.text = splitPath[splitPath.Length - 1].Replace(".txt", "");
                SelectThisDeck();

            }
            else
            {
                Debug.LogWarning("No deck path found. Please select a deck.");
            }
            EndGameMenu.SetActive(false); //only important for our persistent deck path holder
        }
    }

    public void SelectThisDeck()
    {
        //update our saved deck path
        if(PlayerPrefs.GetString("DeckPath") != DeckPath)
        {    
            PlayerPrefs.SetString("DeckPath", DeckPath);
            PlayerPrefs.Save();
        }
        List<int> CustomDeckIndices = new List<int>();
        // Create decklist to send to CardDataManager
        string[] cardinfo = File.ReadAllLines(DeckPath);
        // Set Main Deck cards first then leader and gate
        for (int j = 2; j < cardinfo.Length - 1; j++)
        {
            string[] card = cardinfo[j].Split("-"); ;
            int cardind = int.Parse(card[0]);
            int qty = int.Parse(card[1]);
            for (int i = 0; i < qty; i++)
            {
                // Convert Tyler's index to Coreys
                CustomDeckIndices.Add(indexMapping[cardind]);
            }
        }

        int leaderind = int.Parse(cardinfo[0]);
        CustomDeckIndices.Add(indexMapping[leaderind]);
        int gateind = int.Parse(cardinfo[1]);
        CustomDeckIndices.Add(indexMapping[gateind]);

        int[] tempArray = CustomDeckIndices.ToArray();

        CardDataManager.GetComponent<CardDataManager>().SetUpCustomDeck(tempArray);
        EndGameMenu.GetComponent<MainMenuDeckSelector>().SetDeckNameText(DeckName.text);
        

    }
 




}