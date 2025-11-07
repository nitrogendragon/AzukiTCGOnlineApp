using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using JetBrains.Annotations;
using System.Linq;
using System;
using System.IO;
using UnityEngine.PlayerLoop;
using UnityEditor;
using Unity.VisualScripting.AssemblyQualifiedNameParser;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
//using UnityEngine.UIElements;

public class SidePanel : MonoBehaviour
{
    public GameObject SelectLeaderButton;
    public GameObject SelectGateButton;
    public GameObject LeaderInfo;
    public Sprite Leader_Gate_Default;
    public GameObject GateInfo;
    private GameObject GridView;
    public TextMeshProUGUI LeaderName;
    public TextMeshProUGUI LeaderElement;
    public int leaderIndex;
    public TextMeshProUGUI gateName;
    public TextMeshProUGUI gateElement;
    public int gateIndex;
    public TextMeshProUGUI cardcount_text;
    public int md_count = 0;
    public GameObject WarningPanel;
    public TextMeshProUGUI InvalidText;
    public GameObject DeckNameInput;
    public GameObject SearchFilterText;
    public string PrevSearchText = "Search";

    public GameObject DeckGrid;
    public GameObject DeckCardSidePrefab;

    public GameObject DeckSavePopup;
    private bool DeckSaved;
    private float timeup = 0f;
    private bool DeckRemoved;
    public string DeckPath_ToLoad;

    private enum Filters
    {
        All,
        Leader,
        Gate,
        Usable
    }
    private int ActiveFilter = (int)Filters.All;
    public GameObject ElementDropDown;
    private bool elementfilterdropdown;
    public GameObject TypeDropDown;
    private bool typefilterdropdown;
    public GameObject SortDropDown;
    private bool Sorteddropdown;

    public GameObject DeleteDeckPopup;
    public UnityEngine.UI.Button YesDeleteDeck;
    public UnityEngine.UI.Button NoDeleteDeck;

// Deck Selector items
    public GameObject DeckSelectorObject;
    public Transform DeckSelectorContent;
    public GameObject DeckSelectorPopUp;
    public bool ReadyToAddDecksToList;


    void Start()
    {
        GridView = GameObject.Find("GridView");
        cardcount_text.text = md_count + " / 50";

        YesDeleteDeck.onClick.AddListener(ConfirmDeleteDeck);
        NoDeleteDeck.onClick.AddListener(CloseDeletePopUp);
    }

    void Update()
    {
        if (DeckSaved)
        {
            // Debug.Log(DeckSaved);
            if (timeup < 1.0f)
            {
                timeup += Time.deltaTime;
            }
            else
            {
                DeckSaved = false;
                DeckSavePopup.SetActive(false);
                timeup = 0f;
            }
        }
        if (DeckRemoved)
        {
            if (timeup < 0.1f)
            {
                timeup += Time.deltaTime;
            }
            else
            {
                DeckRemoved = false;
                LoadDeck(DeckPath_ToLoad);
                timeup = 0f;
            }
        }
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

        // Filter Management below
        if (SearchFilterText.GetComponent<TMP_InputField>().text != PrevSearchText |
            elementfilterdropdown | typefilterdropdown)
        {
            // Account for active filters
            switch (ActiveFilter)
            {
                case (int)Filters.All:
                    ShowAll();
                    // Debug.Log("Ran all filter");
                    break;
                case (int)Filters.Gate:
                    SelectGate();
                    // Debug.Log("Ran gate filter");
                    break;
                case (int)Filters.Leader:
                    SelectLeader();
                    // Debug.Log("Ran leader filter");
                    break;
                case (int)Filters.Usable:
                    ShowUsable();
                    // Debug.Log("Ran Usable filter");
                    break;
            }

            // Then apply search filter if it updated
            SearchFilter();
            PrevSearchText = SearchFilterText.GetComponent<TMP_InputField>().text;

            // Go thru other filters and flip their booleans
            ElementFilter();
            elementfilterdropdown = false;

            TypeFilter();
            typefilterdropdown = false;

        }
        
        // Sort last
        if (Sorteddropdown | elementfilterdropdown | typefilterdropdown)
        {
            SortCards();
            Sorteddropdown = false;
        }
    }

