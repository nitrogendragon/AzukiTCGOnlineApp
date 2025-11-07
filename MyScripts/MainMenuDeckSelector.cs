using UnityEngine;
using System.IO;
using TMPro;

public class MainMenuDeckSelector : MonoBehaviour
{
    public GameObject DeckSelectorPopUp;

    private bool ReadyToAddDecksToList;
    public Transform DeckSelectorContent;
    public GameObject DeckSelectorObject;
    private float timeup = 0f;

    public TextMeshProUGUI DeckNameText;
    public TextMeshProUGUI DeckNameTextMainMenu;

    // Update is called once per frame
    void Update()
    {
        if (ReadyToAddDecksToList)
        {
            if (timeup < 0.1f)
            {
                timeup += Time.deltaTime;
            }
            else
            {
                ReadyToAddDecksToList = false;
                AddDecksToSelectList();
                timeup = 0f;
            }
        }
    }

    public void CancelDeckLoad()
    {
        DeckSelectorPopUp.SetActive(false);
    }
    public void OpenDeckSelector()
    {
        DeckSelectorPopUp.SetActive(true);
        LoadDeckIG();
    }

    public void LoadDeckIG()
    {
        // Destroy any decks under the content to ensure we are loading a fresh list each time
        int child_count = DeckSelectorContent.transform.childCount;
        for (int i = 0; i < child_count; i++)
        {
            Destroy(DeckSelectorContent.transform.GetChild(i).gameObject);
        }
        ReadyToAddDecksToList = true;
    }

    public void AddDecksToSelectList()
    {
        string DeckListFilePath = Application.dataPath + "/DeckFiles";
        string[] Decks = Directory.GetFiles(DeckListFilePath, "*.txt");
        DeckSelectorPopUp.SetActive(true);

        foreach (string DeckPath in Decks)
        {
            // Read File and make sure it's valid
            string[] deckinfo = File.ReadAllLines(DeckPath);
            if (deckinfo[deckinfo.Length - 1] == "Valid")
            {
                //if valid add the deck
                string[] splitPath = DeckPath.Split('\\');
                string DeckName = splitPath[splitPath.Length - 1].Replace(".txt", "");

                GameObject newDeck = Instantiate(DeckSelectorObject, DeckSelectorContent);
                newDeck.GetComponent<MMDeckSelectorInfo>().DeckName.text = DeckName;
                newDeck.GetComponent<MMDeckSelectorInfo>().DeckPath = DeckPath;
                newDeck.name = DeckName;
            }
        }
    }

    public void SetDeckNameText(string DeckName)
    {
        DeckNameText.text = "Select Deck: Active Deck " + DeckName;
        DeckNameTextMainMenu.text = "Active Deck: " + DeckName;
        DeckSelectorPopUp.SetActive(false);
    }
}
