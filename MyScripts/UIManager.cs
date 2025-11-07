using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class UIManager : NetworkBehaviour
{
    public GameObject actionButton; // Assign your Play Card button in the inspector
    public GameObject endTurnButton; // Assign you End Turn button in the inspector
    public GameObject confirmActionButton; // Assign your Confirm Action button in the inspector
    public GameObject turnStateObject; // Assign your Turn State Object in the inspector
    public GameObject turnStateText; // Reference to our Turn State text

    public GameObject ReferenceTextObject;// reference to our parent referencetextObject
    public GameObject cardInfoObject;// reference to our parent CardInfo object that will show a card img and then its info in the children text objects
    public GameObject cardInfoImageObject;// reference to our img object inside the cardInfoobject for displaying the image of the card in a larger format
    public GameObject GameCoverPanel;// teh panel that hides the actual game until we have started
    public GameObject EndGamePanel;
    public TextMeshProUGUI endGameText;
    private NetworkStartUI nwsUI;
    public TextMeshProUGUI discardCountText;
    public TextMeshProUGUI discardEntitiesCountText;
    public TextMeshProUGUI discardWeaponsCountText;
    public TextMeshProUGUI discardSpellsCountText;

    public Button endGameButton;
    public Button DeckSelectButton;
    public Button DeckBuilderButton;


    public GameObject WaitingForPlayerObject;// reference to our Object that lets us know we are waiting for a player
    public GameObject MulliganButtonContainer;
    private bool isMulliganButtonContainerVisible;

    public GameObject DiscardButton;
    private GameObject lastSelectedCard;//for keeping reference of the last card we selected

    public TextMeshProUGUI localPlayerHealthText; // Bottom right text object
    public TextMeshProUGUI opposingPlayerHealthText; // Top left text object
    public TextMeshProUGUI localPlayerIKZText; // Bottom right text object
    public TextMeshProUGUI opposingPlayerIKZText; // Top left text object
    

    // Network variables for player health
    public NetworkVariable<int> player1Health = new NetworkVariable<int>(20);
    public NetworkVariable<int> player2Health = new NetworkVariable<int>(20);
    public NetworkVariable<int> player1IKZUsable = new NetworkVariable<int>(0);//they start with 1 so we don't have to update
    public NetworkVariable<int> player2IKZUsable = new NetworkVariable<int>(0);
    public NetworkVariable<int> player1IKZLimit = new NetworkVariable<int>(0);//they start with 1 so we don't have to update
    public NetworkVariable<int> player2IKZLimit = new NetworkVariable<int>(0);

    private NetworkVariable<bool> player2hitZeroBefore = new NetworkVariable<bool>(false);//bool for our player2 use only

    public void OnJoinedAsHostOrClient(bool isHost)
    {
        WaitingForPlayerObject.SetActive(true);//show the notice
        if (isHost) { WaitingForPlayerObject.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting for Player 2 to join"; }//Host will be waiting at least temporarily so we want to display this msg
        else
        {
            actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting For Action";
        }
    }

    //adjust action button text when opponent ends turn
    public void SetActionButtonTextOnOpponentEndTurn()
    {
        actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting For Action";
    }

    // Call this method when the player chooses to be a host or client
    public void OnMatchStarting(bool isPlayer1)
    {
        //Hide the waiting for player UI
        WaitingForPlayerObject.SetActive(false);
        //Show our Match UI
        actionButton.SetActive(true);
        if (isPlayer1)
        {
            actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Start Match";
            SetPlayerIKZLimitServerRpc(true, 1);//add one to set to one
            SetPlayerIKZUsableServerRpc(true, 1);//add one to set to one
        }
        else
        {
            actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting to respond to Opponents Actions";
            SetPlayerIKZLimitServerRpc(false, 1);//add one to set to one
            SetPlayerIKZUsableServerRpc(false, 1);//add one to set to one
        }
        //endTurnButton.SetActive(true);//might change later but im going to leave this hidden to start
        turnStateObject.SetActive(true);
        // ReferenceTextObject.SetActive(true);
        cardInfoObject.SetActive(false);//just in case it is active
        
    }
    [ServerRpc(RequireOwnership =false)]
    public void SetEndGameUIVisibleServerRpc(bool player1Won)
    {
        SetEndGameUIVisibleClientRpc(player1Won);
    }
    [ClientRpc]
    private void SetEndGameUIVisibleClientRpc(bool player1Won)
    {
        EndGamePanel.SetActive(true);//we reveal regardless
        if (DeckSelectButton) { DeckSelectButton.gameObject.SetActive(false); }
        if (DeckBuilderButton) { DeckBuilderButton.gameObject.SetActive(false); }
        if (IsHost)
        {
            endGameText.text = player1Won ? "You Won! Congratutlations!" : "You Lost! Better Luck Next Time.";
        }
        else if (!IsHost)
        {
            endGameText.text = !player1Won ? "You Won! Congratulations!" : "You Lost! Better Luck Next Time.";
        }
    }

    public void ToggleEndGameButtonVisible()
    {
        bool valToSetGameSetupButtonsTo = !EndGamePanel.activeInHierarchy;
        EndGamePanel.SetActive(EndGamePanel.activeInHierarchy ? false : true);
        if (nwsUI == null) { nwsUI = GameObject.Find("NetworkStartUI").GetComponent<NetworkStartUI>(); }
        if ((IsHost || IsClient) && EndGamePanel.activeInHierarchy)
        {
            if (DeckSelectButton) { DeckSelectButton.gameObject.SetActive(false); }
            if (DeckBuilderButton) { DeckBuilderButton.gameObject.SetActive(false); }
            if (endGameButton) { endGameButton.gameObject.SetActive(true); }
        }
        else if (!IsHost && !IsClient && EndGamePanel.activeInHierarchy)
        {
            if (DeckSelectButton) { DeckSelectButton.gameObject.SetActive(true); }
            if (DeckBuilderButton) { DeckBuilderButton.gameObject.SetActive(true); }
            if (endGameButton) { endGameButton.gameObject.SetActive(true); }
        }
        if(NetworkManager.Singleton.ConnectedClients.Count <= 1 && !IsHost)
        {
            nwsUI.SetHideButtons(valToSetGameSetupButtonsTo);
        }
    }
    

    public void UpdateDiscardInfo(int cardsInDiscard, int entitiesInDiscard, int weaponsInDiscard, int spellsInDiscard)
    {
        discardCountText.text = "Discard Pile: " + cardsInDiscard;
        discardEntitiesCountText.text = "Discarded Entities: " + entitiesInDiscard;
        discardWeaponsCountText.text = "Discarded Weapons: " + weaponsInDiscard;
        discardSpellsCountText.text = "Discarded Spells: " + spellsInDiscard;
    }
    

    public void OpenDeckBuilder()
    {
        SceneManager.LoadScene("DeckBuilderScene");
    }

    public void HidePreGameUIElements()
    {
        if (GameCoverPanel) { GameCoverPanel.SetActive(false); }
    }

    // Call this method to hide the Play Card button if needed
    public void HideActionButton()
    {
        actionButton.SetActive(false);
    }

    // show the confirmaction button and change its text to the appropriate value
    public void ShowConfirmActionButtonAndModifyText(string newText)
    {
        confirmActionButton.GetComponentInChildren<Text>().text = newText;
        confirmActionButton.SetActive(true);
    }

    //just hide, no need for text change
    public void HideConfirmActionButton()
    {
        confirmActionButton.SetActive(false);
    }

    public void ShowDiscardButton(bool doShow)
    {
        if (doShow)
        {
            DiscardButton.SetActive(true);

        }
        else
        {
            DiscardButton.SetActive(false);
        }
    }

    //this function will be called when the isPlayer1Turn value changes so we will update text in the child of our TurnStateObject to reflect whose turn it is now
    public void UpdateTurnStateObjectText(bool newIsPlayer1TurnValue)
    {
        try
        {
            // Attempt to access the GameObject
            if (turnStateText == null)
            {
                throw new System.Exception("GameObject does not exist.");
            }

            // If the GameObject exists, perform some action
            Debug.Log("GameObject exists: " + turnStateText.name);
            if (newIsPlayer1TurnValue == true)
            {
                turnStateText.GetComponent<TextMeshProUGUI>().text = "Player 1's Turn";
                if (!IsHost)
                {
                    if (player1IKZLimit.Value != 10)
                    {
                        SetPlayerIKZLimitServerRpc(true, 1);
                    }
                    SetPlayerIKZUsableToLimitServerRpc(true);
                }
            }
            else
            {
                turnStateText.GetComponent<TextMeshProUGUI>().text = "Player 2's Turn";
                if (IsHost)
                {
                    if (player2IKZLimit.Value != 10)
                    {
                        SetPlayerIKZLimitServerRpc(false, 1);//update limit by 1 for player 2 when their turn starts
                    }
                    SetPlayerIKZUsableToLimitServerRpc(false);//reset remaining to max

                }
            }
        }
        catch (System.Exception ex)
        {
            // Handle the exception
            Debug.LogError("Error: " + ex.Message);
        }
    }

    //this function will be called when we want to update our reference text info
    // public void UpdateReferenceTextInfo(List<GameObject> player1Deck, List<GameObject> player2Deck)
    // {
    //     // Initialize a string to hold the text information
    //     string player1Cards = "Player 1's Deck Cards are:\n";
    //     string player2Cards = "Player 2's Deck Cards are:\n";
    //     string cardName;

    //     // Append each card's name to the player 1's deck string
    //     foreach (GameObject card in player1Deck)
    //     {

    //         cardName = card.GetComponent<Card>().GrabCardName();
    //         //Debug.Log(card.GetComponent<Card>().GrabCardName());
    //         player1Cards += cardName + ", "; // Add card name followed by a comma
    //     }

    //     // Remove the trailing comma and space if there are cards
    //     if (player1Deck.Count > 0)
    //     {
    //         player1Cards = player1Cards.TrimEnd(',', ' '); // Remove the last comma and space
    //     }

    //     // Append each card's name to the player 2's deck string
    //     foreach (GameObject card in player2Deck)
    //     {
    //         cardName = card.GetComponent<Card>().GrabCardName();
    //         player2Cards += cardName + ", "; // Add card name followed by a comma
    //     }

    //     // Remove the trailing comma and space if there are cards
    //     if (player2Deck.Count > 0)
    //     {
    //         player2Cards = player2Cards.TrimEnd(',', ' '); // Remove the last comma and space
    //     }

    //     // Combine both strings
    //     string fullText = player1Cards + "\n" + player2Cards;

    //     // Update the text component
    //     ReferenceTextObject.GetComponentInChildren<TextMeshProUGUI>().text = fullText;
    // }
    



    private GameObject MouseOverCard()
    {
        PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
        pointerEventData.position = Input.mousePosition;

        List<RaycastResult> raycastResultsList = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerEventData, raycastResultsList);
        GameObject mouseOnThisObject = null;
        for (int i = 0; i < raycastResultsList.Count; i++)
        {
            // Debug.Log(raycastResultsList[i].gameObject.name);
            // if (raycastResultsList[i].gameObject.GetComponent<IsaCard>() == null)
            // {
            //     raycastResultsList.RemoveAt(i);
            //     i--;
            // }

            // Debug.Log(raycastResultsList[i].gameObject.name);
            if (raycastResultsList[i].gameObject.tag == "Card")
            {
                Debug.Log("We hovered over a card");
                mouseOnThisObject = raycastResultsList[i].gameObject;
                break;
            }
            else
            {
                Debug.Log("we are not hovering over a card");
                mouseOnThisObject = null;
            }

        }
        return mouseOnThisObject;
    }











    //This will be called when player 1 starts the game and both players draw 7
    public void ActivateMulliganMenu()
    {
        MulliganButtonContainer.SetActive(true);//we want to show the players their option to mulligan their hand
        isMulliganButtonContainerVisible = true;
    }

    public void SetMulliganMenuActive(bool newBool)
    {
        isMulliganButtonContainerVisible = newBool;
    }

    public bool GrabIsMulliganMenuActive()
    {
        return isMulliganButtonContainerVisible;
    }

    private void Start()
    {
        // Subscribe to health change events
        player1Health.OnValueChanged += UpdateHealthText;
        player2Health.OnValueChanged += UpdateHealthText;
        player1IKZLimit.OnValueChanged += UpdateIKZText;
        player2IKZLimit.OnValueChanged += UpdateIKZText;
        player1IKZUsable.OnValueChanged += UpdateIKZText;
        player2IKZUsable.OnValueChanged += UpdateIKZText;

        // Initial update can just pass player1health value and it will work for both players
        UpdateHealthText(player1Health.Value, player1Health.Value);//we start at 20 for both players so doesn't matter whose gets passed
        UpdateIKZText(player1IKZUsable.Value, player1IKZUsable.Value);//we start at zero for both players so doesn't matter whose gets passed
        UpdateIKZText(player1IKZLimit.Value, player1IKZLimit.Value);//we start at zero for both players so doesn't matter whose gets passed
    }

    private void Update()
    {
         Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {

            // Check if the clicked object is not this card
            if (hit.collider != null && hit.collider.gameObject != null && hit.collider.gameObject != GameObject.Find("DiscardButton") && hit.collider.gameObject.GetComponent<Card>() != null)// we don't want to deselect when hitting discard
            {
                cardInfoObject.SetActive(true);
                // Check if the object has the Card script
                Card card = hit.collider.gameObject.GetComponent<Card>();
                if (card != null)
                {
                    //This is the logic for grabbing and setting up the image reference
                    // Get the Renderer component of the card
                    Renderer cardRenderer = hit.collider.gameObject.GetComponent<Renderer>();
                    if (cardRenderer != null)
                    {
                        // Get the material from the Renderer
                        Material cardMaterial = cardRenderer.material;
                        //get the texture
                        Texture cardTexture = cardMaterial.mainTexture;

                        // Change the image of the UI element
                        if (cardInfoImageObject != null)
                        {
                            Image uiImage = cardInfoImageObject.GetComponent<Image>();
                            if (uiImage != null && cardTexture != null)
                            {
                                // Create a new sprite from the texture
                                Sprite newSprite = Sprite.Create((Texture2D)cardTexture, new Rect(0, 0, cardTexture.width, cardTexture.height), new Vector2(0.5f, 0.5f));
                                uiImage.sprite = newSprite;
                            }
                        }
                    }
                    // Get the TextMeshProUGUI component
                    TextMeshProUGUI textComponent = cardInfoObject.GetComponentInChildren<TextMeshProUGUI>();
                    if (textComponent != null)
                    {
                        // Build the text string
                        string cardName = card.GrabCardName();
                        string cardUnTapped = "IsUntapped = " + card.GrabIsUntapped();
                        string cardHasSummoningSickness = "Has summoningSickness = " + card.GrabHasSummoningSickness();
                        string cardType = GetCardType(card);
                        string cardLocation = card.GrabIsInAlley() ? "Alley" : card.GrabIsInGarden() ? "Garden" : card.GrabIsInHand() ? "Hand" : card.GrabIsInDiscard() ? "Discard" : "Deck";
                        string element = card.GrabElement();
                        string attack = "Attack: " + card.GrabTotalAttack();
                        string hp = "HP: " + card.GrabRemainingHealth();
                        string abilityText = card.GrabAbility1FlavorText() + " " + card.GrabAbility2FlavorText();


                        // Construct the full text
                        string fullText = $"{cardName}\n" +

                                        $"{cardType}" +
                                        $"{new string(' ', 10)}Element: {element}\n" +
                                        $"Card is Untapped: {cardUnTapped}" +
                                        $"{new string(' ', 10)}" +
                                        $"{cardHasSummoningSickness}\n" +
                                        $"{attack}" +
                                        $"{new string(' ', 4)}{hp}\n" +
                                        $"{new string(' ', 10)}" +
                                        $"Card is in: {cardLocation}\n" +
                                        $"{abilityText}";

                        // Set the text
                        textComponent.text = fullText;
                    }

                }
            }
        }
    }

    private void LateUpdate()
    {
        
        // Check for clicks on other objects
        if (Input.GetMouseButtonDown(0)) // Left mouse button
        {

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {

                // Check if the clicked object is not this card
                if (hit.collider != null && hit.collider.gameObject != null && hit.collider.gameObject != GameObject.Find("DiscardButton") && hit.collider.gameObject.GetComponent<Card>() != null)// we don't want to deselect when hitting discard
                {
                    cardInfoObject.SetActive(true);
                    // Check if the object has the Card script
                    Card card = hit.collider.gameObject.GetComponent<Card>();
                    if (card != null)
                    {
                        //This is the logic for grabbing and setting up the image reference
                        // Get the Renderer component of the card
                        Renderer cardRenderer = hit.collider.gameObject.GetComponent<Renderer>();
                        if (cardRenderer != null)
                        {
                            // Get the material from the Renderer
                            Material cardMaterial = cardRenderer.material;
                            //get the texture
                            Texture cardTexture = cardMaterial.mainTexture;

                            // Change the image of the UI element
                            if (cardInfoImageObject != null)
                            {
                                Image uiImage = cardInfoImageObject.GetComponent<Image>();
                                if (uiImage != null && cardTexture != null)
                                {
                                    // Create a new sprite from the texture
                                    Sprite newSprite = Sprite.Create((Texture2D)cardTexture, new Rect(0, 0, cardTexture.width, cardTexture.height), new Vector2(0.5f, 0.5f));
                                    uiImage.sprite = newSprite;
                                }
                            }
                        }
                        // Get the TextMeshProUGUI component
                        TextMeshProUGUI textComponent = cardInfoObject.GetComponentInChildren<TextMeshProUGUI>();
                        if (textComponent != null)
                        {
                            // Build the text string
                            string cardName = card.GrabCardName();
                            string cardUnTapped = "IsUntapped = " + card.GrabIsUntapped();
                            string cardHasSummoningSickness = "Has summoningSickness = " + card.GrabHasSummoningSickness();
                            string cardType = GetCardType(card);
                            string cardLocation = card.GrabIsInAlley() ? "Alley" : card.GrabIsInGarden() ? "Garden" : card.GrabIsInHand() ? "Hand" : card.GrabIsInDeck() ? "Deck" : "Discard";
                            string element = card.GrabElement();
                            string attack = "Attack: " + card.GrabTotalAttack();
                            string hp = "HP: " + card.GrabRemainingHealth();
                            string abilityText = card.GrabAbility1FlavorText() + " " + card.GrabAbility2FlavorText();


                            // Construct the full text
                            // string fullText = $"{cardName}\n"; 
                            string fullText = $"{cardName}\n" + 
                                            
                                            $"{cardType}" +
                                            $"{new string(' ', 10)}Element: {element}\n" +
                                            $"Card is Untapped: {cardUnTapped}" +
                                            $"{new string(' ', 10)}" +
                                            $"{cardHasSummoningSickness}\n" +
                                            $"{attack}" +
                                            $"{new string(' ', 4)}{hp}\n" +
                                            $"{new string(' ', 4)}{hp}\n" +
                                            $"Card Location: {cardLocation}\n" +
                                            $"{abilityText}";

                            // Set the text
                            textComponent.text = fullText;
                        }

                    }
                    //handle general card selection and deselection, not so much playing cards
                    if (IsHost && hit.collider.gameObject.GetComponent<Card>().GrabIsPlayer1Card() || !IsHost && !hit.collider.gameObject.GetComponent<Card>().GrabIsPlayer1Card())
                    {
                        if (lastSelectedCard != null && hit.collider.gameObject != lastSelectedCard)
                        {
                            lastSelectedCard.GetComponent<Card>().SetSelected(false);//deselect when hitting new card
                            hit.collider.gameObject.GetComponent<Card>().SetSelected(true);//set selected to opposite of whatever it currently is
                            lastSelectedCard = hit.collider.gameObject;//set to new card
                        }
                        else
                        {
                            hit.collider.gameObject.GetComponent<Card>().SetSelected(true);
                            lastSelectedCard = hit.collider.gameObject;

                        }
                    }

                }
                else if (hit.collider && hit.collider.gameObject && (hit.collider.gameObject == GameObject.Find("DiscardButton") || hit.collider.gameObject.tag == "Player1AlleyArea"
                     || hit.collider.gameObject.tag == "Player1FieldArea" || hit.collider.gameObject.tag == "Player2AlleyArea" || hit.collider.gameObject.tag == "Player2FieldArea"))
                {
                    cardInfoObject.SetActive(false);
                    StartCoroutine(WaitForSecondsThenUpdateSelected());
                    
                    
                    
                }
                else
                {
                    cardInfoObject.SetActive(false);
                    if (lastSelectedCard)
                    {
                        lastSelectedCard.GetComponent<Card>().SetSelected(false);
                    }
                }//maybe handle other scenarios where we can select opponents cards or more than one card?
            }
        }

        
    }

    private string GetCardType(Card card)
    {
        if (card.GrabIsEntity()) return "Entity";
        if (card.GrabIsSpell()) return "Spell";
        if (card.GrabIsWeapon()) return "Weapon";
        if (card.GrabIsLeader()) return "Leader";
        if (card.GrabIsGate()) return "Gate";
        return "Unknown Type";
    }

    public GameObject GrabLastSelectedCard()
    {
        if (lastSelectedCard)
        {
            return lastSelectedCard;
        }
        return null;
    }
    [ServerRpc(RequireOwnership =false)]
    public void ResetLastSelectedForDefendingPlayerServerRpc(bool defendingPlayerIsPlayer1)
    {
        ResetLastSelectedForDefendingPlayerClientRpc(defendingPlayerIsPlayer1);
    }

    [ClientRpc]
    private void ResetLastSelectedForDefendingPlayerClientRpc(bool defendingPlayerIsPlayer1)
    {
        if (defendingPlayerIsPlayer1 && IsHost && lastSelectedCard != null)
        {
            lastSelectedCard.GetComponent<Card>().SetSelected(false);
            lastSelectedCard = null;
        }
        else if (defendingPlayerIsPlayer1 == false && IsHost == false && lastSelectedCard != null)
        {
            lastSelectedCard.GetComponent<Card>().SetSelected(false);
            lastSelectedCard = null;
        }
    }



    [ServerRpc(RequireOwnership = false)]
    public void SetPlayerHealthServerRpc(bool isPlayer1, int valueChange)
    {

        if (isPlayer1) {player1Health.Value += valueChange; }//testing hp recovery and or overheal
        else if (!isPlayer1) { player2Health.Value += valueChange; }//testing hp loss
        
        
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetPlayerHealthToMaxServerRpc(bool isPlayer1)
    {

        if (isPlayer1) {player1Health.Value = 20; }//testing hp recovery and or overheal
        else if (!isPlayer1) { player2Health.Value = 20; }//testing hp loss
        
        
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetPlayerIKZUsableServerRpc(bool isPlayer1,int valueChange)
    {
        if (isPlayer1)
        {
            if (player1IKZUsable.Value + valueChange > player1IKZLimit.Value)
            {
                player1IKZUsable.Value = player1IKZLimit.Value;//testing ikzusable going down

            }
            else
            {
                player1IKZUsable.Value += valueChange;//testing ikzusable going down
                
            }
        }
        else if (!isPlayer1)
        {
            if (player2IKZUsable.Value + valueChange > player2IKZLimit.Value)
            {
                player2IKZUsable.Value = player2IKZLimit.Value;//testing ikzusable going down

            }
            else
            {
                //extra check for when we hit zero and still have bonus ikz
                if(player2IKZUsable.Value + valueChange == 0 && player2hitZeroBefore.Value == false)
                {
                    player2hitZeroBefore.Value = true;
                    UpdatePlayerIKZLimit(player2IKZLimit.Value - 1, false);//take away bonus ikz
                }
                player2IKZUsable.Value += valueChange;//testing ikzusable going down

            }
            
        }
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetPlayerIKZToValueServerRpc(bool isPlayer1, int value)
    {
        if (isPlayer1) { player1IKZUsable.Value = value; }
        else if(!isPlayer1){ player2IKZUsable.Value = value; }
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetPlayerIKZUsableToMaxServerRpc(bool isPlayer1)
    {
        if (isPlayer1)
        {
            
            player1IKZUsable.Value = player1IKZLimit.Value;//testing ikzusable going down
        }
        else if (!isPlayer1)
        {
            player2IKZUsable.Value = player2IKZLimit.Value;//testing izkusable going up
        }
    }
    [ServerRpc(RequireOwnership = false)]
    private void SetPlayerIKZUsableToLimitServerRpc(bool isPlayer1)
    {
        if (isPlayer1)
        {
            
            player1IKZUsable.Value = player1IKZLimit.Value;//testing ikzusable going down
        }
        else if (!isPlayer1)
        {
            player2IKZUsable.Value = player2IKZLimit.Value;//testing izkusable going up
        }
        
    }
    [ServerRpc(RequireOwnership = false)]
    private void SetPlayerIKZLimitServerRpc(bool isPlayer1, int valueChange)
    {
        if (isPlayer1)
        {
            player1IKZLimit.Value += valueChange;//testing ikz limit increasing

        }
        else if (!isPlayer1)
        {
            player2IKZLimit.Value += valueChange;//testing even tho i dont think it can happen but ikzlimit decreasing
        }
    }
    private int GrabPlayerIKZLimit(bool player1IsTarget)
    {
        if (player1IsTarget)
            return player1IKZLimit.Value;
        else return player2IKZLimit.Value;
    }
    private int GrabPlayer1IKZUsable(bool player1IsTarget)
    {
        if (player1IsTarget)
            return player1IKZUsable.Value;
        else return player2IKZUsable.Value;
    }
    private int GrabPlayer1Health(bool player1IsTarget)
    {
        if (player1IsTarget)
            return player1Health.Value;
        else return player2Health.Value;
    }

    public IEnumerator WaitForSecondsThenUpdateSelected()
    {
        yield return new WaitForSeconds(.2f);
        if (lastSelectedCard)// make sure there was one
        {
            lastSelectedCard.GetComponent<Card>().SetSelected(false);//slight delay for rpc calss then deselect
        }
        
    }

    private void UpdateHealthText(int oldValue, int newValue)
    {
        // Determine which player is local
        if (IsPlayer1())
        {
            if (player1Health.Value > 9)
                localPlayerHealthText.text = player1Health.Value.ToString();
            else
                localPlayerHealthText.text = "0" + player1Health.Value.ToString();
            if (player2Health.Value > 9)
                opposingPlayerHealthText.text = player2Health.Value.ToString();
            else
                opposingPlayerHealthText.text = "0" + player2Health.Value.ToString();

        }
        else // flip flop 1 and 2
        {
            if (player2Health.Value > 9)
                localPlayerHealthText.text = player2Health.Value.ToString();
            else
                localPlayerHealthText.text = "0" + player2Health.Value.ToString();
            if (player1Health.Value > 9)
                opposingPlayerHealthText.text = player1Health.Value.ToString();
            else
                opposingPlayerHealthText.text = "0" + player1Health.Value.ToString();

        }
    }
    private void UpdateIKZText(int oldValue, int newValue)
    {
        // Determine which player is local
        if (IsPlayer1())
        {
            localPlayerIKZText.text = "IKZ" + player1IKZUsable.Value.ToString() + "/" + player1IKZLimit.Value.ToString();
            opposingPlayerIKZText.text = "IKZ" + player2IKZUsable.Value.ToString() + "/" + player2IKZLimit.Value.ToString();
        }
        else // flip flop 1 and 2
        {
            localPlayerIKZText.text = "IKZ" + player2IKZUsable.Value.ToString() + "/" + player2IKZLimit.Value.ToString();
            opposingPlayerIKZText.text = "IKZ" + player1IKZUsable.Value.ToString() + "/" + player1IKZLimit.Value.ToString();
        }
    }

    private bool IsPlayer1()
    {
        // Replace with your logic to determine if this instance is Player 1
        return IsHost; // Example: assuming the host is Player 1
    }

    // Call this method to update health (e.g., when taking damage)
    public void UpdatePlayerHealth(int newHealth, bool isPlayer1)
    {
        if (isPlayer1)
        {
            player1Health.Value = newHealth;
        }
        else
        {
            player2Health.Value = newHealth;
        }
    }

    // Call this method to update max ikz a player can have / gets at the start of the turn
    public void UpdatePlayerIKZLimit(int newLimit, bool isPlayer1)
    {
        if (isPlayer1)
        {
            player1IKZLimit.Value = newLimit;
        }
        else
        {
            player2IKZLimit.Value = newLimit;
        }
            Debug.Log("Player 2's ikz limit is now " + newLimit);
    }
    
    // Call this method to update how much ikz target player has left they can use this turn
    [ServerRpc(RequireOwnership = false)]
    public void UpdatePlayerIKZUsableServerRpc(int newUsable, bool isPlayer1)
    {
        if (isPlayer1)
        {
            player1IKZUsable.Value = newUsable;
        }
        else
        {
            player2IKZUsable.Value = newUsable;
            // if (newUsable == 0 && player2hitZeroBefore.Value == false)
            // {
            //     player2hitZeroBefore.Value = true;
            //     UpdatePlayerIKZLimit(player2IKZLimit.Value - 1, false);//take away bonus ikz
            // }
        }
            // Debug.Log("The player 2 played a card or turn started and the value should now be " + newUsable + "and it actually is " + player2IKZUsable.Value);
    }

    public int GrabPlayerIKZUsable(bool isPlayer1)
    {
        if (isPlayer1)
        {
            return player1IKZUsable.Value;
        }
        else
        {
            return player2IKZUsable.Value;
        }
    }

    public int GrabPlayerHealthRemaining(bool isPlayer1)
    {
        if (isPlayer1)
        {
            return player1Health.Value;
        }
        else
        {
            return player2Health.Value;
        }
    }

}