    public void Update_md_count(int change)
    {
        md_count += change;
        cardcount_text.text = md_count + " / 50";
        if (md_count > 50)
        {
            cardcount_text.color = new Color(255, 0, 0, 255);
        }
        else
        {
            cardcount_text.color = new Color(255, 255, 255, 255);
        }
    }
    public void ResetFilters()
    {
        if (!elementfilterdropdown & !typefilterdropdown &
            SearchFilterText.GetComponent<TMP_InputField>().text == PrevSearchText)
        {
            ElementDropDown.GetComponent<TMP_Dropdown>().value = 0;
            TypeDropDown.GetComponent<TMP_Dropdown>().value = 0;
            SearchFilterText.GetComponent<TMP_InputField>().text = "";
            SortDropDown.GetComponent<TMP_Dropdown>().value = 0;
        }

    }
    
    public void SelectLeader()
    {
        // SelectLeaderButton.SetActive(false);
        int num_children = GridView.transform.childCount;

        for (int j = 0; j < num_children; j++)
        {
            int card_ind = GridView.transform.GetChild(j).gameObject.GetComponent<card_index>().cardIndex;
            if (CardInfo.card_info[card_ind, 4] == "Leader")
            {
                if (gateElement.text != "")
                {
                    if (CardInfo.card_info[card_ind, 3] == gateElement.text)
                    {
                        GridView.transform.GetChild(j).gameObject.SetActive(true);
                    }
                    else
                    {
                        GridView.transform.GetChild(j).gameObject.SetActive(false);
                    }
                }
                else
                {
                    GridView.transform.GetChild(j).gameObject.SetActive(true);
                }

            }
            else
            {
                GridView.transform.GetChild(j).gameObject.SetActive(false);
            }
        }

        ActiveFilter = (int)Filters.Leader;
        ResetFilters();

    }
    public void SelectGate()
    {
        // SelectGateButton.SetActive(false);
        int num_children = GridView.transform.childCount;

        for (int j = 0; j < num_children; j++)
        {
            int card_ind = GridView.transform.GetChild(j).gameObject.GetComponent<card_index>().cardIndex;
            if (CardInfo.card_info[card_ind, 4] == "Gate")
            {
                if (LeaderElement.text != "")
                {
                    if (CardInfo.card_info[card_ind, 3] == LeaderElement.text)
                    {
                        GridView.transform.GetChild(j).gameObject.SetActive(true);
                    }
                    else
                    {
                        GridView.transform.GetChild(j).gameObject.SetActive(false);
                    }
                }
                else
                {
                    GridView.transform.GetChild(j).gameObject.SetActive(true);
                }

            }
            else
            {
                GridView.transform.GetChild(j).gameObject.SetActive(false);
            }
        }
        ActiveFilter = (int)Filters.Gate;
        ResetFilters();

    }
    public void ShowUsable()
    {
        // SelectGateButton.SetActive(false);
        int num_children = GridView.transform.childCount;
        List<string> usablecardtypes = new List<string> { "Weapon", "Entity", "Spell" };
        List<string> usableelements = new List<string> { LeaderElement.text, "Neutral" };

        for (int j = 0; j < num_children; j++)
        {
            int card_ind = GridView.transform.GetChild(j).gameObject.GetComponent<card_index>().cardIndex;
            if (usablecardtypes.Contains(CardInfo.card_info[card_ind, 4]))
            {
                if (LeaderElement.text != "")
                {
                    if (usableelements.Contains(CardInfo.card_info[card_ind, 3]))
                    {
                        GridView.transform.GetChild(j).gameObject.SetActive(true);
                    }
                    else
                    {
                        GridView.transform.GetChild(j).gameObject.SetActive(false);
                    }
                }
                else
                {
                    GridView.transform.GetChild(j).gameObject.SetActive(true);
                }

            }
            else
            {
                GridView.transform.GetChild(j).gameObject.SetActive(false);
            }
        }
        ActiveFilter = (int)Filters.Usable;
        ResetFilters();
    }

    public void ShowAll()
    {
        int num_children = GridView.transform.childCount;
        for (int j = 0; j < num_children; j++)
        {
            GridView.transform.GetChild(j).gameObject.SetActive(true);
        }
        ActiveFilter = (int)Filters.All;
        ResetFilters();
    }

    public void SearchFilter()
    {
        // Check Name and Ability text for search string
        int num_children = GridView.transform.childCount;
        for (int j = 0; j < num_children; j++)
        {
            if (GridView.transform.GetChild(j).gameObject.activeInHierarchy)
            {
                // Pull card index and get name and ability text in to a string
                int card_ind = GridView.transform.GetChild(j).gameObject.GetComponent<card_index>().cardIndex;
                string cardtext = CardInfo.card_info[card_ind, 2] + " " + //Name
                                  CardInfo.card_info[card_ind, 5] + " " + //Subtype1
                                  CardInfo.card_info[card_ind, 6] + " " + //Subtype2
                                  CardInfo.card_info[card_ind, 7] + " " + //Subtype3
                                  CardInfo.card_info[card_ind, 14] + " " + //Ability text 1-4
                                  CardInfo.card_info[card_ind, 15] + " " +
                                  CardInfo.card_info[card_ind, 16] + " " +
                                  CardInfo.card_info[card_ind, 17] + " ";
                // Check if string is present if not, hide the card
                if (!cardtext.Contains(SearchFilterText.GetComponent<TMP_InputField>().text, StringComparison.OrdinalIgnoreCase))
                {
                    GridView.transform.GetChild(j).gameObject.SetActive(false);
                }
            }
        }
    }
    public void ElementDropdownChanged()
    {
        elementfilterdropdown = true;
    }

    public void ElementFilter()
    {
        // Only need to filter if a specific element is selected
        int option = ElementDropDown.GetComponent<TMP_Dropdown>().value;
        if (ElementDropDown.GetComponent<TMP_Dropdown>().options[option].text != "All Elements")
        {
            int num_children = GridView.transform.childCount;
            for (int j = 0; j < num_children; j++)
            {
                if (GridView.transform.GetChild(j).gameObject.activeInHierarchy)
                {
                    // Pull card index and get name and ability text in to a string
                    int card_ind = GridView.transform.GetChild(j).gameObject.GetComponent<card_index>().cardIndex;
                    if (CardInfo.card_info[card_ind, 3] != ElementDropDown.GetComponent<TMP_Dropdown>().options[option].text)
                    {
                        GridView.transform.GetChild(j).gameObject.SetActive(false);
                    }
                }
            }
        }
    }

    public void TypeDropDownChanged()
    {
        typefilterdropdown = true;
    }

    public void TypeFilter()
    {
        // Only need to filter if a specific element is selected
        int option = TypeDropDown.GetComponent<TMP_Dropdown>().value;
        if (TypeDropDown.GetComponent<TMP_Dropdown>().options[option].text != "All Types")
        {
            int num_children = GridView.transform.childCount;
            for (int j = 0; j < num_children; j++)
            {
                if (GridView.transform.GetChild(j).gameObject.activeInHierarchy)
                {
                    // Pull card index and get name and ability text in to a string
                    int card_ind = GridView.transform.GetChild(j).gameObject.GetComponent<card_index>().cardIndex;
                    if (CardInfo.card_info[card_ind, 4] != TypeDropDown.GetComponent<TMP_Dropdown>().options[option].text)
                    {
                        GridView.transform.GetChild(j).gameObject.SetActive(false);
                    }
                }
            }
        }
    }

    public void SortChanged()
    {
        Sorteddropdown = true;
    }
    
    public void SortCards()
    {
        int num_children = GridView.transform.childCount;
        int option = SortDropDown.GetComponent<TMP_Dropdown>().value;
        switch (SortDropDown.GetComponent<TMP_Dropdown>().options[option].text)
        {
            case "Cost":
                // Sort by IKZ cost
                int[] numEachCost = new int[11];
                int[] costStartIndex = new int[12];
                // Iterate thru active cards and count number of each cost
                for (int j = 0; j < num_children; j++)
                {
                    if (GridView.transform.GetChild(j).gameObject.activeInHierarchy)
                    {
                        // Pull card index and cost
                        int card_ind = GridView.transform.GetChild(j).gameObject.GetComponent<card_index>().cardIndex;
                        int cardcost = int.Parse(CardInfo.card_info[card_ind, 1]);
                        numEachCost[cardcost] += 1;
                    }
                }
                // Determine start index for each cost
                int sumcards = 0;
                for (int i = 0; i < numEachCost.Length; i++)
                {
                    sumcards += numEachCost[i];
                    costStartIndex[i+1] = sumcards;
                }
                // Iterate back thru and assign new index
                // Move each cost(i) individually
                for (int i = 0; i < costStartIndex.Length; i++)
                    // Iterate thru all cards(j)
                    for (int j = 0+costStartIndex[i]; j < num_children; j++)
                    {
                        if (GridView.transform.GetChild(j).gameObject.activeInHierarchy)
                        {
                            // Pull card index and cost
                            int card_ind = GridView.transform.GetChild(j).gameObject.GetComponent<card_index>().cardIndex;
                            int cardcost = int.Parse(CardInfo.card_info[card_ind, 1]);
                            // Only sort cards of the cost(i) that we are iterating thru
                            if (cardcost == i)
                            {
                                GridView.transform.GetChild(j).gameObject.transform.SetSiblingIndex(costStartIndex[cardcost]);    
                            }
                            
                        }
                    }
                break;

            default:
                //Sort by the index
                // Index looking for (i)
                for (int i = 0; i < num_children; i++)
                {
                    for (int j = i; j < num_children; j++)
                    {
                        // Pull card index
                        int card_ind = GridView.transform.GetChild(j).gameObject.GetComponent<card_index>().cardIndex;
                        if (card_ind == i)
                        {
                            // Move desired index card to its spot and restart the loop for next index
                            GridView.transform.GetChild(j).gameObject.transform.SetSiblingIndex(card_ind);
                            break;
                        }
                    }
                }
                break;
        }
    }

    public void SetLeaderInfo(int index)
    {
        if (CheckValidCard(index))
        {
            LeaderName.text = CardInfo.card_info[index, 5];
            LeaderElement.text = CardInfo.card_info[index, 3];
            leaderIndex = index;
            WarningPanel.SetActive(false);

            // imageFileList.Add(Card Info.card_info[j,19]);
            byte[] fileData = File.ReadAllBytes(CardInfo.card_info[index, 19].Replace(".jpg", "_side.jpg"));
            Texture2D texture = new Texture2D(2, 2);
            texture.LoadImage(fileData); // Automatically resizes the texture

            // Create a new sprite from the texture
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

            LeaderInfo.GetComponent<Image>().sprite = sprite;
            LeaderInfo.GetComponent<Image>().color = new Color32(255, 255, 255, 225);
        }
        else
        {
            DispWarning("Leader element does not match the gate element! Please select a leader with a matching element or remove the currently selected gate.");
        }
        
    }
    public void DeleteLeaderInfo()
    {
        LeaderName.text = "";
        LeaderElement.text = "";
        leaderIndex = 0;
        LeaderInfo.GetComponent<Image>().sprite = Leader_Gate_Default;
        LeaderInfo.GetComponent<Image>().color = new Color32(38, 38, 38, 100);
    }

    public void SetGateInfo(int index)
    {
        if (CheckValidCard(index))
        {
            gateName.text = CardInfo.card_info[index, 2];
            gateElement.text = CardInfo.card_info[index, 3];
            gateIndex = index;
            WarningPanel.SetActive(false);

            // imageFileList.Add(Card Info.card_info[j,19]);
            byte[] fileData = File.ReadAllBytes(CardInfo.card_info[index, 19].Replace(".jpg", "_side.jpg"));
            Texture2D texture = new Texture2D(2, 2);
            texture.LoadImage(fileData); // Automatically resizes the texture

            // Create a new sprite from the texture
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));

            GateInfo.GetComponent<Image>().sprite = sprite;
            GateInfo.GetComponent<Image>().color = new Color32(255, 255, 255, 225);
        }
        else
        {
            DispWarning("Gate element does not match the leader element! Please select a gate with a matching element or remove the currently selected leader.");
        }
    }
    public void DeleteGateInfo()
    {
        gateName.text = "";
        gateElement.text = "";
        gateIndex = 0;
        GateInfo.GetComponent<Image>().sprite = Leader_Gate_Default;
        GateInfo.GetComponent<Image>().color = new Color32(38,38, 38, 100);
    }

    public void AckInvalid()
    {
        WarningPanel.SetActive(false);
    }
    public void DispWarning(string warntext)
    {
        WarningPanel.SetActive(true);
        InvalidText.text = warntext;
    }

    public void AddDeckCard(int card_ind, int qty = 1) 
    {
        if (CheckValidCard(card_ind))
        {
            // Check if card is already in list
            int child_count = DeckGrid.transform.childCount;
            int temp_ind = 0;
            bool card_already_present = false;
            for (int j = 0; j < child_count; j++)
            {
                // Pull DeckSideView index
                if (card_ind == DeckGrid.transform.GetChild(j).gameObject.GetComponent<DeckCardSideViewInfo>().cardIndex)
                {
                    card_already_present = true;
                    temp_ind = j;
                    break;
                }
            }
            if (!card_already_present)
            {
                GameObject new_deckcard = Instantiate(DeckCardSidePrefab, transform);
                new_deckcard.transform.SetParent(DeckGrid.transform);
                new_deckcard.GetComponent<DeckCardSideViewInfo>().CardName.text = CardInfo.card_info[card_ind, 2];
                // Build card info based on type
                new_deckcard.GetComponent<DeckCardSideViewInfo>().Card_info.text = "IKZ: " + CardInfo.card_info[card_ind, 1];
                new_deckcard.GetComponent<DeckCardSideViewInfo>().cardIndex = card_ind;
                new_deckcard.GetComponent<DeckCardSideViewInfo>().quantity = qty;
                new_deckcard.GetComponent<DeckCardSideViewInfo>().quantitytext.text = Convert.ToString(qty);
                new_deckcard.name = CardInfo.card_info[card_ind, 2] + "(deckbuilder)";
                Update_md_count(qty);

                byte[] fileData = File.ReadAllBytes(CardInfo.card_info[card_ind, 19]);
                Texture2D texture = new Texture2D(2, 2);
                texture.LoadImage(fileData); // Automatically resizes the texture

                // Create a new sprite from the texture
                Sprite sprite = Sprite.Create(texture, new Rect(texture.width * 0.2f, texture.height *0.6f, texture.width * 0.6f, texture.height*0.25f), new Vector2(0.5f, 0.75f));

                new_deckcard.GetComponent<Image>().sprite = sprite;
                new_deckcard.GetComponent<Image>().color = new Color32(255, 255, 255, 225);
            }
            else
            {
                DeckGrid.transform.GetChild(temp_ind).gameObject.GetComponent<DeckCardSideViewInfo>().IncQuantity();
            }

        }
        else
        {
            if (LeaderElement.text == "" & gateElement.text == "")
            {
                DispWarning("Please select a gate or leader before selecting main deck cards!");
            }
            else
            {
                DispWarning("Card element isn't compatible with your deck leader/gate!");    
            }
            
        }
        
        
    }


    private bool CheckValidCard(int card_ind)
    {
        // If card is gate or leader check against the gate or leader
        if (CardInfo.card_info[card_ind, 4] == "Leader")
        {
            if (gateElement.text == "")
            {
                return true;
            }
            else
            {
                return gateElement.text == CardInfo.card_info[card_ind, 3];
            }

        }
        else if (CardInfo.card_info[card_ind, 4] == "Gate")
        {
            if (LeaderElement.text == "")
            {
                return true;
            }
            else
            {
                return LeaderElement.text == CardInfo.card_info[card_ind, 3];
            }
        }
        else
        {
            // If main deck card check agaisnt gate or leader
            List<string> valid_element = new List<string> { LeaderElement.text, "Neutral", gateElement.text };
            if (LeaderElement.text == "" & gateElement.text == "")
            {
                return false;
            }
            else if (valid_element.Contains(CardInfo.card_info[card_ind, 3]))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public void SaveDeck()
    {
        // Save deck info to a unique txt file
        // Each deck will be in its own txt file under the deck folder
        string[] DeckInfo = { leaderIndex.ToString(), gateIndex.ToString() };
        int child_count = DeckGrid.transform.childCount;
        for (int j = 0; j < child_count; j++)
        {
            // Add each card as new entry in format 'index'-'quantity'
            string entry = DeckGrid.transform.GetChild(j).gameObject.GetComponent<DeckCardSideViewInfo>().cardIndex.ToString() +
                           "-" + DeckGrid.transform.GetChild(j).gameObject.GetComponent<DeckCardSideViewInfo>().quantity.ToString();

            DeckInfo = DeckInfo.Append(entry).ToArray();

        }

        // Add validity flag at end to know if deck can be used or not
        if (DeckInfo[0] != "0" & DeckInfo[1] != "0" & md_count == 50)
        {
            DeckInfo = DeckInfo.Append("Valid").ToArray();
        }
        else
        {
            DeckInfo = DeckInfo.Append("InValid").ToArray();
        }

        string DeckName = DeckNameInput.GetComponent<TMP_InputField>().text;
        string SavePath = Application.dataPath + "/DeckFiles/" + DeckName + ".txt";
        File.WriteAllLines(SavePath, DeckInfo);

        DeckSavePopup.SetActive(true);
        DeckSaved = true;

    }

    public void RemoveAllDeckCards()
    {
        int child_count = DeckGrid.transform.childCount;
        for (int i = 0; i < child_count; i++)
        {
            Destroy(DeckGrid.transform.GetChild(i).gameObject);
        }
        Update_md_count(-md_count);
    }
    public void DeleteDeckpopup()
    {
        DeleteDeckPopup.SetActive(true);
    }
    private void ConfirmDeleteDeck()
    {
        RemoveAllDeckCards();
        DeleteDeckPopup.SetActive(false);
    }
    private void CloseDeletePopUp()
    {
        DeleteDeckPopup.SetActive(false);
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
            string[] splitPath = DeckPath.Split('\\');
            string DeckName = splitPath[splitPath.Length - 1].Replace(".txt", "");
            // int currentDecksLoadedCount = DeckSelectorObject.transform.childCount;

            GameObject newDeck = Instantiate(DeckSelectorObject, DeckSelectorContent);
            newDeck.GetComponent<DeckSelectorInfo>().DeckName.text = DeckName;
            newDeck.GetComponent<DeckSelectorInfo>().DeckPath = DeckPath;
            newDeck.name = DeckName;
        }
    }
    public void LoadSelectedDeck(string DeckPath)
    {
        // Remove any selected cards, then set the boolean to start a short wait before loading the new deck
        // Ensures all cards removed before adding new ones
        DeleteLeaderInfo();
        DeleteGateInfo();
        RemoveAllDeckCards();
        DeckRemoved = true;
        DeckPath_ToLoad = DeckPath;
    }
    public void CancelDeckLoad()
    {
        DeckSelectorPopUp.SetActive(false);
    }
    public void LoadDeck(string DeckPath_ToLoad)
    {
        if (DeckPath_ToLoad == "")
        {
            //Do Nothing
        }
        else
        {
            string[] cardinfo = File.ReadAllLines(DeckPath_ToLoad);
            string warnings = "";
            int leaderind = int.Parse(cardinfo[0]);
            int gateind = int.Parse(cardinfo[1]);

            if (CardInfo.card_info[leaderind, 4] == "Leader")
            {
                SetLeaderInfo(leaderind);
            }
            else
            {
                warnings += "Invalid Leader<br>";
            }
            if (CardInfo.card_info[gateind, 4] == "Gate")
            {
                if (CheckValidCard(gateind))
                {
                    SetGateInfo(gateind);
                }
                else
                {
                    warnings += "Gate Element wrong <br>";
                }

            }
            else
            {
                warnings += "Invalid Gate<br>";
            }
            // Add all cards (assumes they are valid)
            for (int j = 2; j < cardinfo.Length - 1; j++)
            {
                string[] card = cardinfo[j].Split("-"); ;
                int cardind = int.Parse(card[0]);
                int qty = int.Parse(card[1]);
                AddDeckCard(cardind, qty);
            }
            // Set deck name
            string[] path_split = DeckPath_ToLoad.Split(new char[] { '\\', '.' });
            DeckNameInput.GetComponent<TMP_InputField>().text = path_split[path_split.Length - 2];
        }
        // Hide the Deck Selector
        DeckSelectorPopUp.SetActive(false);

    }
    
    public void MainMenu()
    {
        SceneManager.LoadScene("SampleScene");
    }
}