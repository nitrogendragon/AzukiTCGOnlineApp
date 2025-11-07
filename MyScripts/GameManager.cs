using System;
using System.Collections;
using System.Collections.Generic;

using TMPro;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;
    private UIManager uiManagerScript; // reference to our UIManager script
    private AbilitiesManager abilitiesManager;
    private GameObject ParticleEffectManager;
    // private FieldInteractionManager fimScript;// reference to our fieldInteractionManager script
    private bool canMulligan = true;//we can only mulligan once so we need this bool which is true to start since we can on game start
    // private bool runningWhenAttackedIEnumerator = false;
    private bool runningConstantAbilityChecks = false;
    private bool dontHighlightWhenAttacking = false;
    private bool isRunningPlayCard = false;
    private NetworkVariable<int> player1EntitiesPlayedThisTurn = new NetworkVariable<int>(0);
    private NetworkVariable<int> player2EntitiesPlayedThisTurn = new NetworkVariable<int>(0);
    private NetworkVariable<bool> didPlayer1Discard = new NetworkVariable<bool>(false);//we have not discarded anything to start the game
    private NetworkVariable<bool> didPlayer2Discard = new NetworkVariable<bool>(false);//we have not discarded anything to start the game
    private NetworkVariable<bool> isPlayer1RunningFunction = new NetworkVariable<bool>(false);//we have not discarded anything to start the game
    private NetworkVariable<bool> isPlayer2RunningFunction = new NetworkVariable<bool>(false);//we have not discarded anything to start the game
    private NetworkVariable<bool> player1FinishedBuildingDeck = new NetworkVariable<bool>(false);//player1 has finished or not, default false
    private NetworkVariable<bool> player2FinishedBuildingDeck = new NetworkVariable<bool>(false);//player2 has finished or not, default false

    private bool isPlayer1Turn = true; // Regular variable
    private bool runningCombatCalcsAndAnimations = false; // bool for if we are engaging in combat calcs and moving cards and stuff
    private List<GameObject> player1DeckCards = new List<GameObject>();
    private List<GameObject> player2DeckCards = new List<GameObject>();
    private List<GameObject> player1HandCards = new List<GameObject>() { null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null };
    private List<GameObject> player2HandCards = new List<GameObject>() { null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null };
    private List<GameObject> cardsToDiscardFromPlayer1Hand = new List<GameObject>();
    private List<GameObject> cardsToDiscardFromPlayer2Hand = new List<GameObject>();
    private NetworkVariable<bool> defendingPlayerIsSelectingBlocker = new NetworkVariable<bool>(false);
    private NetworkVariable<bool> defendingPlayerActivatingResponseCardsOrAbilities = new NetworkVariable<bool>(false);
    private NetworkVariable<bool> defendingPlayerActivatingWhenAttackedAbilties = new NetworkVariable<bool>(false);
    private NetworkVariable<bool> attackingPlayerActivatingAfterAttackingAbilties = new NetworkVariable<bool>(false);
    private NetworkVariable<bool> attackingPlayerActivatingWhenAttackingAbilties = new NetworkVariable<bool>(false);
    private NetworkVariable<bool> defendingPlayerIsPlayer1 = new NetworkVariable<bool>(false);
    private NetworkVariable<ulong> defendingPlayersDefenderID = new NetworkVariable<ulong>();
    private NetworkVariable<ulong> attackingPlayersAttackerID = new NetworkVariable<ulong>();
    
    private int maxCardsAllowedInHand = 25;//need to officially set this later
    //we consider the last card added the first card mostly because of how i stack the cards when instantiated

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject); // Keep this manager across scenes
            // Initialize or reinitialize on Awake / scene load reload
            uiManagerScript = null; // reference to our UIManager script
            abilitiesManager = null;
            canMulligan = true;//we can only mulligan once so we need this bool which is true to start since we can on game start
            runningConstantAbilityChecks = false;
            didPlayer1Discard = new NetworkVariable<bool>(false);//we have not discarded anything to start the game
            didPlayer2Discard = new NetworkVariable<bool>(false);//we have not discarded anything to start the game
            isPlayer1RunningFunction = new NetworkVariable<bool>(false);//we have not discarded anything to start the game
            isPlayer2RunningFunction = new NetworkVariable<bool>(false);//we have not discarded anything to start the game
            player1FinishedBuildingDeck = new NetworkVariable<bool>(false);//player1 has finished or not, default false
            player2FinishedBuildingDeck = new NetworkVariable<bool>(false);//player2 has finished or not, default false

            isPlayer1Turn = true; // Regular variable
            player1DeckCards = new List<GameObject>();
            player2DeckCards = new List<GameObject>();
            player1HandCards = new List<GameObject>() { null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null };
            player2HandCards = new List<GameObject>() { null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null };
            cardsToDiscardFromPlayer1Hand = new List<GameObject>();
            cardsToDiscardFromPlayer2Hand = new List<GameObject>();
            defendingPlayerIsSelectingBlocker = new NetworkVariable<bool>(false);
            defendingPlayerActivatingResponseCardsOrAbilities = new NetworkVariable<bool>(false);
            defendingPlayerActivatingWhenAttackedAbilties = new NetworkVariable<bool>(false);
            attackingPlayerActivatingAfterAttackingAbilties = new NetworkVariable<bool>(false);
            attackingPlayerActivatingWhenAttackingAbilties = new NetworkVariable<bool>(false);
            defendingPlayerIsPlayer1 = new NetworkVariable<bool>(false);
            defendingPlayersDefenderID = new NetworkVariable<ulong>();
            attackingPlayersAttackerID = new NetworkVariable<ulong>();
            //Finish initialize ore reinitializing
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public ulong GrabDefenderID()
    {
        return defendingPlayersDefenderID.Value;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SwapDefenderServerRpc(ulong newDefenderID)
    {
        defendingPlayersDefenderID.Value = newDefenderID;
    }
    

    private void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    private void OnSceneUnloaded(Scene scene)
    {
        
    }
    [ServerRpc(RequireOwnership = false)]
    private void DespawnCardsServerRpc()
    {
        // Only the server should handle despawning
        if (NetworkManager.Singleton.IsServer)
        {
            // Despawn all cards or specific objects you need to clean up
            foreach (var networkObject in NetworkManager.Singleton.SpawnManager.SpawnedObjects)
            {
                if (networkObject.Value.CompareTag("Card")) // Assuming your card GameObject has a tag "Card"
                {
                    networkObject.Value.Despawn();
                    Debug.Log($"Despawned NetworkObject: {networkObject.Value.name}");
                }
            }
        }
    }

    private void Start()
    {
        abilitiesManager = GameObject.Find("AbilitiesManager").GetComponent<AbilitiesManager>();
        uiManagerScript = GameObject.Find("UIManager").GetComponent<UIManager>();
        ParticleEffectManager = GameObject.Find("ParticleEffectManager");
    }

    public bool GrabIsRunningPlayCard()
    {
        return isRunningPlayCard;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetPlayer2EntitiesPlayedThisTurnServerRpc(int amountToAdd)
    {
        player2EntitiesPlayedThisTurn.Value += amountToAdd;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetPlayer1EntitiesPlayedThisTurnServerRpc(int amountToAdd)
    {
        player1EntitiesPlayedThisTurn.Value += amountToAdd;
    }

    public int GrabEntitiesPlayedThisTurn(bool isPlayer1Entities)
    {
        return isPlayer1Entities ? player1EntitiesPlayedThisTurn.Value : player2EntitiesPlayedThisTurn.Value;
    }

    public GameObject GrabSpecifiedPlayersFirstCardInDeckList(bool isPlayer1)//gets the top card in the list which is the last card 
    {
        return isPlayer1 ? player1DeckCards[0] : player2DeckCards[0];
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetPlayerToRunFunctionServerRpc(bool tellingPlayer1)
    {
        if (tellingPlayer1) { isPlayer1RunningFunction.Value = true; }
        else { isPlayer2RunningFunction.Value = true; }
    }
    [ServerRpc(RequireOwnership = false)]
    public void ResetPlayersToRunFunctionserverRpc()
    {
        //just going to reset both of them
        isPlayer1RunningFunction.Value = false;
        isPlayer2RunningFunction.Value = false;
    }
    public bool GrabIsEitherPlayerRunningFunctionThatStopsPlayersFromDoingAnything()
    {
        if (isPlayer1RunningFunction.Value == true || isPlayer2RunningFunction.Value == true)
        {
            return true;
        }
        return false;
    }


    public void RemoveSpecifiedPlayersFirstCardFromDeckList(bool isPlayer1)
    {
        if (isPlayer1)
        {
            player1DeckCards.RemoveAt(0);
        }
        else
        {
            player2DeckCards.RemoveAt(0);
        }
        UpdateReferenceText();
    }

    [ServerRpc(RequireOwnership = false)]
    public void RequestRemoveFirstCardFromSpecifiedPlayersDeckServerRpc(bool isPlayer1)
    {
        RemoveFirstCardFromSpecifiedPlayersDeckClientRpc(isPlayer1);
    }

    [ClientRpc]
    public void RemoveFirstCardFromSpecifiedPlayersDeckClientRpc(bool isPlayer1)
    {
        if (isPlayer1)
        {
            player1DeckCards.RemoveAt(0);
        }
        else
        {
            player2DeckCards.RemoveAt(0);
        }
        
    }


    public GameObject GrabFirstCardInPlayersDeck(bool isPlayer1)
    {
        if (isPlayer1) { return player1DeckCards[0]; }
        else { return player2DeckCards[0]; }
    }
     [ServerRpc(RequireOwnership = false)]
    public void RemoveSpecifiedPlayersCardFromHandListServerRpc(bool isPlayer1, ulong cardId)
    {
        RemoveSpecifiedPlayersCardFromHandListClientRpc(isPlayer1, cardId);
    }

    [ClientRpc]
    private void RemoveSpecifiedPlayersCardFromHandListClientRpc(bool isPlayer1, ulong cardId)
    {
        NetworkObject newCardDrawnNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardId];//lengthy implementation but hopefully it works
        GameObject cardToRemove = newCardDrawnNetworkObject.gameObject;
        RemoveSpecifiedPlayersCardFromHandList(isPlayer1, cardToRemove);
    }
    public void RemoveSpecifiedPlayersCardFromHandList(bool isPlayer1, GameObject targetCard)
    {

        if (isPlayer1)
        {

            for (int i = player1HandCards.Count - 1; i >= 0; i--)
            {
                if (player1HandCards[i] == targetCard)
                {
                    player1HandCards[i] = null;// we will make it null so as to not change the length of the array
                }

            }
        }
        else
        {

            for (int i = player2HandCards.Count - 1; i >= 0; i--)
            {
                if (player2HandCards[i] == targetCard)
                {
                    player2HandCards[i] = null;//we will make it null so as to not change the length of the array
                }

            }
        }
        // UpdateReferenceText();
    }

    public int ReturnCardsCountInSpecifiedPlayersHand(bool isPlayer1Hand)
    {
        int cardCount = 0;
        if (isPlayer1Hand)
        {
            foreach (GameObject card in player1HandCards)
            {
                cardCount = card == null ? cardCount : cardCount + 1;
            }
        }
        else if (!isPlayer1Hand)
        {
            foreach (GameObject card in player2HandCards)
            {
                cardCount = card == null ? cardCount : cardCount + 1;
            }
        }
        Debug.Log("The cards in the hand when we counted them that were not null = " + cardCount);
        return cardCount;
    }

    //we are grabbing the index of the card in hand, most likely so that we can replace it
    public int ReturnSpecifiedCardInSpecifiedPlayersHandIndex(bool isplayer1, GameObject targetCard)
    {
        if (isplayer1)
        {
            for (int i = 0; i < player1HandCards.Count - 1; i++)
            {
                if (player1HandCards[i] == targetCard)
                {
                    Debug.Log("we were the same at index " + i);
                    return i;
                }
            }
            Debug.Log("for some reason the card doesn't exist even though it should in player1shand");
            return -1;//we shouldn't get here anyways
        }
        else
        {

            for (int i = 0; i < player2HandCards.Count - 1; i++)
            {
                if (player2HandCards[i] == targetCard)
                {
                    Debug.Log("we were the same at index " + i);
                    return i;
                }
            }
            Debug.Log("for some reason the card doesn't exist even though it should in player2shand");
            return -1;//we shouldn't get here anyways
        }
    }





    public void AddCardToSpecifiedPlayersDeckList(bool isPlayer1, GameObject card)
    {
        if (isPlayer1)
        {
            player1DeckCards.Add(card);
        }
        else
        {
            player2DeckCards.Add(card);
        }
        UpdateReferenceText();
    }
    

    [ServerRpc(RequireOwnership = false)]
    public void RequestAddCardToSpecfiedPlayersDeckBottomOrTopServerRpc(bool isPlayer1, ulong cardId, bool addingToTop)
    {
        AddCardToSpecifiedPlayersDeckBottomOrTopClientRpc(isPlayer1, cardId, addingToTop);
    }

    [ClientRpc]
    private void AddCardToSpecifiedPlayersDeckBottomOrTopClientRpc(bool isPlayer1, ulong cardId, bool addingToTop)
    {
        GameObject cardToMove = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardId].gameObject;
        Vector3 TargetLocationTopDeck;
        Vector3 TargetLocationBottomDeck;
        if (addingToTop)
        {
            //add to top of deck so beginning of list
            List<GameObject> tempList = new List<GameObject>();
            if (isPlayer1)
            {
                tempList.Add(cardToMove);
                foreach (GameObject card in player1DeckCards)
                {
                    tempList.Add(card);
                }
                player1DeckCards = tempList;
                float cardsRemoved = 50 - player1DeckCards.Count;
                TargetLocationTopDeck = GameObject.FindGameObjectWithTag("Player1DeckArea").transform.position + new Vector3(0, .55f - (cardsRemoved * .01f), 0);
                cardToMove.GetComponent<Card>().StartMoving(TargetLocationTopDeck, .5f);
            }
            else
            {
                tempList.Add(cardToMove);
                foreach (GameObject card in player2DeckCards)
                {
                    tempList.Add(card);
                }
                player2DeckCards = tempList;
                float cardsRemoved = 50 - player2DeckCards.Count;
                TargetLocationTopDeck = GameObject.FindGameObjectWithTag("Player2DeckArea").transform.position + new Vector3(0, .55f - (cardsRemoved * .01f), 0);
                cardToMove.GetComponent<Card>().StartMoving(TargetLocationTopDeck, .5f);
            }
        }
        else //bottom decking
        {
            if (isPlayer1)
            {
                player1DeckCards.Add(cardToMove);
                TargetLocationBottomDeck = GameObject.FindGameObjectWithTag("Player1DeckArea").transform.position + new Vector3(0, .05f, 0);
                cardToMove.GetComponent<Card>().StartMoving(TargetLocationBottomDeck, .5f);
            }
            else // player 2
            {
                player2DeckCards.Add(cardToMove);

                TargetLocationBottomDeck = GameObject.FindGameObjectWithTag("Player2DeckArea").transform.position + new Vector3(0, .05f, 0);
                cardToMove.GetComponent<Card>().StartMoving(TargetLocationBottomDeck, .5f);
            }
            //add to bottom of deck so end of list
        }
        cardToMove.GetComponent<Card>().SetIsInDeckServerRpc(true);
    }

    

    //Literally
    public void ReplaceCardInSpecifiedPlayersHandListAtIndex(bool isPlayer1, GameObject card, int index)
    {

        if (isPlayer1)
        {
            Debug.Log("before replacing card in hand the card name was " + player1HandCards[index].GetComponent<Card>().GrabCardName() + " and this is player1 sending this = " + IsHost);
            player1HandCards[index] = card;
            Debug.Log("after replacing card in hand the card name is " + player1HandCards[index].GetComponent<Card>().GrabCardName() + " and this is player1 sending this = " + IsHost);


        }
        else
        {
            Debug.Log("before replacing card in hand the card name was " + player2HandCards[index].GetComponent<Card>().GrabCardName() + " and this is player1 sending this = " + IsHost);
            player2HandCards[index] = card;
            Debug.Log("after replacing card in hand the card name is " + player2HandCards[index].GetComponent<Card>().GrabCardName() + " and this is player1 sending this = " + IsHost);

        }
        UpdateReferenceText();
    }

    public void RemoveFirstCardFromBothDeckLists()
    {
        // Remove the first card from Player 1's deck if available
        if (player1DeckCards.Count > 0)
        {
            player1DeckCards.RemoveAt(0);
        }

        // Remove the first card from Player 2's deck if available
        if (player2DeckCards.Count > 0)
        {
            player2DeckCards.RemoveAt(0);
        }

        UpdateReferenceText();
    }

    public void AddCardToBothDecks(GameObject card)
    {
        // Add the card to both Player 1's and Player 2's decks
        player1DeckCards.Add(card);
        player2DeckCards.Add(card);

        UpdateReferenceText();
    }

    public int GetSpecifiedPlayersTargetDeckSize(bool isPlayer1)
    {
        return isPlayer1 ? player1DeckCards.Count : player2DeckCards.Count;
    }

    //function for updating the two players deck info displayed
    private void UpdateReferenceText()
    {
        // GameObject myUIManager = GameObject.Find("UIManager"); // Replace with the actual name of your GameObject

        // if (myUIManager != null)
        // {
        //     // Get the script attached to the GameObject
        //     uiManagerScript = myUIManager.GetComponent<UIManager>(); // Replace MyScript with the actual script name

        //     if (uiManagerScript != null)
        //     {
        //         //Debug.Log("Successfully retrieved the script from the GameObject.");
        //         uiManagerScript.UpdateReferenceTextInfo(player1DeckCards, player2DeckCards);
        //         // You can now use myScript to access its methods and properties
        //     }
        //     else
        //     {
        //         Debug.LogError("MyScript component not found on the GameObject.");
        //     }
        // }
        // else
        // {
        //     Debug.LogError("UIManager GameObject not found in the scene.");
        // }
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetPlayer1FinishedCreatingDeckServerRpc(bool newBool)
    {
        player1FinishedBuildingDeck.Value = newBool;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetPlayer2FinishedCreatingDeckServerRpc(bool newBool)
    {
        player2FinishedBuildingDeck.Value = newBool;
    }
    
    public bool DidBothPlayersFinishCreatingDeck()
    {
        if (player1FinishedBuildingDeck.Value && player2FinishedBuildingDeck.Value) { return true; }
        return false;
    }


    private int ReturnCardsInHand(bool isPlayer1)
    {
        int counter = 0;
        if (isPlayer1)
        {
            for (int i = 0; i < player1HandCards.Count; i++)
            {
                if (player1HandCards[i] != null)
                {
                    counter++;
                }
            }
            return counter;
        }
        else
        {
            for (int i = 0; i < player2HandCards.Count; i++)
            {
                if (player2HandCards[i] != null)
                {
                    counter++;
                }
            }
            return counter;
        }
    }

    public void AdjustCardsInHandsLocations(bool isPlayer1Hand)
    {
        int cardCount;
        float spacing;
        Vector3 cardHandLocationPlayer1 = new Vector3(0, 0.215f, -11.62f);
        Vector3 cardHandLocationPlayer2 = new Vector3(0, 0.215f, 11.62f);
        if (isPlayer1Hand)
        {
            cardCount = ReturnCardsInHand(true);
            // cardCount = player1HandCards.Count;
            // Calculate the spacing based on the number of cards
            Debug.Log("The new card count in player 1's hand excluding the nulls is now: " + cardCount);
            spacing = cardCount > 10 ? 25 / (cardCount - 1) : 2.6f;
            cardHandLocationPlayer1.x -= (cardCount - 1) * spacing * .5f + 2.6f;
            foreach (GameObject card in player1HandCards)
            {
                if (card != null)
                {
                    card.GetComponent<Card>().RequestStartMovingServerRpc(cardHandLocationPlayer1, 1f);//start moving the card to the target player1handarea location over a period of 1 second
                    card.GetComponent<Card>().SetIsInHandServerRpc(true);//the card is in our hand now
                    // if(card.GetComponent<Card>().GrabIsUntapped())//we need to fix its rotation
                    // {
                    //     Debug.Log(" we had cards in hand that needed to rotate back but haven't yet");
                    //     card.GetComponent<Card>().RequestStartRotatingOffFieldServerRpc();
                    // }
                    cardHandLocationPlayer1.x += spacing;
                    cardHandLocationPlayer1.y += .01f;
                }
            }
        }
        else if (isPlayer1Hand == false)
        {
            cardCount = ReturnCardsInHand(false);
            Debug.Log("The new card count in player 2's hand excluding the nulls is now: " + cardCount);
            // cardCount = player2HandCards.Count;
            // Calculate the spacing based on the number of cards

            spacing = cardCount > 10 ? 25 / (cardCount - 1) : 2.6f;
            cardHandLocationPlayer2.x += (cardCount - 1) * spacing * .5f + 2.6f;
            foreach (GameObject card in player2HandCards)
            {
                if (card != null)
                {
                    card.GetComponent<Card>().StartMoving(cardHandLocationPlayer2, 1f);//start moving the card to the target player1handarea location over a period of 1 second
                    card.GetComponent<Card>().SetIsInHandServerRpc(true);//the card is in our hand now
                    cardHandLocationPlayer2.x -= spacing;
                    cardHandLocationPlayer2.y += .01f;
                }
            }
        }
        StartCoroutine(HandleHighlightingCardsInHandAndField(.5f));
    }


    //Generic Put cards in Hand function
    private void PutCardInSpecifiedPlayersHand(GameObject targetCard, bool isPlayer1Card)
    {
        GameObject fieldManager = GameObject.Find("FieldInteractionManager");//find the clients field manager
        FieldInteractionManager fimScript = fieldManager.GetComponent<FieldInteractionManager>();//easier reference to the script

        if (isPlayer1Card)//if its player1's we put it in player1's hand
        {


            for (int indexP1 = 0; indexP1 <= maxCardsAllowedInHand; indexP1++)

            {
                if (indexP1 == maxCardsAllowedInHand)//check first to see if we are byeond our limit of cards
                {
                    Debug.Log("We ran out of spots to put cards in our hands");
                    //Handle card overflow logic for player1 here

                    targetCard.GetComponent<Card>().StartMoving(new Vector3(-5, 0, 0), .5f);//we move it center stage for easy viewing
                    StartCoroutine(WaitForCardSelectedAndDiscardButtonClicked(fimScript, true, targetCard)); //Wait til we press the button with a card selected
                    break;


                }
                else if (player1HandCards[indexP1] == null && indexP1 != maxCardsAllowedInHand)//if we don't have cards in our hand at this index then add the card drawn there then break out of the loop
                {
                    player1HandCards[indexP1] = targetCard;
                    Debug.Log("We didn't have max cards in player1 hand yet" + indexP1 + "/" + maxCardsAllowedInHand);
                    Debug.Log("Cards total in player1hand now is: " + ReturnCardsInHand(true));
                    Debug.Log("Cards total in player1deck now is: " + player1DeckCards.Count);
                    if (IsHost)
                    {
                        if (targetCard.GetComponent<Card>().GrabIsUntapped() == false) { targetCard.GetComponent<Card>().RequestStartRotatingServerRpc(); targetCard.GetComponent<Card>().SetIsUntappedServerRpc(true); }//want to make sure cards are never improperly rotated in hand    
                    }
                    AdjustCardsInHandsLocations(true);//adjust locations for player1 hand cards
                    // targetCard.GetComponent<Card>().StartMoving(fimScript.GrabTargetHandLocation(true, indexP1), 1f);//start moving the card to the target player1handarea location over a period of 1 second
                    targetCard.GetComponent<Card>().SetIsInHandServerRpc(true);//the card is in our hand now
                    break;
                }

            }

        }

        if (isPlayer1Card == false)//if it's player2s we put it in player 2s hand
        {
            for (int indexP2 = 0; indexP2 <= maxCardsAllowedInHand; indexP2++)//we pass false to target player2 hand spaces
            {
                if (indexP2 == maxCardsAllowedInHand)//first check to see if we are beyond our limit of cards
                {
                    Debug.Log("We ran out of spots to put cards in our hands");
                    //Handle card overflow logic for player 2 here
                    targetCard.GetComponent<Card>().StartMoving(new Vector3(5, 0, 0), .5f);//we move it center stage for easy viewing

                    RemoveSpecifiedPlayersFirstCardFromDeckList(false);//it's leaving the deck for sure
                    Debug.Log("After removing player2s card from deck list, the count is now" + player2DeckCards.Count);
                    StartCoroutine(WaitForCardSelectedAndDiscardButtonClicked(fimScript, false, targetCard)); //Wait til we press the button with a card selected
                    break;

                }
                else if (player2HandCards[indexP2] == null && indexP2 != maxCardsAllowedInHand)//if we don't have cards in our hand at this index then add the card drawn there then break out of the loop
                {
                    player2HandCards[indexP2] = targetCard;
                    Debug.Log("We didn't have max cards in player2 hand yet" + indexP2 + "/" + maxCardsAllowedInHand);
                    Debug.Log("Cards total in player2hand now is: " + ReturnCardsInHand(false));
                    Debug.Log("Cards total in player2deck now is: " + player2DeckCards.Count);
                    AdjustCardsInHandsLocations(false);//adjust locations for player2 hand cards
                    //targetCard.GetComponent<Card>().StartMoving(fimScript.GrabTargetHandLocation(false, indexP2), 1f);//start moving the card to the target player1handarea location over a period of 1 second
                    targetCard.GetComponent<Card>().SetIsInHandServerRpc(true);//the card is in our hand now
                    break;
                }


            }
        }

    }



    [ServerRpc(RequireOwnership = false)]
    public void SendEquippedWeaponsToDiscardServerRpc(ulong cardEquippedToId, bool isPlayer1Cards)
    {
        Vector3 targetDiscardPile = isPlayer1Cards ? GameObject.Find("Player1DiscardArea").transform.position : GameObject.Find("Player2DiscardArea").transform.position;
        
        DiscardEquippedWeaponsClientRpc(cardEquippedToId, targetDiscardPile);
        
    }

    [ClientRpc]
    private void DiscardEquippedWeaponsClientRpc(ulong cardEquippedToId, Vector3 targetDiscardPile)
    {
        GameObject cardEquippedTo = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardEquippedToId].gameObject;
        foreach (GameObject weapon in FindAllWeaponsEquippedToTargetCard(cardEquippedTo))
        {
            Card weaponScript = weapon.GetComponent<Card>();
            weaponScript.SetIsEquippedWeaponServerRpc(false);
            weaponScript.SetIsInDiscardServerRpc(true);
            weaponScript.SetIdOfCardEquippedToServerRpc(100000);
            weaponScript.SetIsConstantAbilityAppliedServerRpc(false);
            weaponScript.SetWeaponAttackBonusServerRpc(0);
            // weaponScript.SetIsInDiscardServerRpc(true);//just in case we weren't doing this before
            weaponScript.RequestStartMovingServerRpc(targetDiscardPile, 1f);
        }
    }



    public void ResetEntityStatsAndUntap(GameObject entity)
    {
        entity.GetComponent<Card>().SetRemainingHealthServerRpc(entity.GetComponent<Card>().GrabBaseHealth());
        entity.GetComponent<Card>().SetTotalAttackServerRpc(entity.GetComponent<Card>().GrabBaseAttack() + entity.GetComponent<Card>().GrabConstantAttackModifier());
        entity.GetComponent<Card>().SetAttackModifierServerRpc(0);
        entity.GetComponent<Card>().SetIsUntappedServerRpc(true);
    }


    //this serverrpc will tell the clients to move the card related to the cardId into the appropriate players hand based on who owns the card player 1 or player 2
    [ServerRpc(RequireOwnership = false)]
    public void RequestPutCardInHandServerRpc(bool isPlayer1Card, ulong cardId)
    {
        UpdatePutCardInHandClientRpc(isPlayer1Card, cardId);
    }

    [ClientRpc]
    private void UpdatePutCardInHandClientRpc(bool isPlayer1Card, ulong cardId)
    {
        GameObject cardToPutInHand = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardId].gameObject;
        PutCardInSpecifiedPlayersHand(cardToPutInHand, isPlayer1Card);
        
    }

    [ServerRpc(RequireOwnership = false)]
    public void RequestCheckWeaponsInDiscardCardsServerRpc(bool isPlayer1Checking, int gatePower)
    {
        // Notify all clients about the cards being checked
        int index = 0;
        foreach (GameObject card in FindAllWeaponsInDiscard(isPlayer1Checking))
        {
            if (card.GetComponent<Card>().GrabIkzCost() <= gatePower)
            {
                Vector3 locationToSetCardAt = new Vector3(index * 2, 0.4f, 0);

                Debug.Log("Cards total in player1deck after another undatecheckdecards loop now is: " + player1DeckCards.Count);
                card.GetComponent<Card>().RequestStartMovingServerRpc(locationToSetCardAt, .5f);
                card.GetComponent<Card>().SetIsInHandServerRpc(true);
                index++;
            }

        }
        // UpdateCheckDiscardCardsClientRpc(isPlayer1Checking, onlyLookingForWeapons);
    }

    public bool VerifyWeaponCardsInSpecifiedPlayersHand(bool isPlayer1Hand)
    {
        List<GameObject> weaponsInHand = new List<GameObject>();
        bool shouldReturnTrue = false;
        foreach (GameObject card in FindAllCardObjects())
        {
            if (card.GetComponent<Card>().GrabIsWeapon() && card.GetComponent<Card>().GrabIsInHand() && card.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1Hand)
            {
                shouldReturnTrue = true;
            }
        }
        return shouldReturnTrue;
    }
    public void SetCardsInHandAsBeingChecked(bool isPlayer1Hand, bool shouldBeChecking)
    {
        if (isPlayer1Hand)
        {
            foreach (GameObject card in player1HandCards)
            {
                if (card != null)
                {
                    card.GetComponent<Card>().SetIsBeingCheckedServerRpc(shouldBeChecking);
                }
            }
        }
        else if (!isPlayer1Hand)
        {
            foreach (GameObject card in player2HandCards)
            {
                if (card != null)
                {
                    Debug.Log("Player2 had a or another card that wasn't null");
                    card.GetComponent<Card>().SetIsBeingCheckedServerRpc(shouldBeChecking);
                }
            }
        }
    }

    [ClientRpc]
    private void UpdateCheckDiscardCardsClientRpc( bool isPlayer1Checking, bool onlyLookingForWeapons)
    {
        int index = 0;
        foreach (GameObject card in FindAllWeaponsInDiscard(isPlayer1Checking))
        {


            Vector3 locationToSetCardAt = new Vector3(index * 2, 0.5f, 0);

            Debug.Log("Cards total in player1deck after another undatecheckdecards loop now is: " + player1DeckCards.Count);
            card.GetComponent<Card>().RequestStartMovingServerRpc(locationToSetCardAt, .5f);
            card.GetComponent<Card>().SetIsBeingCheckedServerRpc(true);
            index++;
        }
    }


    [ServerRpc(RequireOwnership = false)]
    public void RequestCheckDeckCardsServerRpc(int cardsToCheck, bool isPlayer1Checking)
    {
        // Notify all clients about the cards being checked
        UpdateCheckDeckCardsClientRpc(cardsToCheck, isPlayer1Checking);
    }

    [ClientRpc]
    private void UpdateCheckDeckCardsClientRpc(int cardsToCheck, bool isPlayer1Checking)
    {
        Debug.Log("we are running the updatecheckdeckcardsclientrpc");
        for (int index = 0; index < cardsToCheck; index++)
        {
        GameObject playerTargetCard = GrabSpecifiedPlayersFirstCardInDeckList(isPlayer1Checking);//we hard set the bool because we want to get player1

            Vector3 locationToSetCardAt = new Vector3(index * 2, 0.5f, 0);
            Debug.Log("the index to move the card: " + index + " to is " + locationToSetCardAt);
            if (isPlayer1Checking && player1DeckCards.Count == 0 || !isPlayer1Checking && player2DeckCards.Count == 0)
            {
                Debug.Log("It thinks we are out of cards");
                uiManagerScript.SetEndGameUIVisibleServerRpc(!isPlayer1Checking);//This may not be correct but for now will leave it
                break;//we don't have more cards to look at anyways
            }
            else
            {
                RemoveSpecifiedPlayersFirstCardFromDeckList(isPlayer1Checking); //moving card out of players deck to hand

                Debug.Log("Cards total in player1deck after another undatecheckdecards loop now is: " + player1DeckCards.Count);
                playerTargetCard.GetComponent<Card>().RequestStartMovingServerRpc(locationToSetCardAt, .5f);
                playerTargetCard.GetComponent<Card>().SetIsInDeckServerRpc(false);
                playerTargetCard.GetComponent<Card>().SetIsBeingCheckedServerRpc(true);
            }
        }
    }



    [ServerRpc(RequireOwnership = false)]
    public void RequestDrawCardsServerRpc(int cardsToDraw, bool player1Draws, bool player2Draws, bool playerDidMulligan)
    {

        // Notify all clients about the cards being drawn
        UpdateDrawCardsClientRpc(cardsToDraw, player1Draws, player2Draws, playerDidMulligan);


    }

    [ClientRpc]
    private void UpdateDrawCardsClientRpc(int cardsToDraw, bool player1Draws, bool player2Draws, bool playerDidMulligan)
    {
        GameObject fieldManager = GameObject.Find("FieldInteractionManager");//find the clients field manager
        FieldInteractionManager fimScript = fieldManager.GetComponent<FieldInteractionManager>();//easier reference to the script


        //Mulligan logic check first

        if (playerDidMulligan && player1Draws)
        {

            for (int i = 0; i < cardsToDraw; i++)
            {
                if (player1HandCards[i] == null)
                {
                    //do nothing for nulls tho this shouldn't happen now i think
                }
                else
                {

                    GameObject card = player1HandCards[i];
                    player1HandCards[i] = null;//just set it to null
                    Debug.Log("Cards total in player1hand now is: " + ReturnCardsInHand(true));
                    player1DeckCards.Add(card);
                    card.GetComponent<Card>().SetIsInDeckServerRpc(true);//the card is going back to the deck on the mulligan
                    Debug.Log("Cards total in player1deck now is: " + ReturnCardsInHand(true));
                }



                // Vector3 deckLocation = GameObject.FindGameObjectWithTag("Player1DeckArea").transform.position + new Vector3(0, .55f, 0);

            }
            //now grab the cards still in the deck and move them towards center field as well
            foreach (GameObject deckCard in player1DeckCards)
            {
                Vector3 tempNewLocation = new Vector3(-1, .2f, -1);
                deckCard.GetComponent<Card>().StartMoving(tempNewLocation, 1f);
            }
            //Wait for cards to move towards middle of playing field then reshuffle them and move back to deck in appropriate order
            StartCoroutine(WaitForSecondsThenRescrambleDeck(true));

        }

        else if (playerDidMulligan && player2Draws)
        {
            for (int i = 0; i < cardsToDraw; i++)
            {
                if (player1HandCards[i] == null)
                {
                    //do nothing for nulls
                }
                else
                {
                    GameObject card = player2HandCards[i];

                    player2HandCards[i] = null;//just set to null
                    Debug.Log("Cards total in player2hand now is: " + ReturnCardsInHand(false));
                    player2DeckCards.Add(card);
                    card.GetComponent<Card>().SetIsInDeckServerRpc(true);//the card is going back to the deck on the mulligan
                    Debug.Log("Cards total in player2deck now is: " + ReturnCardsInHand(false));
                }


                // Vector3 deckLocation = GameObject.FindGameObjectWithTag("Player1DeckArea").transform.position + new Vector3(0, .55f, 0);

            }
            //now grab the cards still in the deck and move them towards center field as well
            foreach (GameObject deckCard in player2DeckCards)
            {
                Vector3 tempNewLocation = new Vector3(1, .2f, 1);
                deckCard.GetComponent<Card>().StartMoving(tempNewLocation, 1f);
            }
            //Wait for cards to move towards middle of playing field then reshuffle them and move back to deck in appropriate order
            StartCoroutine(WaitForSecondsThenRescrambleDeck(false));


        }

        //General card drawing logic here
        //We run the logic cardsToDraw number of times
        for (int i = 0; i < cardsToDraw; i++)
        {
            //We start with our check for both draw which can happen at the start of the game or when a card effect declares for both players to draw



            if (player1Draws)
            {

                GameObject player1TargetCard = GrabSpecifiedPlayersFirstCardInDeckList(true);//we hard set the bool because we want to get player1
                if(player1TargetCard == null || player1DeckCards.Count == 0)
                {
                    Debug.Log("We ran out of cards so we should show the loser/end game screen");
                     uiManagerScript.SetEndGameUIVisibleServerRpc(false);//player 1 loses because they ran out of cards so we pass false for player1winning
                }
                for (int indexP1 = 0; indexP1 <= maxCardsAllowedInHand; indexP1++)

                {
                    if (indexP1 == maxCardsAllowedInHand)//check first to see if we are byeond our limit of cards
                    {
                        Debug.Log("We ran out of spots to put cards in our hands");
                        //Handle card overflow logic for player1 here

                        player1TargetCard.GetComponent<Card>().StartMoving(new Vector3(-5, 0, 0), .5f);//we move it center stage for easy viewing

                        RemoveSpecifiedPlayersFirstCardFromDeckList(true);//it's leaving the deck for sure


                        StartCoroutine(WaitForCardSelectedAndDiscardButtonClicked(fimScript, true, player1TargetCard)); //Wait til we press the button with a card selected
                        break;


                    }
                    else if (player1HandCards[indexP1] == null && indexP1 != maxCardsAllowedInHand)//if we don't have cards in our hand at this index then add the card drawn there then break out of the loop
                    {
                        RemoveSpecifiedPlayersFirstCardFromDeckList(true); //moving card out of player1 deck to hand
                        player1HandCards[indexP1] = player1TargetCard;
                        Debug.Log("We didn't have max cards in player1 hand yet" + indexP1 + "/" + maxCardsAllowedInHand);
                        Debug.Log("Cards total in player1hand now is: " + ReturnCardsInHand(true));
                        Debug.Log("Cards total in player1deck now is: " + player1DeckCards.Count);
                        AdjustCardsInHandsLocations(true);//we are adjusting locations for player1 hand
                        //player1TargetCard.GetComponent<Card>().StartMoving(fimScript.GrabTargetHandLocation(true, indexP1), 1f);//start moving the card to the target player1handarea location over a period of 1 second
                        player1TargetCard.GetComponent<Card>().SetIsInHandServerRpc(true);//the card is in our hand now
                        break;
                    }

                }

            }

            if (player2Draws)
            {

                GameObject player2TargetCard = GrabSpecifiedPlayersFirstCardInDeckList(false);//we hard set the bool because we want to get player2
                if(player2TargetCard == null || player2DeckCards.Count == 0)
                {
                    Debug.Log("We ran out of cards as player 2 so we should show the loser/end game screen");
                     uiManagerScript.SetEndGameUIVisibleServerRpc(true);//player 2 loses because they ran out of cards thus player 1 winning gets passed as true
                }
                for (int indexP2 = 0; indexP2 <= maxCardsAllowedInHand; indexP2++)//we pass false to target player2 hand spaces
                {
                    if (indexP2 == maxCardsAllowedInHand)//first check to see if we are beyond our limit of cards
                    {
                        Debug.Log("We ran out of spots to put cards in our hands");
                        //Handle card overflow logic for player 2 here
                        player2TargetCard.GetComponent<Card>().StartMoving(new Vector3(5, 0, 0), .5f);//we move it center stage for easy viewing

                        RemoveSpecifiedPlayersFirstCardFromDeckList(false);//it's leaving the deck for sure
                        Debug.Log("After removing player2s card from deck list, the count is now" + player2DeckCards.Count);
                        StartCoroutine(WaitForCardSelectedAndDiscardButtonClicked(fimScript, false, player2TargetCard)); //Wait til we press the button with a card selected
                        break;

                    }
                    else if (player2HandCards[indexP2] == null && indexP2 != maxCardsAllowedInHand)//if we don't have cards in our hand at this index then add the card drawn there then break out of the loop
                    {
                        RemoveSpecifiedPlayersFirstCardFromDeckList(false); //moving card out of player1 deck to hand
                        player2HandCards[indexP2] = player2TargetCard;
                        Debug.Log("We didn't have max cards in player2 hand yet" + indexP2 + "/" + maxCardsAllowedInHand);
                        Debug.Log("Cards total in player2hand now is: " + ReturnCardsInHand(false));
                        Debug.Log("Cards total in player2deck now is: " + player2DeckCards.Count);
                        //player2TargetCard.GetComponent<Card>().StartMoving(fimScript.GrabTargetHandLocation(false, indexP2), 1f);//start moving the card to the target player1handarea location over a period of 1 second
                        AdjustCardsInHandsLocations(false);//we are adjusting locations for player 2 hand
                        player2TargetCard.GetComponent<Card>().SetIsInHandServerRpc(true);//the card is in our hand now
                        break;
                    }


                }
            }
        }
        //Show our Mulligan option after the very first draw 7 is done
        if (canMulligan)
        {
            if (isPlayer1Turn && IsHost)
            {
                FindAndGrabLeaderCards(true).GetComponent<Card>().HighLightCardWhenActiveAndCanAttackServerRpc(true);
                GameObject[] cards = FindAllCardObjects();
                foreach (GameObject card in cards)
                {
                    if (card.GetComponent<Card>().GrabIsPlayer1Card() && card.GetComponent<Card>().GrabIsGate())
                    {
                        card.GetComponent<Card>().HighLightCardWhenActiveAndCanAttackServerRpc(true);
                    }
                }
            }//set our leader and gate cards to be active highlighted assuming that we haven't added coin flip and so host aka player goes first
            canMulligan = false;
            GameObject myUIManager = GameObject.Find("UIManager");
            if (myUIManager)
            {
                myUIManager.GetComponent<UIManager>().ActivateMulliganMenu();
            }
            else { Debug.LogWarning("We don't have a UIManager object here"); }
        }
    }//End of DrawCardsClientRpc

    private IEnumerator WaitForCardSelectedAndDiscardButtonClicked(FieldInteractionManager fimScript, bool isPlayer1Choice, GameObject newCardDrawn)
    {
        if (IsHost && isPlayer1Choice || !IsHost && isPlayer1Choice == false)
        {
            //a little setup maybe
            GameObject myUIManager = GameObject.Find("UIManager");
            uiManagerScript = myUIManager.GetComponent<UIManager>();
            uiManagerScript.ShowDiscardButton(true);
        }
        if (isPlayer1Choice)
        {

            while (didPlayer1Discard.Value == false)
            {
                //Debug.Log("we are waiting for discard to happen because didPlayer1Discard.Value = " +didPlayer1Discard.Value);
                yield return new WaitForEndOfFrame();
            }
            yield return new WaitForSeconds(.3f);//we need to delay i think so there is time to get values across the network
            Debug.Log("This is the point where we have selected said card and are now discarding it for player");
            //we only want to run this after didDiscard is true
            RequestDidPlayerDiscardUpdateServerRpc(isPlayer1Choice, false);//should set player 1 discard value to false resetting for next time
            uiManagerScript.ShowDiscardButton(false);//don't need to see this anymore unless we are about to draw and overflow again lol
            ulong newCardDrawnID = newCardDrawn.GetComponent<NetworkObject>().NetworkObjectId;
            yield return new WaitForSeconds(.3f);//wait for the other player to update thier discardcards
            DiscardCardsForRealServerRpc(isPlayer1Choice, newCardDrawnID);

            Debug.Log("We are no longer waiting for discard to happen, it would be done if we had the logic finished here");
        }
        else if (!isPlayer1Choice)
        {
            while (didPlayer2Discard.Value == false)
            {
                //Debug.Log("we are waiting for discard to happen because didPlayer2Discard.Value = " + didPlayer2Discard.Value + "and this is player1 sending this info =  " + IsHost);
                yield return new WaitForEndOfFrame();
            }
            yield return new WaitForSeconds(.3f);//we need to delay i think so there is time to get values across the network
            Debug.Log("This is the point where we have selected said card and are now discarding it for player and we are player1 sending this debug is true = " + IsHost + "And the value of didplayer2discard is: " + didPlayer2Discard.Value);
            //we only want to run this after didDiscard is true
            RequestDidPlayerDiscardUpdateServerRpc(isPlayer1Choice, false);//should set player 2 discard value to false resetting for next time
            uiManagerScript.ShowDiscardButton(false);//don't need to see this anymore unless we are about to draw and overflow again lol
            ulong newCardDrawnID = newCardDrawn.GetComponent<NetworkObject>().NetworkObjectId;
            yield return new WaitForSeconds(.3f);// wait for the other player to update their discardcards
            DiscardCardsForRealServerRpc(isPlayer1Choice, newCardDrawnID);
            //we need to get the id of the newCardDrawn so we can find it in a serverrpc
            Debug.Log("We are no longer waiting for discard to happen, it should be done and we are player1 sending this info = " + IsHost);
        }


    }
    [ServerRpc(RequireOwnership = false)]
    private void DiscardCardsForRealServerRpc(bool isPlayer1Choice, ulong newCardDrawnID)
    {
        DiscardCardsForRealClientRpc(isPlayer1Choice, newCardDrawnID);
    }


    [ClientRpc]
    private void DiscardCardsForRealClientRpc(bool requesterWasPlayer1, ulong newCardDrawnID)
    {
        int indexOfCardInHandToRemove = new int();
        Debug.Log("We have started the discardcardsforreal function and we should be player1 = " + requesterWasPlayer1);
        FieldInteractionManager fimScript = GameObject.Find("FieldInteractionManager").GetComponent<FieldInteractionManager>();//gotta set up our script reference
        NetworkObject newCardDrawnNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[newCardDrawnID];//lengthy implementation but hopefully it works
        GameObject newCardDrawn = newCardDrawnNetworkObject.gameObject;
        Vector3 discardPileLocation;
        Vector3 HandAreaLocationToMoveNewCardToWhenDiscardingCurrentHandCard;
        //handling discarding player1 cards
        if (requesterWasPlayer1)
        {
            discardPileLocation = GameObject.FindGameObjectWithTag("Player1Discard").transform.position;
            discardPileLocation += new Vector3(0, .1f, 0);
            foreach (GameObject discardCard in cardsToDiscardFromPlayer1Hand)
            {
                Debug.Log("we are here going through player 1 discard cards and this is player1 sending this = " + requesterWasPlayer1);
                indexOfCardInHandToRemove = ReturnSpecifiedCardInSpecifiedPlayersHandIndex(requesterWasPlayer1, discardCard);//grab the index for reference a little further down if -1 is result, then it isn't in hand and we will just be discarding the new card
                Debug.Log("the indexofcardinhandto remove for player2hand was " + indexOfCardInHandToRemove + " so if it's -1 we should be discarding new card drawn otherwise it's in our hand and we will be replacing it with the newcard drawn");

                discardCard.GetComponent<Card>().StartMoving(discardPileLocation, 1f);
                discardCard.GetComponent<Card>().SetIsInDiscardServerRpc(true);//the card will now be in the discard
            }
            for (int i = 0; i < cardsToDiscardFromPlayer1Hand.Count; i++)//Handle the newCardDrawn moving into the hand
            {
                if (newCardDrawn == cardsToDiscardFromPlayer1Hand[i])//if we discarded the new card there is nothing to do because it was already moved to discard
                {
                    Debug.Log("The new card was apparently the card to discard");
                    break;//nothing to do other than break
                }
                else//if we didn't discard the new card then we need to move it to the location of the card that was chosen instead
                {
                    Debug.Log("We got to the moving newcardtohand because we chose a card already in hand logic step and we are player1 = " + requesterWasPlayer1 + "the index in hand we replaced cards was " + indexOfCardInHandToRemove);

                    if (indexOfCardInHandToRemove > -1)
                    {
                        HandAreaLocationToMoveNewCardToWhenDiscardingCurrentHandCard = fimScript.GrabTargetHandLocation(requesterWasPlayer1, indexOfCardInHandToRemove);//we put the new card where the old one was so this index should work 
                        HandAreaLocationToMoveNewCardToWhenDiscardingCurrentHandCard += new Vector3(0, .1f, 0);
                        newCardDrawn.GetComponent<Card>().StartMoving(HandAreaLocationToMoveNewCardToWhenDiscardingCurrentHandCard, 1f);
                        newCardDrawn.GetComponent<Card>().SetIsInHandServerRpc(true);


                        ReplaceCardInSpecifiedPlayersHandListAtIndex(requesterWasPlayer1, newCardDrawn, indexOfCardInHandToRemove);//needed to wait to update this until cards had moved or they would never move
                    }
                }
            }
        }
        else if (requesterWasPlayer1 == false)
        {

            discardPileLocation = GameObject.FindGameObjectWithTag("Player2Discard").transform.position; Debug.Log(discardPileLocation + " is the location of player2discard and this is player1 sending this = " + requesterWasPlayer1);
            discardPileLocation += new Vector3(0, .1f, 0); Debug.Log(discardPileLocation + " this is the location of player2discard and this is player1 sending this = " + requesterWasPlayer1);
            foreach (GameObject discardCard in cardsToDiscardFromPlayer2Hand)
            {

                Debug.Log("We are here going through discardlist player2 and this is player1 sending this = " + requesterWasPlayer1);
                indexOfCardInHandToRemove = ReturnSpecifiedCardInSpecifiedPlayersHandIndex(requesterWasPlayer1, discardCard);//grab the index for reference a little further down if -1 is result, then it isn't in hand and we will just be discarding the new card
                Debug.Log("the indexofcardinhandto remove for player2hand was " + indexOfCardInHandToRemove + " so if it's -1 we should be discarding new card drawn otherwise it's in our hand and we will be replacing it with the newcard drawn");

                discardCard.GetComponent<Card>().StartMoving(discardPileLocation, 1f);
            }
            for (int i = 0; i < cardsToDiscardFromPlayer2Hand.Count; i++)//Handle the newCardDrawn moving into the hand
            {
                Debug.Log("the count of cards to discard is " + cardsToDiscardFromPlayer2Hand.Count + " and we are on loop " + i);
                if (newCardDrawn == cardsToDiscardFromPlayer2Hand[i])
                {
                    Debug.Log("player2discard discarded the new card drawn");
                    break;
                }
                else//if we didn't discard the new card then we need to move it to the location of the card that was chosen instead
                {
                    if (indexOfCardInHandToRemove > -1)
                    {
                        Debug.Log("We got to the moving newcardtohand because we chose a card already in hand logic step and we are player1 = " + requesterWasPlayer1 + "the index in hand we replaced cards was " + indexOfCardInHandToRemove);
                        //fimScript.UpdateOccupiedHandSpaces(requesterWasPlayer1, true, y, 1);
                        HandAreaLocationToMoveNewCardToWhenDiscardingCurrentHandCard = fimScript.GrabTargetHandLocation(requesterWasPlayer1, indexOfCardInHandToRemove);////we put the new card where the old one was so this index should work 
                        HandAreaLocationToMoveNewCardToWhenDiscardingCurrentHandCard += new Vector3(0, .1f, 0);
                        newCardDrawn.GetComponent<Card>().StartMoving(HandAreaLocationToMoveNewCardToWhenDiscardingCurrentHandCard, 1f);

                        ReplaceCardInSpecifiedPlayersHandListAtIndex(requesterWasPlayer1, newCardDrawn, indexOfCardInHandToRemove);//needed to wait to update this until cards had moved or they would never move
                        Debug.Log("new card drawn " + newCardDrawn);
                    }
                }
            }
        }
    }


    //this gets called from CardButtonHandler script so we wont see it called in here
    public void CanStartDiscardingSelectedPlayersCards(List<GameObject> cardsToDiscard, bool requesterWasPlayer1)
    {
        Debug.Log("We got to the game Managers can start discarding selectedplayerscards function and the requester was player1? = " + requesterWasPlayer1 + " And we have this many cards to discard: " + cardsToDiscard.Count);
        List<ulong> cardsToDiscardIDs = new List<ulong>();
        foreach (GameObject card in cardsToDiscard)//get our list of networkids so we can find these objects in our serverrpc later
        {
            NetworkObject networkObject = card.GetComponent<NetworkObject>();
            ulong networkObjectId = networkObject.NetworkObjectId;
            cardsToDiscardIDs.Add(networkObjectId);
            Debug.Log("the network id is " + networkObjectId + "the count of ids is " + cardsToDiscardIDs.Count);
        }
        if (requesterWasPlayer1)
        {

            if (IsHost)//we only want player1 to call the serverrpc
            {
                Debug.Log("player 1 requested discarupdateserverrpc");
                RequestUpdateCardsToDiscardFromSelectedPlayerHandServerRpc(requesterWasPlayer1, cardsToDiscardIDs[0]);//this may need unreversed
                StartCoroutine(WaitToServerRpcTemp(requesterWasPlayer1, true));// we did start doing discard

            }
        }
        else if (requesterWasPlayer1 == false)
        {
            if (!IsHost)//we only want player2 to call the serverrpc
            {
                Debug.Log("player 2 requested discardupdateserverrpc");
                RequestUpdateCardsToDiscardFromSelectedPlayerHandServerRpc(requesterWasPlayer1, cardsToDiscardIDs[0]);
                StartCoroutine(WaitToServerRpcTemp(requesterWasPlayer1, true));// we did start doing discard

            }


        }
    }

    private IEnumerator WaitABitThenRemoveFromSpecifiedCardsToDiscardList(bool requesterWasPlayer1)
    {
        yield return new WaitForSeconds(1f);
        // if (requesterWasPlayer1 && IsHost)
        if (requesterWasPlayer1)
        {
            Debug.Log("We are instead the player1 remove discard cards from p1hand and the count to remove is " + cardsToDiscardFromPlayer1Hand.Count);
            for (int i = cardsToDiscardFromPlayer1Hand.Count - 1; i >= 0; i--)
            {
                cardsToDiscardFromPlayer1Hand.RemoveAt(i);
            }
            Debug.Log("The count of cards to discard from player1hand after cleaning up are: " + cardsToDiscardFromPlayer1Hand.Count);
        }
        // else if (!requesterWasPlayer1 && !IsHost)
        else if (!requesterWasPlayer1)
        {
            Debug.Log("We are instead the player2 remove discard cards from p2hand and the count to remove is " + cardsToDiscardFromPlayer2Hand.Count);
            for (int i = cardsToDiscardFromPlayer2Hand.Count - 1; i >= 0; i--)
            {

                cardsToDiscardFromPlayer2Hand.RemoveAt(i);
            }
            Debug.Log("The count of cards to discard from player2hand after cleaning up are: " + cardsToDiscardFromPlayer2Hand.Count);
        }
    }

    private IEnumerator WaitToServerRpcTemp(bool requesterWasPlayer1, bool newVal)
    {
        yield return new WaitForSeconds(0);
        Debug.Log("We got in here and are player 2 sending this info = " + IsHost);
        RequestDidPlayerDiscardUpdateServerRpc(requesterWasPlayer1, newVal);
        Debug.Log("We got in here and are player 2 sending this info = " + IsHost);
        StartCoroutine(WaitABitThenRemoveFromSpecifiedCardsToDiscardList(requesterWasPlayer1));
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestUpdateCardsToDiscardFromSelectedPlayerHandServerRpc(bool isPlayer1Hand, ulong cardID1)
    {
        UpdateCardsToDiscardFromSelectedPlayerHandClientRpc(isPlayer1Hand, cardID1);
    }

    [ClientRpc]
    private void UpdateCardsToDiscardFromSelectedPlayerHandClientRpc(bool isPlayer1Hand, ulong cardID1)
    {
        if (isPlayer1Hand)
        {
            // foreach (ulong id in cardIDS)
            // {
            NetworkObject newCardDrawnNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardID1];//lengthy implementation but hopefully it works
            GameObject newCardDrawn = newCardDrawnNetworkObject.gameObject;
            Debug.Log("newcardDrawn" + newCardDrawn);
            cardsToDiscardFromPlayer1Hand.Add(newCardDrawn);
            Debug.Log("cardstodiscard" + cardsToDiscardFromPlayer1Hand);
            // }
        }
        if (!isPlayer1Hand)
        {
            // foreach (ulong id in cardIDS)
            // {
            NetworkObject newCardDrawnNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardID1];//lengthy implementation but hopefully it works
            GameObject newCardDrawn = newCardDrawnNetworkObject.gameObject;
            Debug.Log("newcardDrawn" + newCardDrawn);
            cardsToDiscardFromPlayer2Hand.Add(newCardDrawn);
            Debug.Log("cardstodiscard" + cardsToDiscardFromPlayer2Hand);
            // }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestDidPlayerDiscardUpdateServerRpc(bool isPlayer1, bool newVal)
    {
        Debug.Log("We got in here and are player 2 sending this info = " + IsHost);
        Debug.Log("We got in here and are player1 sending this = " + !IsHost);
        if (isPlayer1) // handle player 1 discarding
        {
            didPlayer1Discard.Value = newVal;
            Debug.Log("player1 requested and the new didplayer1discard value was " + didPlayer1Discard.Value);
        }
        else if (!isPlayer1) //handle if its player 2 discarding
        {
            didPlayer2Discard.Value = newVal;
            Debug.Log("player2 requested and the new didplayer2discard value was " + didPlayer2Discard.Value);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void PassRandomDeckIndexServerRpc(int newIndexPassed, int indexToUpdate, bool isPlayer1Deck)
    {
        SetUpPlayerDeckAtIndexRandomlyClientRpc(newIndexPassed, indexToUpdate, isPlayer1Deck);
    }
    [ClientRpc]
    private void SetUpPlayerDeckAtIndexRandomlyClientRpc(int indexPassed, int indexToUpdate, bool isPlayer1Deck)
    {
        if (isPlayer1Deck)
        {
            GameObject temp = player1DeckCards[indexToUpdate];//temp reference to the index gameObject that is about to be replace
            player1DeckCards[indexToUpdate] = player1DeckCards[indexPassed];//replace with value in indexPassed
            player1DeckCards[indexPassed] = temp;//take GameObject that was in indexToUpdate and move it to the one that held the gameobject that replaced this one in indexToUpdate
            if (indexToUpdate == player1DeckCards.Count - 1)
            {
                //move the cards back to the deck location
                Vector3 deckLocation = GameObject.FindGameObjectWithTag("Player1DeckArea").transform.position + new Vector3(0, .55f, 0);
                foreach (GameObject card in player1DeckCards)
                {
                    card.GetComponent<Card>().StartMovingFancy(deckLocation, 2f);
                    deckLocation += new Vector3(0, -.01f, 0);//we go a little lower with each card
                }
            }
        }
        else
        {
            GameObject temp = player2DeckCards[indexToUpdate];//temp reference to the index gameObject that is about to be replace
            player2DeckCards[indexToUpdate] = player2DeckCards[indexPassed];//replace with value in indexPassed
            player2DeckCards[indexPassed] = temp;//take GameObject that was in indexToUpdate and move it to the one that held the gameobject that replaced this one in indexToUpdate
            if (indexToUpdate == player2DeckCards.Count - 1)
            {
                //move the cards back to the deck location
                Vector3 deckLocation = GameObject.FindGameObjectWithTag("Player2DeckArea").transform.position + new Vector3(0, .55f, 0);
                foreach (GameObject card in player2DeckCards)
                {
                    card.GetComponent<Card>().StartMovingFancy(deckLocation, 2f);
                    deckLocation += new Vector3(0, -.01f, 0);//we go a little lower with each card
                }
            }
        }
    }

    private IEnumerator WaitForSecondsThenRescrambleDeck(bool reshufflePlayer1)
    {
        yield return new WaitForSeconds(1.5f);//wait for and second and a half a second then reshuffle deck
        ReShuffleDeck(reshufflePlayer1);
    }


    private void ReShuffleDeck(bool reshufflePlayer1)
    {
        if (reshufflePlayer1 && IsHost)//have player 1 shuffle deck
        {
            int deckCount = player1DeckCards.Count;
            // Spit out random numbers in the count range and update both clients so they get the same result
            for (int i = 0; i < deckCount; i++)
            {
                // Swap the current element with a random element
                int randomIndex = UnityEngine.Random.Range(0, deckCount);
                PassRandomDeckIndexServerRpc(randomIndex, i, true);

            }
        }
        if (!reshufflePlayer1 && !IsHost)// have player 2 shuffle deck
        {
            int deckCount = player2DeckCards.Count;
            // Spit out random numbers in the count range and update both clients so they get the same result
            for (int i = 0; i < deckCount; i++)
            {
                // Swap the current element with a random element
                int randomIndex = UnityEngine.Random.Range(0, deckCount);
                PassRandomDeckIndexServerRpc(randomIndex, i, false);

            }
        }
    }


    List<GameObject> AllCards = new List<GameObject>();
    public GameObject[] FindAllCardObjects()
    {
        if (AllCards.Count > 100)
        {
            // Debug.Log("The count of all cards in the game is currently " + AllCards.Count);
            return AllCards.ToArray(); 
        }
        else
        {
            foreach (GameObject card in GameObject.FindGameObjectsWithTag("Card"))
            {
                AllCards.Add(card);
            }
            return AllCards.ToArray();
        }
        // Find all GameObjects with the tag "card"
        // return GameObject.FindGameObjectsWithTag("Card");
    }

    public int FindAllCardsInPlayersDiscardCount(bool checkingPlayer1Discard)
    {
        int totalCount = 0;
        foreach (GameObject card in FindAllCardObjects())
        {
            if (checkingPlayer1Discard && card.GetComponent<Card>().GrabIsPlayer1Card() && card.GetComponent<Card>().GrabIsInDiscard())//player 1 discard checks
            {
                totalCount += 1;
            }
            if (!checkingPlayer1Discard && !card.GetComponent<Card>().GrabIsPlayer1Card() && card.GetComponent<Card>().GrabIsInDiscard())//player 2 discard checks
            {
                totalCount += 1;
            }
        }
        return totalCount;
    }

    public GameObject[] FindAllCardObjectsBeingChecked()
    {
        List<GameObject> cardsBeingChecked = new List<GameObject>();
        foreach (GameObject card in GameObject.FindGameObjectsWithTag("Card"))
        {
            if (card.GetComponent<Card>().GrabIsBeingChecked())
            {
                cardsBeingChecked.Add(card);
            }
        }
        return cardsBeingChecked.ToArray();
    }
    [ServerRpc(RequireOwnership = false)]
    private void UpdateDiscardUIServerRpc()
    {
        UpdateDiscardUIClientRpc();
    }
    [ClientRpc]
    private void UpdateDiscardUIClientRpc()
    {
        int totalDiscard = 0;
        int totalEntityDiscard = 0;
        int totalWeaponDiscard = 0;
        int totalSpellDiscard = 0;
        foreach (GameObject card in FindAllCardObjects())
        {
            Card cardScript = card.GetComponent<Card>();
            if (cardScript.GrabIsPlayer1Card() == IsHost && cardScript.GrabIsInDiscard())//we have a card that is ours in discard
            {
                totalDiscard += 1;//automatically increase total by one
                if (cardScript.GrabIsWeapon()) { totalWeaponDiscard += 1; }
                else if (cardScript.GrabIsSpell()) { totalSpellDiscard += 1; }
                else if (cardScript.GrabIsEntity()) { totalEntityDiscard += 1; }
            }
        }
        //go to our UIManager now and update
        uiManagerScript.UpdateDiscardInfo(totalDiscard, totalEntityDiscard, totalWeaponDiscard, totalSpellDiscard);
    }

   
    
    [ClientRpc]
    private void CheckForAndDiscardEquippedWeaponsClientRpc(bool turnEnderWasPlayer1)
    {
        StartCoroutine(CheckAndDiscardWeapons(turnEnderWasPlayer1));
    }
    //use when activating leader abilities
    public bool VerifyWeaponIsEquippedToThisEntityOrLeader(GameObject cardToCheck)
    {
        GameObject[] weapons = FindAllWeaponsEquippedToTargetCard(cardToCheck);
        if (weapons.Length >= 1) { return true; }
        return false;
    }

    private IEnumerator CheckAndDiscardWeapons(bool turnEnderWasPlayer1)
    {
        GameObject[] cards = FindAllCardObjects();

        foreach (GameObject weapon in cards)
        {
            // Check to make sure it is a weapon and is equipped
            if (weapon.GetComponent<Card>().GrabIsWeapon() && weapon.GetComponent<Card>().GrabWeaponIsEquipped())
            {
                NetworkObject cardNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[weapon.GetComponent<Card>().GrabIdOfCardEquippedTo()];
                GameObject cardEquippedTo = cardNetworkObject.gameObject;
                int cardEquippedToAttackModifierValue = cardEquippedTo.GetComponent<Card>().GrabAttackModifier();
                int expectedAttackModifierValue = cardEquippedToAttackModifierValue - weapon.GetComponent<Card>().GrabWeaponAttack();

                int cardTotalAttack = cardEquippedTo.GetComponent<Card>().GrabTotalAttack();
                //remove alley attack abil from leaders when unequipping stormglass daggers
                if (weapon.GetComponent<Card>().GrabCardName() == "Stormglass Daggers" && cardEquippedTo.GetComponent<Card>().GrabIsLeader()) { cardEquippedTo.GetComponent<Card>().SetHasAlleyAttackAbilityServerRpc(false); }
                //remove monk staff of warding leadercombatarmor
                if (weapon.GetComponent<Card>().GrabCardName() == "Monk Staff of Warding" && cardEquippedTo.GetComponent<Card>().GrabIsLeader())
                { cardEquippedTo.GetComponent<Card>().SetLeaderCombatArmorStatServerRpc(cardEquippedTo.GetComponent<Card>().GrabLeaderCombatArmorStat() - 1); }
                //remove the temporary shock ability granted by lightning kanabo
                if (weapon.GetComponent<Card>().GrabCardName() == "Lightning Kanabō") { cardEquippedTo.GetComponent<Card>().SetHasShockedAbilityServerRpc(false); }
                // if(weapon.GetComponent<Card>().GrabCardName() == "")
                int cardExpectedTotalAttackAfterMods = cardTotalAttack - expectedAttackModifierValue;

                if (weapon.GetComponent<Card>().GrabIsPlayer1Card() && turnEnderWasPlayer1)
                {
                    if (IsHost) // Host or player 1 can call these functions
                    {
                        weapon.GetComponent<Card>().SetIsEquippedWeaponServerRpc(false);
                        weapon.GetComponent<Card>().SetIsInDiscardServerRpc(true);
                        weapon.GetComponent<Card>().RemoveStatBoostOnWeaponDestroyedOrUnequipped();
                        weapon.GetComponent<Card>().SetIdOfCardEquippedToServerRpc(100000);
                    }
                    Vector3 targetPosition = GameObject.Find("Player1DiscardArea").transform.position;
                    weapon.GetComponent<Card>().RequestStartMovingServerRpc(targetPosition, .5f);
                    // weapon.GetComponent<Card>().StartMoving(targetPosition, .5f);
                    // yield return StartCoroutine(WaitTilStatUpdated(cardEquippedTo, cardExpectedTotalAttackAfterMods));
                    yield return new WaitForSeconds(.1f);

                }
                else if (!weapon.GetComponent<Card>().GrabIsPlayer1Card() && !turnEnderWasPlayer1)
                {
                    if (IsClient)
                    {
                        weapon.GetComponent<Card>().SetIsEquippedWeaponServerRpc(false);
                        weapon.GetComponent<Card>().SetIsInDiscardServerRpc(true);
                        weapon.GetComponent<Card>().RemoveStatBoostOnWeaponDestroyedOrUnequipped();
                        weapon.GetComponent<Card>().SetIdOfCardEquippedToServerRpc(100000);
                    }
                    Vector3 targetPosition = GameObject.Find("Player2DiscardArea").transform.position;
                    weapon.GetComponent<Card>().RequestStartMovingServerRpc(targetPosition, .5f);
                    // yield return StartCoroutine(WaitTilStatUpdated(cardEquippedTo, cardExpectedTotalAttackAfterMods));
                    yield return new WaitForSeconds(.1f);
                    // weapon.GetComponent<Card>().StartMoving(targetPosition, .5f);

                }
            }

        }
        StartCoroutine(WaitABitThenUpdateHealthAndAttackForEveryone());
    }


    

    private IEnumerator WaitABitThenUpdateHealthAndAttackForEveryone()
    {
        yield return new WaitForSeconds(.1f);//this should cover up to 
        RequestHealthAndAttackResetForEveryoneServerRpc();
        
        
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestHealthAndAttackResetForEveryoneServerRpc()
    {
        ResetAllEntitiesHealthToMaxClientRpc();
        ResetAllEntitiesAndLeadersAttackToBaseClientRpc();
    }

    







    [ClientRpc]
    private void CheckForAndActivateEndOfTurnabilitiesClientRpc(bool turnEnderWasPlayer1)
    {
        GameObject[] cards = FindAllCardObjects();
        foreach (GameObject card in cards)
        {
            Card cardScript = card.GetComponent<Card>();//so i don't have to type it out over and over
            if (turnEnderWasPlayer1 && cardScript.GrabIsPlayer1Card() && cardScript.GrabHasEndOfYourTurnAbility())
            {
                //run ability function
            }
            else if (turnEnderWasPlayer1 == false && cardScript.GrabIsPlayer1Card() == false && cardScript.GrabHasEndOfYourTurnAbility())
            {
                //run ability function
            }
        }
    }
    [ClientRpc]
    private void CheckForAndActivateStartOfTurnAbilitiesClientRpc(bool turnEnderWasPlayer1)
    {
        GameObject[] cards = FindAllCardObjects();
        foreach (GameObject card in cards)
        {
            Card cardScript = card.GetComponent<Card>();//so i don't have to type it out over and over
            if (turnEnderWasPlayer1 && cardScript.GrabIsPlayer1Card() && cardScript.GrabHasEndOfYourTurnAbility())
            {
                //run ability function
            }
            else if (turnEnderWasPlayer1 == false && cardScript.GrabIsPlayer1Card() == false && cardScript.GrabHasEndOfYourTurnAbility())
            {
                //run ability function
            }
        }
    }

    [ClientRpc] //basically anything that goes away at the end of the turn needs to get removed
    private void CheckForAndRemoveOneTurnAbilitiesClientRpc(bool turnEnderWasPlayer1)
    {
        GameObject[] cards = FindAllCardObjects();
        foreach (GameObject card in cards)
        {
            Card cardScript = card.GetComponent<Card>();//so i don't have to type it out over and over
            if (turnEnderWasPlayer1 && cardScript.GrabIsPlayer1Card())
            {
                if (cardScript.GrabIsLeader()) { cardScript.SetLeaderCombatArmorStatServerRpc(0); }//reset it to zero at end of turn
                //handle cleanup
                if (cardScript.GrabIsFrozen()) { cardScript.SetIsFrozenServerRpc(false); }//frozen ends when the other players turn starts again
                //this may change in the future but for now anyone with shock will lose it at the end of their turn
                // if (cardScript.GrabHasShockedAbility()) { cardScript.SetHasShockedAbilityServerRpc(false); }
                // if (cardScript.GrabHasFrozenAbility()) { cardScript.SetHasFrozenAbilityServerRpc(false); }
                // if (cardScript.GrabHasAlleyAttackAbility() && cardScript.GrabIsLeader()) { cardScript.SetHasAlleyAttackAbilityServerRpc(false); }//right now only leaders can get alley attack from equipment so this is fine
            }
            else if (turnEnderWasPlayer1 == false && cardScript.GrabIsPlayer1Card() == false)
            {
                if (cardScript.GrabIsLeader()) { cardScript.SetLeaderCombatArmorStatServerRpc(0); }//reset it to zero at end of turn
                //handle cleanup
                if (cardScript.GrabIsFrozen()) { cardScript.SetIsFrozenServerRpc(false); }//frozen ends when the other players turn starts again
                //this may change in the future but for now anyone with shock or frozen ability will lose it at the end of their turn
                // if (cardScript.GrabHasShockedAbility()) { cardScript.SetHasShockedAbilityServerRpc(false); }
                // if (cardScript.GrabHasFrozenAbility()) { cardScript.SetHasFrozenAbilityServerRpc(false); }
                // if(cardScript.GrabHasAlleyAttackAbility() && cardScript.GrabIsLeader()){ cardScript.SetHasAlleyAttackAbilityServerRpc(false); }//right now only leaders can get alley attack from equipment so this is fine
            }
        }
    }

    [ClientRpc] //basically anything that goes away at the end of the turn needs to get removed
    private void CheckForAndUpdateTappedAndSummoningSicknessClientRpc(bool turnEnderWasPlayer1)
    {
        
        GameObject[] cards = FindAllCardObjects();
        foreach (GameObject card in cards)
        {
            Card cardScript = card.GetComponent<Card>();//so i don't have to type it out over and over
            if (turnEnderWasPlayer1 && cardScript.GrabIsPlayer1Card() && (cardScript.GrabIsInAlley() || cardScript.GrabIsInGarden() || cardScript.GrabIsLeader() || cardScript.GrabIsGate()))
            {
                cardScript.SetWasPlayedThisTurnServerRpc(false);//it was no longer played on this turn
                cardScript.SetHasSummoningSicknessServerRpc(false);// our turn is over so we no longer have summoning sickness to deal with
                cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(false); // our turn is over so we no longer highlight to show cards that can attack

            }
            else if (turnEnderWasPlayer1 == false && cardScript.GrabIsPlayer1Card() == false && (cardScript.GrabIsInAlley() || cardScript.GrabIsInGarden() || cardScript.GrabIsLeader() || cardScript.GrabIsGate()))
            {
                cardScript.SetWasPlayedThisTurnServerRpc(false);//it was no longer played on this turn
                cardScript.SetHasSummoningSicknessServerRpc(false);// our turn is over so we no longer have summoning sickness to deal with
                cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(false); // our turn is over so we no longer highlight to show cards that can attack

            }
            if (cardScript.GrabIsInAlley() || cardScript.GrabIsInGarden())
            {
                cardScript.SetHasSummoningSicknessServerRpc(false);// no matter who ends the turn summoning sickness should end when turn state changes from one player to the next
                cardScript.SetWasPlayedThisTurnServerRpc(false);
            }


            if (turnEnderWasPlayer1 && cardScript.GrabIsPlayer1Card() == false && cardScript.GrabIsUntapped() == false &&
                ((cardScript.GrabIsEntity() && (cardScript.GrabIsInAlley() || cardScript.GrabIsInGarden())) || cardScript.GrabIsLeader() || cardScript.GrabIsGate()))//if player 2 is starting their turn
            {
                Debug.Log("player 1 ended the turn so we should be untapping and rotating player 2 cards in this case " + cardScript.GrabCardName());
                // card.gameObject.transform.Rotate(new Vector3(0, 90, 0));
                if (!IsHost)
                {
                    if (cardScript.GrabIsShocked()) { cardScript.SetIsShockedServerRpc(false); Debug.Log("The card will no longer be shocked " + cardScript.GrabCardName()); }
                    else
                    {
                        if (cardScript.GrabIsInDiscard() == false)
                        {
                            cardScript.RequestStartRotatingServerRpc();
                        }
                        //need to start rotating before we change the untapped value
                        cardScript.SetIsUntappedServerRpc(true);
                        if (!cardScript.GrabIsFrozen()) { cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(true); }
                    }
                }
            }
            else if (turnEnderWasPlayer1 && cardScript.GrabIsPlayer1Card() == false && cardScript.GrabIsUntapped() == true)//if player 2 is starting their turn
            {
                if (!cardScript.GrabIsFrozen() && ((cardScript.GrabIsEntity() && (cardScript.GrabIsInAlley() || cardScript.GrabIsInGarden())) || cardScript.GrabIsLeader() || cardScript.GrabIsGate())) { cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(true); }
            }



            if (turnEnderWasPlayer1 == false && cardScript.GrabIsPlayer1Card() == true && cardScript.GrabIsUntapped() == false &&
                 ((cardScript.GrabIsEntity() && (cardScript.GrabIsInAlley() || cardScript.GrabIsInGarden())) || cardScript.GrabIsLeader() || cardScript.GrabIsGate()))//if player 1 is starting their turn
            {
                Debug.Log("player 2 ended the turn so we should be untapping and rotating player 1 cards in this case " + cardScript.GrabCardName());
                if (!IsHost)
                {
                    if (cardScript.GrabIsShocked()) { cardScript.SetIsShockedServerRpc(false); Debug.Log("The card will no longer be shocked " + cardScript.GrabCardName()); }
                    else
                    {
                        if (cardScript.GrabIsInDiscard() == false)
                        {
                            cardScript.RequestStartRotatingServerRpc();
                        }
                        // // need to start rotating before we change the untapped value
                        cardScript.SetIsUntappedServerRpc(true);
                        if (!cardScript.GrabIsFrozen()) { cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(true); }
                    }
                }
            }
            else if (turnEnderWasPlayer1 == false && cardScript.GrabIsPlayer1Card() == true && cardScript.GrabIsUntapped() == true)// if player 1 is starting their turn
            {
                if (!cardScript.GrabIsFrozen() && ((cardScript.GrabIsEntity() && (cardScript.GrabIsInAlley() || cardScript.GrabIsInGarden())) || cardScript.GrabIsLeader() || cardScript.GrabIsGate())) { cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(true); }
            }
        }
    }
    
    [ClientRpc]
    private void UpdateAllOncePerTurnAbiltiiesClientRpc()
    {
        if (IsHost)
        {
            GameObject[] cards = FindAllCardObjects();
            foreach (GameObject card in cards)
            {
                if (card.GetComponent<Card>().GrabUsedOncePerTurnAbility() == true)
                {
                    card.GetComponent<Card>().SetUsedOncePerTurnAbilityServerRpc(false);
                    Debug.Log("We updated a card that had used its once per turn ability " + card.GetComponent<Card>().GrabCardName());
                }
            }
        }
    }



    [ServerRpc(RequireOwnership = false)]
    public void RequestUpdatePlayerTurnServerRpc(bool turnEnderWasPlayer1)// takes in which player reuqested the update and tells the clients to run their function to update player turn data, turn info text and action button text
    {
        player1EntitiesPlayedThisTurn.Value = 0;//reset to zero at turn end
        player2EntitiesPlayedThisTurn.Value = 0;//reset to zero at turn end
        bool newTurnBool = !isPlayer1Turn;
        // if (IsOwner)
        // {
            // Notify all clients about the turn change
            UpdatePlayerTurnClientRpc(newTurnBool, turnEnderWasPlayer1);
            //handle logic for removing weapons
            CheckForAndDiscardEquippedWeaponsClientRpc(turnEnderWasPlayer1); // inside of here we are also going to do the final checks and resets for health and attack stats returning to their base
            //Handle removing any effects that should be disabled at the end of a players turn and at the start of the other players turn
            CheckForAndRemoveTemporaryEffectsAtStartAndEndTurnForEachPlayersCardsClientRpc(isPlayer1Turn,turnEnderWasPlayer1);
            //handle end of turn ability activations
            CheckForAndActivateEndOfTurnabilitiesClientRpc(turnEnderWasPlayer1);
            //handle start of turn ability activations
            CheckForAndActivateStartOfTurnAbilitiesClientRpc(turnEnderWasPlayer1);
            //handle cleanup of ability effects that only last one turn
            CheckForAndRemoveOneTurnAbilitiesClientRpc(turnEnderWasPlayer1);
            //handle removing summoning sickness, removing wasplayedthis turn, and untapping cards of player whose turn is starting
            CheckForAndUpdateTappedAndSummoningSicknessClientRpc(turnEnderWasPlayer1);
            //handle updating card abilities that are once per turn uses so they can be used again
            UpdateAllOncePerTurnAbiltiiesClientRpc();
            
        // }
    }
    [ClientRpc]
    private void CheckForAndRemoveTemporaryEffectsAtStartAndEndTurnForEachPlayersCardsClientRpc(bool isPlayer1TurnValue, bool turnEnderWasPlayer1)
    {
        List<GameObject> Player1Cards = new List<GameObject>();
        List<GameObject> Player2Cards = new List<GameObject>();
        foreach (GameObject card in FindAllCardObjects())
        {
            if (card.GetComponent<Card>().GrabIsPlayer1Card())//if we are host aka player1 set up the list
            {
                Player1Cards.Add(card);
            }
            else if (card.GetComponent<Card>().GrabIsPlayer1Card() == false)//if we are not host aka player2 set up the list
            {
                Player2Cards.Add(card);
            }
        }
        
        if (IsHost && isPlayer1TurnValue && !turnEnderWasPlayer1)//Handle start of turn for player 1 aka after player 2 ends the turn
        {
            Debug.Log("the player1 start of turn was ran and the values for isplayer1turn and turnenderwasplayer1 are " + isPlayer1TurnValue + ", " + turnEnderWasPlayer1);
            foreach (GameObject card in Player1Cards)
            {
                Card cardScript = card.GetComponent<Card>();
                if (cardScript.GrabIsEntity() && (cardScript.GrabIsInGarden() || cardScript.GrabIsInAlley()) || cardScript.GrabIsLeader())
                {
                    cardScript.SetHasTempCardEffectDmgNullifierAbilityServerRpc(false); Debug.Log("Player 1 at start of turn removed temp card dmg nullifer from " + cardScript.GrabCardName());
                }
            }
        }
        else if (IsHost && !isPlayer1TurnValue && turnEnderWasPlayer1)//Handle end of turn for player 1 aka after player 1 ends the turn
        {
            Debug.Log("the player1 end of turn was ran and the values for isplayer1turn and turnenderwasplayer1 are " + isPlayer1TurnValue + ", " + turnEnderWasPlayer1);
            foreach (GameObject card in Player1Cards)
            {
                Card cardScript = card.GetComponent<Card>();
            }
        }
        else if (!IsHost && !isPlayer1TurnValue && turnEnderWasPlayer1)//Handle start of turn for player 2 aka after player 1 ends the turn
        {
            Debug.Log("the player2 start of turn was ran and the values for isplayer1turn and turnenderwasplayer1 are " + isPlayer1TurnValue + ", " + turnEnderWasPlayer1);
            foreach (GameObject card in Player2Cards)
            {
                Card cardScript = card.GetComponent<Card>();
                if (cardScript.GrabIsEntity() && (cardScript.GrabIsInGarden() || cardScript.GrabIsInAlley()) || cardScript.GrabIsLeader())
                {
                    cardScript.SetHasTempCardEffectDmgNullifierAbilityServerRpc(false); Debug.Log("Player 2 at start of turn removed temp card dmg nullifer from " + cardScript.GrabCardName());
                }
            }
        }
        else if (!IsHost && isPlayer1TurnValue && !turnEnderWasPlayer1)//Handle end of turn for player 2 aka after player 2 ends the turn
        {
            Debug.Log("the player2 end of turn was ran and the values for isplayer1turn and turnenderwasplayer1 are " + isPlayer1TurnValue + ", " + turnEnderWasPlayer1);
            foreach (GameObject card in Player2Cards)
            {
                Card cardScript = card.GetComponent<Card>();
                
            }
        }
    }


    [ClientRpc]
    private void UpdatePlayerTurnClientRpc(bool isPlayer1TurnValue, bool turnEnderWasPlayer1)
    {
        isPlayer1Turn = isPlayer1TurnValue;
        StartCoroutine(HandleHighlightingCardsInHandAndField(.1f));
        Debug.Log("Updating player turn on client. It is now Player1's turn: " + isPlayer1TurnValue);
        // Find the UIManager in the local scene
        GameObject myUIManager = GameObject.Find("UIManager");

        if (myUIManager != null)
        {
            // Get the script attached to the GameObject
            uiManagerScript = myUIManager.GetComponent<UIManager>();

            if (uiManagerScript != null)
            {
                Debug.Log("Successfully retrieved the script from the GameObject.");
                uiManagerScript.UpdateTurnStateObjectText(isPlayer1TurnValue);
                //handle the seperate players action button text update here 
                if (turnEnderWasPlayer1 && !IsHost)//if player1 ended the turn and we are not the host therefore player 2 change our action text for starting our turn
                {
                    uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Draw Card";
                    uiManagerScript.ResetLastSelectedForDefendingPlayerServerRpc(false);
                    abilitiesManager.RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, true, true);//dont let player do anything but draw until they have drawn
                    abilitiesManager.RequestSetActivationZoneCoverActiveStatusServerRpc(true);

                }
                else if (turnEnderWasPlayer1 == false && IsHost)//If player 2 ended the turn and we are the host therefore player 1 change our action text for starting our turn
                {
                    uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Draw Card";
                    uiManagerScript.ResetLastSelectedForDefendingPlayerServerRpc(true);
                    abilitiesManager.RequestSetCardCoversActiveStatusServerRpc(false, true, true, false, false, false);//dont let player do anything but draw until they have drawn
                    abilitiesManager.RequestSetActivationZoneCoverActiveStatusServerRpc(true);
                }

            }
            else
            {
                Debug.LogError("MyScript component not found on the GameObject.");
            }
        }
        else
        {
            Debug.LogError("UIManager GameObject not found in the scene.");
        }
    }
    public IEnumerator HandleEndTurnAbilitiesChecks(bool turnEnderWasPlayer)
    {
        if ((turnEnderWasPlayer && IsHost) || (!turnEnderWasPlayer && !IsHost))
        {
            Debug.Log("we are starting handling end turn and we are host = " + IsHost);
            yield return StartCoroutine(abilitiesManager.WhenEndOfYourTurnAbilityChecks(turnEnderWasPlayer));
        }
    }


    [ClientRpc]
    private void ResetAllEntitiesHealthToMaxClientRpc()
    {
        if (IsHost)
        {
             NetworkObject[] networkObjects = FindObjectsByType<NetworkObject>(FindObjectsSortMode.None);

            foreach (NetworkObject networkObject in networkObjects)
            {
                // Check if the GameObject has the "Card" tag
                if (networkObject.CompareTag("Card"))
                {
                    // Try to get the Card component
                    Card cardComponent = networkObject.GetComponent<Card>();
                    if (cardComponent != null)
                    {
                        // if not leader and is entity in alley or garden run function to reset health to max or base health if health was lower than it
                        if (cardComponent.GrabIsLeader() == false && cardComponent.GrabIsEntity() && (cardComponent.GrabIsInAlley() || cardComponent.GrabIsInGarden()))
                        {
                            cardComponent.SetHealthModifierServerRpc(0);//our modifier should reset at the end of every turn at least until i have to update it because of another cards effects
                            cardComponent.ResetHealthForStartOfTurn();
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"NetworkObject {networkObject.name} has the Card tag but no Card component.");
                    }
                }
            }
        }
    }

    [ClientRpc]
    private void ResetAllEntitiesAndLeadersAttackToBaseClientRpc()
    {
        if (IsHost)
        {
             NetworkObject[] networkObjects = FindObjectsByType<NetworkObject>(FindObjectsSortMode.None);

            foreach (NetworkObject networkObject in networkObjects)
            {
                // Check if the GameObject has the "Card" tag
                if (networkObject.CompareTag("Card"))
                {
                    // Try to get the Card component
                    Card cardComponent = networkObject.GetComponent<Card>();
                    if (cardComponent != null)
                    {
                        // if not leader and is entity in alley or garden run function to reset health to max or base health if health was lower than it
                        if (cardComponent.GrabIsLeader() || cardComponent.GrabIsEntity() && (cardComponent.GrabIsInAlley() || cardComponent.GrabIsInGarden()))
                        {
                            cardComponent.SetAttackModifierServerRpc(0);//reset to zero
                            cardComponent.SetTotalAttackServerRpc(cardComponent.GrabBaseAttack() + cardComponent.GrabConstantAttackModifier());//reset back to base attack
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"NetworkObject {networkObject.name} has the Card tag but no Card component.");
                    }
                }
            }
        }
    }

    public IEnumerator DiscardDeckCards(bool isPlayer1Discarding, int cardsToDiscard)
    {
        Vector3 discardLocation = isPlayer1Discarding ? GameObject.Find("Player1DiscardArea").transform.position : GameObject.Find("Player2DiscardArea").transform.position; 
        RequestCheckDeckCardsServerRpc(cardsToDiscard, isPlayer1Discarding);
        yield return new WaitForSeconds(2f);
        foreach (GameObject card in FindAllCardObjectsBeingChecked())
        {
            card.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);
            card.GetComponent<Card>().SetIsInDiscardServerRpc(true);
            card.GetComponent<Card>().RequestStartMovingServerRpc(discardLocation, .5f);
            yield return new WaitForSeconds(.1f);
        }
    }

    public GameObject FindAndGrabLeaderCards(bool searchingForPlayer1Leader)
    {
        // Find all NetworkObject instances in the scene
        NetworkObject[] networkObjects = FindObjectsByType<NetworkObject>(FindObjectsSortMode.None);

        //find and set our player1 and player2 leader cards
        foreach (NetworkObject networkObject in networkObjects)
        {
            if (networkObject.GetComponent<Card>() && networkObject.GetComponent<Card>().GrabIsLeader() && networkObject.GetComponent<Card>().GrabIsPlayer1Card() && searchingForPlayer1Leader)
            {
                GameObject player1LeaderCard = networkObject.gameObject;
                return player1LeaderCard;
            }
            else if (networkObject.GetComponent<Card>() && networkObject.GetComponent<Card>().GrabIsLeader() && networkObject.GetComponent<Card>().GrabIsPlayer1Card() == false && searchingForPlayer1Leader == false)
            {
                GameObject player2LeaderCard = networkObject.gameObject;
                return player2LeaderCard;
            }
        }
        Debug.LogError("We did not find a leader card for player1 or player2 depending on which we were searching for. this should not happen though");
        return null;//this shouldn't happen
    }
    
    public GameObject[] FindAllWeaponsInDiscard(bool searchingforPlayer1Entities)
    {
        NetworkObject[] networkObjects = FindObjectsByType<NetworkObject>(FindObjectsSortMode.None);
        List<GameObject> filteredList = new List<GameObject>();
        foreach (NetworkObject networkObject in networkObjects)
        {
            if (networkObject.GetComponent<Card>() != null && ( searchingforPlayer1Entities && networkObject.GetComponent<Card>().GrabIsPlayer1Card() || searchingforPlayer1Entities == false && networkObject.GetComponent<Card>().GrabIsPlayer1Card() == false ))
            {


                // Debug.Log(networkObject.GetComponent<Card>());
                if(networkObject.GetComponent<Card>().GrabIsWeapon() && networkObject.GetComponent<Card>().GrabIsInDiscard())
                {
                        // Debug.Log("we found a card that should be added to our filtered list");
                        filteredList.Add(networkObject.gameObject);
                        // Debug.Log("we added a card to the filteredlist");
                    
                }
            }
        }
        // Debug.Log("our filtered list is: " + filteredList);
        // Debug.Log("our filtered list contains: " + filteredList.Count + " items");
        return filteredList.ToArray();
    }

    public bool EntityWithXCostOrMoreOrLessExists(int targetCost, bool canBeLower, bool canBeHigher, bool searchingforPlayer1Entities, bool searchingAlley, bool searchingGarden, bool searchingDeck, bool searchingHand, bool searchingDiscard)
    {
        GameObject[] targetEntities = FindAllEntitiesInTargetArea(searchingforPlayer1Entities, searchingAlley, searchingGarden, searchingDeck, searchingHand, searchingDiscard);
        foreach (GameObject entity in targetEntities)
        {
            if ((canBeLower && entity.GetComponent<Card>().GrabIkzCost() <= targetCost) || (canBeHigher && entity.GetComponent<Card>().GrabIkzCost() >= targetCost) || (!canBeHigher && !canBeLower && entity.GetComponent<Card>().GrabIkzCost() == targetCost))
            {
                return true;
            }

        }
        return false;
    }

    //finds all entities in a target or group of target zones and returns an array of them
    public GameObject[] FindAllEntitiesInTargetArea(bool searchingforPlayer1Entities, bool searchingAlley, bool searchingGarden, bool searchingDeck, bool searchingHand, bool searchingDiscard)
    {
        NetworkObject[] networkObjects = FindObjectsByType<NetworkObject>(FindObjectsSortMode.None);
        List<GameObject> filteredList = new List<GameObject>();
        foreach (NetworkObject networkObject in networkObjects)
        {
            if (networkObject.GetComponent<Card>() != null && ((searchingforPlayer1Entities && networkObject.GetComponent<Card>().GrabIsPlayer1Card() && networkObject.GetComponent<Card>().GrabIsEntity()) ||
                (searchingforPlayer1Entities == false && networkObject.GetComponent<Card>().GrabIsPlayer1Card() == false && networkObject.GetComponent<Card>().GrabIsEntity())))
            {


                // Debug.Log(networkObject.GetComponent<Card>());
                // Debug.Log("the card is in the garden = " + networkObject.GetComponent<Card>().GrabIsInGarden());
                if (searchingAlley && networkObject.GetComponent<Card>().GrabIsInAlley() || searchingGarden && networkObject.GetComponent<Card>().GrabIsInGarden() || searchingDeck && networkObject.GetComponent<Card>().GrabIsInDeck() ||
                    searchingHand && networkObject.GetComponent<Card>().GrabIsInHand() || searchingDiscard && networkObject.GetComponent<Card>().GrabIsInDiscard())
                {
                    // Debug.Log("we found a card that should be added to our filtered list");
                    filteredList.Add(networkObject.gameObject);
                    // Debug.Log("we added a card to the filteredlist");

                }
            }
        }
        // Debug.Log("our filtered list is: " + filteredList);
        // Debug.Log("our filtered list contains: " + filteredList.Count + " items");
        return filteredList.ToArray();
    }

    public int GetCountOfAllEntitiesInTargetArea(bool searchingforPlayer1Entities, bool searchingAlley, bool searchingGarden, bool searchingDeck, bool searchingHand, bool searchingDiscard)
    {
        int count = FindAllEntitiesInTargetArea(searchingforPlayer1Entities, searchingAlley, searchingGarden, searchingDeck, searchingHand, searchingDiscard).Length;
        return count;
    }
    
    public Vector3 GetEmptyFieldLocation(bool searchingforPlayer1Entities, bool searchingAlley, bool searchingGarden)
    {
        GameObject[] cardsInPlayersLocation = FindAllEntitiesInTargetArea(searchingforPlayer1Entities, searchingAlley, searchingGarden, false, false, false);
        GameObject[] fieldLocations;

        if (searchingAlley && searchingforPlayer1Entities)
        {
            fieldLocations = GameObject.FindGameObjectsWithTag("Player1AlleyArea");
        }
        else if (searchingAlley && !searchingforPlayer1Entities)
        {
            fieldLocations = GameObject.FindGameObjectsWithTag("Player2AlleyArea");
        }
        else if (searchingGarden && searchingforPlayer1Entities)
        {
            fieldLocations = GameObject.FindGameObjectsWithTag("Player1FieldArea");
        }
        // if (searchingGarden && !searchingforPlayer1Entities)
        else
        {
            fieldLocations = GameObject.FindGameObjectsWithTag("Player2FieldArea");
        }

        foreach (GameObject fieldLocation in fieldLocations)
        {
            Vector3 location = fieldLocation.transform.position;
            bool cardInFieldLocation = false;
            foreach (GameObject entity in cardsInPlayersLocation)
            {
                if (entity.transform.position.x == location.x && entity.transform.position.z == location.z)
                {
                    Debug.Log("We had an entity in this field position");
                    cardInFieldLocation = true;
                    break;
                }
            }
            if (cardInFieldLocation == false)
            {
                return fieldLocation.transform.position;
            }
        }
        return new Vector3(0, 0, 0);//

    }



    //grab the bool for whose turn it currently is
    public bool GrabIsPlayer1TurnBool()
    {
        Debug.Log("The turn is currently player1's = " + isPlayer1Turn);
        return isPlayer1Turn;
    }

    public bool GrabIsDefendingPlayerSelectingBlocker()
    {
        return defendingPlayerIsSelectingBlocker.Value;
    }

    public bool GrabDefendingPlayerIsPlayer1()
    {
        return defendingPlayerIsPlayer1.Value;
    }

    public bool GrabIsDefendingPlayerActivatingResponseCardsOrAbilities()
    {
        return defendingPlayerActivatingResponseCardsOrAbilities.Value;
    }

    public bool GrabIsDefendingPlayerActivatingWhenAttackedAbilities()
    {
        return defendingPlayerActivatingWhenAttackedAbilties.Value;
    }
    public bool GrabIsAttackingPlayerActivatingWhenAttackingAbilities()
    {
        return attackingPlayerActivatingWhenAttackingAbilties.Value;
    }
    public bool GrabIsAttackingPlayerActivatingAfterAttackingAbilities()
    {
        return attackingPlayerActivatingAfterAttackingAbilties.Value;
    }


    [ClientRpc]//handles post defender selection rotation and tapping
    private void UpdateDefenderRotationAndActiveStatusClientRpc(ulong defenderId)
    {
        
        if (IsHost)
        {
            {
                NetworkObject defenderCardNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[defenderId];//lengthy implementation but hopefully it works
                GameObject defenderCard = defenderCardNetworkObject.gameObject;
                defenderCard.GetComponent<Card>().RequestStartRotatingServerRpc();
                //need to start rotating before we change the untapped value
                defenderCard.GetComponent<Card>().SetIsUntappedServerRpc(false);
            }
        }
        
    }


    [ClientRpc]
    private void UpdateUIForPlayersAfterDefenderDuringWhenAttackedAbilityStepClientRpc()
    {
        if (IsHost && defendingPlayerIsPlayer1.Value)
        {
            // HandleTransitionToWhenAttacked();
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "End When Attacked Ability Check Phase";
            uiManagerScript.actionButton.GetComponent<CardButtonHandler>().RemoveAllActionButtonListeners();//disable defender checks
            // uiManagerScript.actionButton.GetComponent<CardButtonHandler>().AddOnEndWhenAttackedAbilityStepClickedListener();//enable checks for ending response phase
        }
        else if (IsHost && !defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting for Opponent actions";
        }
        if (!IsHost && !defendingPlayerIsPlayer1.Value)
        {
            // HandleTransitionToWhenAttacked();
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "End When Attacked Ability Check Phase";
            uiManagerScript.actionButton.GetComponent<CardButtonHandler>().RemoveAllActionButtonListeners();//disable defender checks
            // uiManagerScript.actionButton.GetComponent<CardButtonHandler>().AddOnEndWhenAttackedAbilityStepClickedListener();//enable checks for ending response phase
        }
        else if (!IsHost && defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting for Opponent actions";
        }
    }

    private void Update()
    {
        if (IsSpawned && NetworkManager.ConnectedClients.Count == 2 && uiManagerScript  && runningConstantAbilityChecks == false)
        {
            // Debug.Log("we reached the constant abilities updated checks and this is player 1 calling it = " + IsHost);
            runningConstantAbilityChecks = true;
            StartCoroutine(HandleConstantAbilityChecks());
            // if (IsHost) { StartCoroutine(HandleHighlightingCardsInHand()); }
        }
    }

    public IEnumerator HandleConstantAbilityChecks()
    {
        yield return StartCoroutine(abilitiesManager.WhenConstantAbilityUpdatedChecks());
        yield return new WaitForSeconds(1f);
        runningConstantAbilityChecks = false;
        //for now let's just do the discard ui update here too
        if (IsHost) { UpdateDiscardUIServerRpc(); }
        // Debug.Log("we finished running constant abilitychecks so we are no longer doing so");
    }

    List<string> responseCardExceptionNames = new List<string>() { "Raimaru the Stolen" };
    List<string> responseCardAlleyExceptionNames = new List<string>() { "Kira" };
    public IEnumerator HandleHighlightingCardsInHandAndField(float timeToWaitFor)
    {
        Debug.Log("The highlighthandler function was ran and donthighlightwhenattacking was " + dontHighlightWhenAttacking + "and this is host = " + IsHost);
        yield return new WaitForSeconds(timeToWaitFor);
        foreach (GameObject card in FindAllCardObjects())
        {
            if(card != null)
            {    
                Card cardScript = card.GetComponent<Card>();
                if (cardScript.GrabIsPlayer1Card() == isPlayer1Turn && cardScript.GrabIsInHand())
                {
                    bool showHighlight = cardScript.GrabIkzCost() <= uiManagerScript.GrabPlayerIKZUsable(isPlayer1Turn) ? true : false;
                    if ((cardScript.GrabIsSpell() && cardScript.GrabHasResponseAbility()) || (dontHighlightWhenAttacking == true))
                    {
                        cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(false); 
                    }
                    else
                    {
                        cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(showHighlight);
                    }
                }
                if (cardScript.GrabIsPlayer1Card() != isPlayer1Turn && cardScript.GrabIsInHand())
                {
                    cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(false);
                }
                if ((cardScript.GrabIsInAlley() || cardScript.GrabIsInGarden()) && cardScript.GrabIsPlayer1Card() != isPlayer1Turn)//we dont want the in hand highlighter active
                {
                    cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(false);
                }
                if (cardScript.GrabIsFrozen() || ((cardScript.GrabIsInDiscard() || cardScript.GrabIsInDeck()) && !cardScript.GrabIsBeingChecked()))
                {
                    cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(false);
                }
                if (cardScript.GrabIsInHand() && cardScript.GrabIsPlayer1Card() != isPlayer1Turn && ((cardScript.GrabIsSpell() && cardScript.GrabHasResponseAbility()) || responseCardExceptionNames.Contains(cardScript.GrabCardName()))
                    && cardScript.GrabIkzCost() <= uiManagerScript.GrabPlayerIKZUsable(!isPlayer1Turn) && uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "End Response Phase")
                {
                    cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(true);
                }
                if( cardScript.GrabIsPlayer1Card() != isPlayer1Turn && uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "End Response Phase" &&
                     ((cardScript.GrabIsLeader() && cardScript.GrabCardName() == "Shao") || (cardScript.GrabIsEntity() && cardScript.GrabHasResponseAbility() && (cardScript.GrabIsInAlley() || cardScript.GrabIsInGarden())) ) 
                     && cardScript.GrabUsedOncePerTurnAbility() == false && cardScript.GrabAbilityCostStat() <= uiManagerScript.GrabPlayerIKZUsable(!isPlayer1Turn) && cardScript.GrabIsFrozen() == false)
                {
                    cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(true);
                }
                //handle alley response card like Kira
                if (cardScript.GrabIsInAlley() && responseCardAlleyExceptionNames.Contains(cardScript.GrabCardName()) && cardScript.GrabIsPlayer1Card() != isPlayer1Turn && uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "End Response Phase")
                {
                    cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(true);//highlight our card that has an ability activatable during response phase
                }
                //handle highlight blockers during block step
                if(cardScript.GrabIsInGarden() && cardScript.GrabHasDefenderAbility() && cardScript.GrabIsUntapped() && cardScript.GrabIsFrozen() == false && cardScript.GrabIsPlayer1Card() != isPlayer1Turn &&
                    (uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "Select defender and click on playing field or skip step" || uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "Waiting for Opponent to select defender"))
                {
                    cardScript.HighLightCardWhenActiveAndCanAttackServerRpc(true);//highlight our card that can be used as a blocker
                }
            }

        }
    }

    public IEnumerator HandleWhenAttackedAbilities()
    {
        // uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "End When Attacked Ability Check Phase";
        // uiManagerScript.actionButton.GetComponent<CardButtonHandler>().RemoveAllActionButtonListeners();//disable defender checks
        yield return new WaitForSeconds(.5f);
        Debug.Log("The handlewhenattackedfunction got ran");
        ulong defenderId = defendingPlayersDefenderID.Value;
        GameObject defendingUnit = NetworkManager.Singleton.SpawnManager.SpawnedObjects[defenderId].gameObject;
        NetworkObject attackerCardNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[attackingPlayersAttackerID.Value];//setting up our attackCard reference again for combat calcs
        GameObject attackerCard = attackerCardNetworkObject.gameObject;
        yield return StartCoroutine(abilitiesManager.WhenAttackedChecks(defendingUnit, attackerCard));
        uiManagerScript.actionButton.GetComponent<CardButtonHandler>().AddOnEndWhenAttackedAbilityStepClickedListener();//enable checks for ending response phase
        yield return new WaitForSeconds(.5f);
        uiManagerScript.actionButton.GetComponent<Button>().onClick.Invoke();

    }


    [ClientRpc]
    private void UpdateUIForPlayersDuringReponseSelectionStepClientRpc(bool defendingPlayerIsPlayer1Bool)
    {
        GameObject myUIManager = GameObject.Find("UIManager");
            uiManagerScript = myUIManager.GetComponent<UIManager>();
        if (IsHost && defendingPlayerIsPlayer1Bool)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "End Response Phase";
            uiManagerScript.actionButton.GetComponent<CardButtonHandler>().RemoveAllActionButtonListeners();//disable defender checks
            try { uiManagerScript.actionButton.GetComponent<CardButtonHandler>().AddOnEndResponseSelectPhaseClickedListener(); }
            catch { Debug.Log("we probably already have a endresponseclick function being listened to"); }
            dontHighlightWhenAttacking = true;
            StartCoroutine(HandleHighlightingCardsInHandAndField(.4f));

        }
        else if (IsHost && !defendingPlayerIsPlayer1Bool)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting for Opponent actions";
            dontHighlightWhenAttacking = true;
            StartCoroutine(HandleHighlightingCardsInHandAndField(.01f));
        }
        if (!IsHost && !defendingPlayerIsPlayer1Bool)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "End Response Phase";
            uiManagerScript.actionButton.GetComponent<CardButtonHandler>().RemoveAllActionButtonListeners();//disable defender checks
            try { uiManagerScript.actionButton.GetComponent<CardButtonHandler>().AddOnEndResponseSelectPhaseClickedListener(); }
            catch { Debug.Log("we probably already have a endresponseclick function being listened to"); }
            dontHighlightWhenAttacking = true;
            StartCoroutine(HandleHighlightingCardsInHandAndField(.4f));
            
        }
        else if (!IsHost && defendingPlayerIsPlayer1Bool)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting for Opponent actions";
            dontHighlightWhenAttacking = true;
            StartCoroutine(HandleHighlightingCardsInHandAndField(.01f));
        }
    }

    [ClientRpc]
    private void UpdateUIForPlayersAfterResponseSelectionStepClientRpc()
    {

        if (IsHost && defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Select defender and click on playing field or skip step";
            StartCoroutine(HandleHighlightingCardsInHandAndField(.01f));
        }
        else if (IsHost && !defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting for Opponent to select defender";
            StartCoroutine(HandleHighlightingCardsInHandAndField(.4f));
            
        }
        if (!IsHost && !defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Select defender and click on playing field or skip step";
            StartCoroutine(HandleHighlightingCardsInHandAndField(.01f));
            
        }
        else if (!IsHost && defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting for Opponent to select defender";
            StartCoroutine(HandleHighlightingCardsInHandAndField(.4f));
        }
    }

    [ClientRpc]
    private void UpdateUIForPlayersAfterCombatResolutionPhaseClientRpc()
    {

        if (IsHost && defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting for Opponent actions";
            uiManagerScript.actionButton.GetComponent<CardButtonHandler>().RemoveAllActionButtonListeners();
            uiManagerScript.actionButton.GetComponent<CardButtonHandler>().AddDrawListener();
            dontHighlightWhenAttacking = false;
        }
        else if (IsHost && !defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Play Card";
            dontHighlightWhenAttacking = false;
            StartCoroutine(HandleHighlightingCardsInHandAndField(.1f));
            uiManagerScript.actionButton.GetComponent<CardButtonHandler>().RemoveAllActionButtonListeners();
            uiManagerScript.actionButton.GetComponent<CardButtonHandler>().AddDrawListener();
        }
        if (!IsHost && !defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting for Opponent actions";
            uiManagerScript.actionButton.GetComponent<CardButtonHandler>().RemoveAllActionButtonListeners();
            uiManagerScript.actionButton.GetComponent<CardButtonHandler>().AddDrawListener();
            dontHighlightWhenAttacking = false;
        }
        else if (!IsHost && defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Play Card";
            dontHighlightWhenAttacking = false;
            StartCoroutine(HandleHighlightingCardsInHandAndField(.1f));
            uiManagerScript.actionButton.GetComponent<CardButtonHandler>().RemoveAllActionButtonListeners();
            uiManagerScript.actionButton.GetComponent<CardButtonHandler>().AddDrawListener();
        }
    }

    [ClientRpc]
    private void UpdateUIForPlayersAfterWhenAttackedStepClientRpc()//we are moving into combat resolution step
    {
        if (IsHost && defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting for Opponent actions";
            
        }
        else if (IsHost && !defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Resolving After Attacking Effects";
            //uiManagerScript.actionButton.GetComponent<CardButtonHandler>().AddOnEndCombatResolutionPhaseClickedListener();//the non defending player is handling after attacking abilities and can end combat completely once they have finished
        }
        if (!IsHost && !defendingPlayerIsPlayer1.Value)
        {
            
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting for Opponent actions";
        }
        else if (!IsHost && defendingPlayerIsPlayer1.Value)
        {
            uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text = "Resolving After Attacking Effects";
            //uiManagerScript.actionButton.GetComponent<CardButtonHandler>().AddOnEndCombatResolutionPhaseClickedListener();//the non defending player is handling after attacking abilities and can end combat completely once they have finished
        }
    }


    [ServerRpc(RequireOwnership = false)]
    public void RequestDefenderBeSetAndMoveToWhenAttackedServerRpc(ulong defenderID, bool newDefenderSelected)
    {
        if (newDefenderSelected)//if we are blocking with a defender then we need to update the id of the card that will defend or engage in battle basically
        {
            //we are changing defender here so we can unhighlight the formerly selected attack target
            NetworkObject defenderCardNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[defendingPlayersDefenderID.Value];//lengthy implementation but hopefully it works
            GameObject defenderCard = defenderCardNetworkObject.gameObject;
            defenderCard.GetComponent<Card>().HighLightCardWhenIsAttackTargetServerRpc(false);//we don't need it highlighted anymore
            defendingPlayersDefenderID.Value = defenderID;//set and save this for a little later
            UpdateDefenderRotationAndActiveStatusClientRpc(defenderID);
        }

        defendingPlayerIsSelectingBlocker.Value = false;// defending player is no longer selecting a blocker

        defendingPlayerActivatingWhenAttackedAbilties.Value = true;// we are now moving into the when attacked phase where we activate when attacked abilities and spells
        UpdateUIForPlayersAfterDefenderDuringWhenAttackedAbilityStepClientRpc();// we want the UI to reflect that we are now in the response phase
    }



    [ServerRpc(RequireOwnership = false)]
    public void RequestMoveToDefenderSelectionStepServerRpc()
    {
        defendingPlayerActivatingResponseCardsOrAbilities.Value = false;
        if (CheckBothCombatantsStillValid() == false)
        {
            Debug.Log("Combat wasn't possible when we tried to move to defender selection phase");
            RequestMoveToCombatResolutionPhaseServerRpc();//combat is over time to clean up
        }
        else
        {
            defendingPlayerIsSelectingBlocker.Value = true;//let the server update this
            Debug.Log("Player 1 is the one defending = " + defendingPlayerIsPlayer1.Value);
            UpdateUIForPlayersAfterResponseSelectionStepClientRpc();
        }
        
    }


    [ServerRpc(RequireOwnership = false)]
    public void RequestMoveToCombatResolutionPhaseServerRpc()
    {


        Debug.Log("the server level request to move to combat resolution was called");
        NetworkObject defenderCardNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[defendingPlayersDefenderID.Value];//lengthy implementation but hopefully it works
        GameObject defenderCard = defenderCardNetworkObject.gameObject;
        defenderCard.GetComponent<Card>().HighLightCardWhenIsAttackTargetServerRpc(false);//we don't need it highlighted anymore
        defendingPlayerActivatingWhenAttackedAbilties.Value = false;// we are no longer activating whenattackedabilities
        //It's also time to handle damage calculations here
        //change ui to deal with abilities handling after combat calculations are done
        attackingPlayerActivatingAfterAttackingAbilties.Value = true;// we are now handling attacking player after attacking abilities going into the the combatresolution phase
        UpdateUIForPlayersAfterWhenAttackedStepClientRpc();
        RequestCombatCalculationsPhaseServerRpc();
        
        
    }
    

    private bool CheckBothCombatantsStillValid()
    {
        NetworkObject defenderCardNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[defendingPlayersDefenderID.Value];//setting up our defenderCard reference again for combat calcs
        GameObject defenderCard = defenderCardNetworkObject.gameObject;
        NetworkObject attackerCardNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[attackingPlayersAttackerID.Value];//setting up our attackCard reference again for combat calcs
        GameObject attackerCard = attackerCardNetworkObject.gameObject;
        if (defenderCard.GetComponent<Card>().GrabIsEntity() && defenderCard.GetComponent<Card>().GrabIsInAlley() == false && defenderCard.GetComponent<Card>().GrabIsInGarden() == false ||
            attackerCard.GetComponent<Card>().GrabIsEntity() && attackerCard.GetComponent<Card>().GrabIsInGarden() == false && attackerCard.GetComponent<Card>().GrabIsInAlley() == false ||
            attackerCard.GetComponent<Card>().GrabIsFrozen()) //frozen defenders cant attack or be damaged but that doesn't stop them from being attacked regardless
                                                              // attackerCard.GetComponent<Card>().GrabIsFrozen() || defenderCard.GetComponent<Card>().GrabIsFrozen())
        {
            Debug.Log("There was no combat scenario anymore because either the attacker or the defender/attacktarget were no longer in valid attack locations aka returned to hand or destroyed or maybe they are frozen now");
            return false;
        }
        return true;
    }
    private IEnumerator CheckIfAttackerStillAliveAndNotFrozenAndRunAfterAttackingAbilties()
    {
        // yield return StartCoroutine(GrabIsEitherPlayerRunningFunctionThatStopsPlayersFromDoingAnything)
        Debug.Log("The check for valid attacker function is being ran");
        yield return new WaitForSeconds(.3f);
        while(runningCombatCalcsAndAnimations == true){ yield return new WaitForSeconds(.5f); }//don't proceed while doing calcs and combat animations
        NetworkObject attackerCardNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[attackingPlayersAttackerID.Value];//setting up our attackCard reference again for combat calcs
        GameObject attackerCard = attackerCardNetworkObject.gameObject;
        if (attackerCard.GetComponent<Card>().GrabIsEntity() && attackerCard.GetComponent<Card>().GrabIsInGarden() == false && attackerCard.GetComponent<Card>().GrabIsInAlley() == false ||
            attackerCard.GetComponent<Card>().GrabIsFrozen())
        {
            Debug.Log("We no longer have an attacker card so no need to deal with after attacking");
        }
        else //handle after attacking checks
        {
            Debug.Log("the player is about to handle after attacking checks and they are player 1 = " + IsHost);
            yield return StartCoroutine(abilitiesManager.AfterAttackingChecks(attackerCard));
            Debug.Log("the player handled after attacking checks and they are player 1 = " + IsHost);
        }
        uiManagerScript.actionButton.GetComponent<CardButtonHandler>().AddOnEndCombatResolutionPhaseClickedListener();//enable checks for ending response phase
        yield return new WaitForSeconds(1f);
        Debug.Log("We should be about to invoke the action button for end combat resolution phase");
        uiManagerScript.actionButton.GetComponent<Button>().onClick.Invoke();    
        Debug.Log("We should have invoked the action button for end combat resolution phase");
        //change ui to end combat here


    }




    [ServerRpc(RequireOwnership =false)]//handle dealing damage to the attack target and attacker and destroy/move them to discard if they die otw just update hp and hp displayed and stuff then check for abilities?
    public void RequestCombatCalculationsPhaseServerRpc()
    {
        Debug.Log("at the client level we have requested combat calculationsphase so we should be starting battle damage and card destruction calculations and we are the host = " +IsHost);
        //lots of things to handle regarding combat here
        
        CombatCalculationsClientRpc();
        
    }

    [ClientRpc]
    private void CombatCalculationsClientRpc()
    {
        Debug.Log("The combat calculations client rpc was called here and we are the host = " + IsHost);
        
        if (IsHost && isPlayer1Turn)
        {
            StartCoroutine(CalculateAndResolveCombatDamage());
            StartCoroutine(CheckIfAttackerStillAliveAndNotFrozenAndRunAfterAttackingAbilties());//make sure the attacker survived and isn't frozen and then we will run after attacking abilities

        }
        else if (!IsHost && !isPlayer1Turn)
        {
            StartCoroutine(CalculateAndResolveCombatDamage());
            StartCoroutine(CheckIfAttackerStillAliveAndNotFrozenAndRunAfterAttackingAbilties());//make sure the attacker survived and isn't frozen and then we will run after attacking abilties
        }
    }
    





    [ServerRpc(RequireOwnership = false)]
    public void RequestEndCombatResolutionPhaseServerRpc()
    {

        attackingPlayerActivatingAfterAttackingAbilties.Value = false;
        defendingPlayerActivatingResponseCardsOrAbilities.Value = false;
        defendingPlayerActivatingWhenAttackedAbilties.Value = false;
        defendingPlayerIsSelectingBlocker.Value = false;
        attackingPlayerActivatingWhenAttackingAbilties.Value = false;
        UpdateUIForPlayersAfterCombatResolutionPhaseClientRpc();
        
    }



    [ServerRpc(RequireOwnership = false)]
    private void SetAttackerCardNetworkIDServerRpc(ulong netId)
    {
        attackingPlayersAttackerID.Value = netId;//we will be grabbing this later to finalize attacks and dmg and stuff
    }



    
    [ServerRpc(RequireOwnership = false)]
    private void SetDefendingPlayerAndMoveToResponsePhaseServerRpc(bool isPlayer1Defending)
    {
        defendingPlayerIsPlayer1.Value = isPlayer1Defending;//let the server update who is blocking
        defendingPlayerActivatingResponseCardsOrAbilities.Value = true;//we need to let the game know we are activating response cards or abilities
        UpdateUIForStartOfCombatServerRpc(isPlayer1Defending);//just testing to see if this gives values time to catch up or not
        
    }



    [ServerRpc(RequireOwnership = false)]
    private void UpdateUIForStartOfCombatServerRpc(bool isPlayer1Defending)
    {
        UpdateUIForPlayersDuringReponseSelectionStepClientRpc(isPlayer1Defending);
        Debug.Log("Player 1 is the one defending = " + defendingPlayerIsPlayer1.Value);
    }



    
    [ServerRpc(RequireOwnership = false)] //when a card is chosen as an attacktarget we want to set its id as the defender because it will take the atk if an actual defender is not selected to defend it
    public void SetInitialAttackTargetCardIdServerRpc(ulong attackTargetCardId)
    {
        defendingPlayersDefenderID.Value = attackTargetCardId;
        NetworkObject defenderCardNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[attackTargetCardId];//lengthy implementation but hopefully it works
        GameObject defenderCard = defenderCardNetworkObject.gameObject;
        defenderCard.GetComponent<Card>().HighLightCardWhenIsAttackTargetServerRpc(true);//we want it highlighted
    }
    public bool VerifyThereIsAWeaponEquippedOnFieldToNotALeader()
    {
        foreach (GameObject card in FindAllCardObjects())
        {
            if (card.GetComponent<Card>().GrabWeaponIsEquipped() )
            {
                if (card.GetComponent<Card>().GrabIdOfCardEquippedTo() == FindAndGrabLeaderCards(true).GetComponent<NetworkObject>().NetworkObjectId || card.GetComponent<Card>().GrabIdOfCardEquippedTo() == FindAndGrabLeaderCards(false).GetComponent<NetworkObject>().NetworkObjectId)
                {
                    //do nothing because it isn't valid
                }
                else
                {
                    return true;//we only need to find onE WEAPON Equipped to an entity
                }
            }
        }
        return false;
    }

    public int FindAllWeaponsEquippedToTargetCardCount(GameObject cardEquippedTo)
    {
        return FindAllWeaponsEquippedToTargetCard(cardEquippedTo).Length;
    }

    public GameObject[] FindAllWeaponsEquippedToTargetCard(GameObject cardEquippedTo)
    {
        Debug.Log("the card we are checking to see if we are equipped to is " + cardEquippedTo.GetComponent<Card>().GrabCardName());
        NetworkObject[] networkObjects = FindObjectsByType<NetworkObject>(FindObjectsSortMode.None);
        List<GameObject> equippedWeapons = new List<GameObject>();
        Debug.Log("We found all the network objects and are about to start our foreach loop going through each one to setup our weapons list");
        foreach (NetworkObject card in networkObjects)
        {

            if (card.GetComponent<Card>() && card.GetComponent<Card>().GrabWeaponIsEquipped() && card.GetComponent<Card>().GrabIdOfCardEquippedTo() == cardEquippedTo.GetComponent<NetworkObject>().NetworkObjectId)
            {
                Debug.Log("The weapon equipped is" + card.GetComponent<Card>().GrabCardName());
                equippedWeapons.Add(card.gameObject);
            }
        }
        Debug.Log("we got to the part where we will return the array of weapons");
        return equippedWeapons.ToArray();
    }
    
    //literal setup function for starting attack which does handle any when attacking function calcs and also tells us to move to the defender step and who the attackercard
    public void StartAttack(GameObject attackTargetCard, GameObject attackingCard)
    {
        SetAttackerCardNetworkIDServerRpc(attackingCard.GetComponent<NetworkObject>().NetworkObjectId);
        // attackingPlayersAttackerID.Value = attackingCard.GetComponent<NetworkObject>().NetworkObjectId;
        Card attackingCardScript = attackingCard.GetComponent<Card>();
        Card attackTargetCardScript = attackTargetCard.GetComponent<Card>();
        Debug.Log("We got to the startAttack function being called and here is our attackTargetCard " + attackTargetCardScript.GrabCardName() + " -it is untapped = " +
        attackTargetCardScript.GrabIsUntapped() + "And it is in the Garden(only matters if not a leader tho) " + attackTargetCardScript.GrabIsInGarden() +
        " and here is our AttackingCard" + attackingCardScript.GrabCardName() + " it is untapped before the attack = " + attackingCardScript.GrabIsUntapped() +
        "It has summoning sickness = " + attackingCardScript.GrabHasSummoningSickness() + " it is also in the garden = " + attackingCardScript.GrabIsInGarden());

        attackingCardScript.RequestStartRotatingServerRpc();
        
        attackingCardScript.SetIsUntappedServerRpc(false);//its getting tapped no matter what so we need to set this now

        //Handle When attacking effects here
        AbilitiesManager tempAbilityManager = GameObject.Find("AbilitiesManager").GetComponent<AbilitiesManager>();
        GameObject[] weaponsEquipped = FindAllWeaponsEquippedToTargetCard(attackingCard);
        StartCoroutine(tempAbilityManager.WhenAttackingChecks(weaponsEquipped, attackingCard));
        //end of when attacking logic

        SetDefendingPlayerAndMoveToResponsePhaseServerRpc(attackTargetCardScript.GrabIsPlayer1Card());//we can determine who is blocking by grabbing the attacktargetcards player ownership
    }

    public void DealEffectDamage(GameObject cardToDamage, int damageToDeal, bool destroyCardRegardlessExceptForGodMode, bool justDestroyCardRegardless)
    {
        if (justDestroyCardRegardless)
        {
            ParticleEffectManager.GetComponent<RedBoxParticleEffect>().DamageParticleEffectServerRpc(new Vector3(cardToDamage.transform.position.x, cardToDamage.transform.position.y, cardToDamage.transform.position.z));
            cardToDamage.GetComponent<Card>().SetRemainingHealthServerRpc(0); //this is for things like sacrifice or maybe even replacing cards?
            CheckIfCardShouldBeDestroyed(cardToDamage, false, 0, cardToDamage.GetComponent<Card>().GrabIsLeader());//should never be a leader in this case
        }
        if (destroyCardRegardlessExceptForGodMode)
        {
            ParticleEffectManager.GetComponent<RedBoxParticleEffect>().DamageParticleEffectServerRpc(new Vector3(cardToDamage.transform.position.x, cardToDamage.transform.position.y, cardToDamage.transform.position.z));
            cardToDamage.GetComponent<Card>().SetRemainingHealthServerRpc(0); //this is for things like sacrifice or maybe even replacing cards?
            CheckIfCardShouldBeDestroyed(cardToDamage, cardToDamage.GetComponent<Card>().GrabHasGodModeAbility(), 0, cardToDamage.GetComponent<Card>().GrabIsLeader());//should never be a leader in this case
        }
        if (cardToDamage.GetComponent<Card>().GrabHasCardEffectDmgNullifierAbility() || cardToDamage.GetComponent<Card>().GrabHasTempCardEffectDmgNullifierAbility() || cardToDamage.GetComponent<Card>().GrabIsFrozen() || cardToDamage.GetComponent<Card>().GrabHasCarapaceAbility() && damageToDeal == 1)
            {
                //do nothing because they are immmune or damage isn't high enough
                Debug.Log("The card we are trying to deal effect damage to isn't going to take damage because either dmgnullifier ability, frozen or carapace");
            }
            else
            {
                Debug.Log("We started the calcs for effect damage to be dealt to: " + cardToDamage.GetComponent<Card>().GrabCardName());
                int cardDefense = cardToDamage.GetComponent<Card>().GrabHasCarapaceAbility() ? 1 : 0;//we either have 1 defense if we have the ability or we have zero in this case
                int remainingHealth = cardToDamage.GetComponent<Card>().GrabRemainingHealth();
                if (damageToDeal - cardDefense <= 0)
                {
                    //nothing to do here    
                }
                else
                {
                    int healthAfterDamage = remainingHealth - damageToDeal + cardDefense;
                if (cardToDamage.GetComponent<Card>().GrabIsLeader())
                {
                    Debug.Log("Particles for leader hit should be about to instantiate");
                    
                    
                    ParticleEffectManager.GetComponent<RedBoxParticleEffect>().DamageParticleEffectServerRpc(new Vector3(cardToDamage.transform.position.x, 2, cardToDamage.transform.position.z));
                    DamageLeaderCard(damageToDeal - cardDefense, cardToDamage);
                }//will let us update ui health as well a little easier
                else
                {
                    ParticleEffectManager.GetComponent<RedBoxParticleEffect>().DamageParticleEffectServerRpc(new Vector3(cardToDamage.transform.position.x, cardToDamage.transform.position.y, cardToDamage.transform.position.z));
                    cardToDamage.GetComponent<Card>().SetRemainingHealthServerRpc(healthAfterDamage);
                }

                    CheckIfCardShouldBeDestroyed(cardToDamage, cardToDamage.GetComponent<Card>().GrabHasGodModeAbility(), healthAfterDamage, cardToDamage.GetComponent<Card>().GrabIsLeader());
                }
            }
    }

    private IEnumerator CalculateAndResolveCombatDamage()
    {
        runningCombatCalcsAndAnimations = true;//set to true to symbolize we have started this
        NetworkObject defenderCardNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[defendingPlayersDefenderID.Value];//setting up our defenderCard reference again for combat calcs
        GameObject defenderCard = defenderCardNetworkObject.gameObject;
        Card defenderScript = defenderCard.GetComponent<Card>();
        Vector3 defenderInitialPosition = defenderCard.transform.position;
        NetworkObject attackerCardNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[attackingPlayersAttackerID.Value];//setting up our attackCard reference again for combat calcs
        GameObject attackerCard = attackerCardNetworkObject.gameObject;
        Card attackerScript = attackerCard.GetComponent<Card>();
        Vector3 attackerInitialPosition = attackerCard.transform.position;
        //handle cases where there is no longer an attacker or defender card on the field or one of them are frozen
        if (CheckBothCombatantsStillValid() == false)
        {
            runningCombatCalcsAndAnimations = false;
            yield break; //we don't do anything in this case because there is no combat to handle
        }
        int defenderAttack = defenderCard.GetComponent<Card>().GrabTotalAttack();
        int defenderHp = defenderCard.GetComponent<Card>().GrabRemainingHealth();
        int defenderDefense = defenderCard.GetComponent<Card>().GrabHasCarapaceAbility() ? 1 : 0;  //eventually this should probably take in a real defense stat
        int defenderLeaderCombatArmorStat = defenderCard.GetComponent<Card>().GrabLeaderCombatArmorStat();
        bool isInvincibleDefender = defenderCard.GetComponent<Card>().GrabIsFrozen(); // we can't take dmg when frozen
        bool isUnkillableDefender = defenderCard.GetComponent<Card>().GrabHasGodModeAbility() && !isInvincibleDefender;//if we are frozen we can't take dmg technically but we can still die? so just in case 
        int attackerAttack = attackerCard.GetComponent<Card>().GrabTotalAttack();
        int attackerHp = attackerCard.GetComponent<Card>().GrabRemainingHealth();
        int attackerDefense = attackerCard.GetComponent<Card>().GrabHasCarapaceAbility() ? 1 : 0; // eventually this should probably take in a real defense stat
        int attackerLeaderCombatArmorStat = attackerCard.GetComponent<Card>().GrabLeaderCombatArmorStat();
        bool isInvincibleAttacker = attackerCard.GetComponent<Card>().GrabIsFrozen(); // we can't take dmg when frozen also can't attack anymore so could be useful catch incase we get frozen during attack step
        bool isUnkillableAttacker = attackerCard.GetComponent<Card>().GrabHasGodModeAbility() && !isInvincibleDefender;//if we are frozen we can't take dmg technically but we can still die? so just in case 
        Debug.Log("We have finished setting up all the variables for combat calculations... granted we really didn't need to do that since all the values exist already, this was just for testing and clean logic flow i guess");
        yield return StartCoroutine(AttackMovementAndDamageAnimation(attackerScript, defenderScript));//run our attack movement and animation coroutine before we do the dmg calcs
        
        Debug.Log("The cards engaged in combat have finished their attack movement and animations");
        //handle the defender dmg taken and check destruction
        if (isInvincibleDefender || isInvincibleAttacker)
        {
            StartCoroutine(EndOfAttackReturnToStartingFieldPositionIfAlive(null, defenderScript, attackerInitialPosition, defenderInitialPosition, true, true));//return defender to initial position because it survived 
            Debug.Log("the defender was invincible  or no longer on the field so nothing will happen to it");
            //nothing happens to defender
        }
        else if (attackerAttack > defenderDefense + defenderLeaderCombatArmorStat)
        {
            //this may get changed to being any time a unit is hit but for now we will say dmg must be dealt to apply shock
            if (attackerCard.GetComponent<Card>().GrabHasShockedAbility()) { defenderCard.GetComponent<Card>().SetIsShockedServerRpc(true); }
            if (attackerCard.GetComponent<Card>().GrabHasFrozenAbility()) { defenderCard.GetComponent<Card>().SetIsFrozenServerRpc(true); }
            int dmgToDeal = attackerAttack - defenderDefense - defenderLeaderCombatArmorStat;
            int healthAfterDmg = defenderHp - dmgToDeal;
            Debug.Log("The defender defense or carapace stat is lower than the attackers attack so it is about to take damage: " + dmgToDeal + " and should end  with hp = " + healthAfterDmg);
            defenderCard.GetComponent<Card>().SetRemainingHealthServerRpc(defenderHp - attackerAttack + defenderDefense);
            if (defenderCard.GetComponent<Card>().GrabIsLeader())//special extras for the leader
            {

                GameObject myUIManager = GameObject.Find("UIManager");
                uiManagerScript = myUIManager.GetComponent<UIManager>();
                uiManagerScript.SetPlayerHealthServerRpc(defenderCard.GetComponent<Card>().GrabIsPlayer1Card(), -dmgToDeal);
                StartCoroutine(EndOfAttackReturnToStartingFieldPositionIfAlive(null, defenderScript, attackerInitialPosition, defenderInitialPosition, true, true));
            }
            else if (healthAfterDmg > 0) { StartCoroutine(EndOfAttackReturnToStartingFieldPositionIfAlive(null, defenderScript, attackerInitialPosition, defenderInitialPosition, true, true)); }//we should survive if hp over 0 so return to initial position
            CheckIfCardShouldBeDestroyed(defenderCard, isUnkillableDefender, healthAfterDmg, defenderCard.GetComponent<Card>().GrabIsLeader());
        }
        else if (attackerAttack <= defenderDefense + defenderLeaderCombatArmorStat)
        {
            Debug.Log("No combat dmg to be had because attack was too low so just returning cards to initial positions on field");
            StartCoroutine(EndOfAttackReturnToStartingFieldPositionIfAlive(null, defenderScript, attackerInitialPosition, defenderInitialPosition, true, true));
        }

        //handle the attacker dmg taken and check destruction
        if (isInvincibleAttacker || isInvincibleDefender)//mainly focused on defender but if they are frozen they can't attack so they can't counter
        {
            //nothing happens to attacker    
            StartCoroutine(EndOfAttackReturnToStartingFieldPositionIfAlive(attackerScript, null, attackerInitialPosition, defenderInitialPosition, true, true));
        }
        else if (defenderAttack > attackerDefense + attackerLeaderCombatArmorStat)
        {
            int dmgToDeal = defenderAttack - attackerDefense - attackerLeaderCombatArmorStat;
            int healthAfterDmg = attackerHp - dmgToDeal;
            Debug.Log("The attacker defense or carapace stat is lower than the defenders attack so it is about to take damage: " + dmgToDeal + " and should end  with hp = " + healthAfterDmg);
            attackerCard.GetComponent<Card>().SetRemainingHealthServerRpc(attackerHp - defenderAttack + attackerDefense);
            if (attackerCard.GetComponent<Card>().GrabIsLeader())
            {

                GameObject myUIManager = GameObject.Find("UIManager");
                uiManagerScript = myUIManager.GetComponent<UIManager>();
                uiManagerScript.SetPlayerHealthServerRpc(attackerCard.GetComponent<Card>().GrabIsPlayer1Card(), -dmgToDeal);
                StartCoroutine(EndOfAttackReturnToStartingFieldPositionIfAlive(attackerScript, null, attackerInitialPosition, defenderInitialPosition, true, true));
            }
            else if (healthAfterDmg > 0) { StartCoroutine(EndOfAttackReturnToStartingFieldPositionIfAlive(attackerScript, null, attackerInitialPosition, defenderInitialPosition, true, true)); }//we should survive if hp over 0 so return to initial position
            CheckIfCardShouldBeDestroyed(attackerCard, isUnkillableAttacker, healthAfterDmg, attackerCard.GetComponent<Card>().GrabIsLeader());
        }
        else if (defenderAttack <= attackerDefense + attackerLeaderCombatArmorStat)
        {
            Debug.Log("No combat dmg to be had because attack was too low so just returning cards to initial positions on field");
            StartCoroutine(EndOfAttackReturnToStartingFieldPositionIfAlive(attackerScript, null, attackerInitialPosition, defenderInitialPosition, true, true));
        }
        yield return new WaitForSeconds(.5f);//should be long enough i think
        runningCombatCalcsAndAnimations = false;
        yield return null;
    }

    public void DamageLeaderCard(int dmgToDeal, GameObject leaderCard)
    {
        int healthAfterDamage = leaderCard.GetComponent<Card>().GrabRemainingHealth() - dmgToDeal;
        leaderCard.GetComponent<Card>().SetRemainingHealthServerRpc(healthAfterDamage);
        GameObject myUIManager = GameObject.Find("UIManager");
        uiManagerScript = myUIManager.GetComponent<UIManager>();
        Debug.Log("we are running damage leadercard function");
        // float xPos = leaderCard.transform.position.x;
        // ParticleEffectManager.GetComponent<RedBoxParticleEffect>().DamageParticleEffectServerRpc(new Vector3(xPos, 10f, leaderCard.transform.position.z));
        // ParticleEffectManager.GetComponent<RedBoxParticleEffect>().DamageParticleEffectServerRpc(new Vector3(leaderCard.transform.position.x/5, leaderCard.transform.position.y + 1, leaderCard.transform.position.z/5));
        uiManagerScript.SetPlayerHealthServerRpc(leaderCard.GetComponent<Card>().GrabIsPlayer1Card(), -dmgToDeal);
        CheckIfCardShouldBeDestroyed(leaderCard, false, healthAfterDamage, true);//specifically check if the leader has died so we know if the game has ended
    }

    public void HealLeaderCard(int dmgToHeal, GameObject leaderCard)
    {
        int healthAfterHeal = leaderCard.GetComponent<Card>().GrabRemainingHealth() + dmgToHeal;
        if(healthAfterHeal > 20){ healthAfterHeal = 20; }//20 is the limit
        leaderCard.GetComponent<Card>().SetRemainingHealthServerRpc(healthAfterHeal);
        GameObject myUIManager = GameObject.Find("UIManager");
        uiManagerScript = myUIManager.GetComponent<UIManager>();
        if (uiManagerScript.GrabPlayerHealthRemaining(leaderCard.GetComponent<Card>().GrabIsPlayer1Card()) + dmgToHeal > 20)
        {
            uiManagerScript.SetPlayerHealthToMaxServerRpc(leaderCard.GetComponent<Card>().GrabIsPlayer1Card());
        }
        else
        {
            uiManagerScript.SetPlayerHealthServerRpc(leaderCard.GetComponent<Card>().GrabIsPlayer1Card(), dmgToHeal);
        }
        CheckIfCardShouldBeDestroyed(leaderCard, false, healthAfterHeal, true);//specifically check if the leader has died so we know if the game has ended
    }

    private void CheckIfCardShouldBeDestroyed(GameObject cardToDestroy, bool isUnkillable, int healthAfterDmg, bool isLeader)
    {
        if (isUnkillable || healthAfterDmg > 0)
        {
            //return card back to original position
            


        }
        else if (isLeader)
        {
            Debug.Log("You Died, GG No Re");
            uiManagerScript.SetEndGameUIVisibleServerRpc(cardToDestroy.GetComponent<Card>().GrabIsPlayer1Card() == false);//player 1 wins if this is not their card, otw player 2 wins because they destroyed player 1's leader

        }
        else
        {
            cardToDestroy.GetComponent<Card>().SetIsInDiscardServerRpc(true);
            GameObject[] allCards = FindAllCardObjects();
            //go through all cards and find the weapons equipped to the card being destroyed so that we can discard them as well and remove stat bonuses and whatnot
            Vector3 discardPileLocation = cardToDestroy.GetComponent<Card>().GrabIsPlayer1Card() ? GameObject.Find("Player1DiscardArea").transform.position : GameObject.Find("Player2DiscardArea").transform.position;
            // Create a temporary list to hold the cards that need to be processed
            List<GameObject> cardsToProcess = new List<GameObject>();
            foreach (GameObject card in allCards)
            {
                if (card.GetComponent<Card>().GrabIdOfCardEquippedTo() == cardToDestroy.GetComponent<NetworkObject>().NetworkObjectId)
                {
                    // Add the card to the temporary list
                    cardsToProcess.Add(card);
                }
            }

            // Now process each card in the temporary list
            foreach (GameObject card in cardsToProcess)
            {
                card.GetComponent<Card>().SetIsEquippedWeaponServerRpc(false);
                card.GetComponent<Card>().SetIsInDiscardServerRpc(true);
                card.GetComponent<Card>().SetIdOfCardEquippedToServerRpc(100000);
                RequestMoveDestroyedCardToDiscardPileServerRpc(card.GetComponent<NetworkObject>().NetworkObjectId, discardPileLocation.x, discardPileLocation.y, discardPileLocation.z);
            }
            cardToDestroy.GetComponent<Card>().SetAttackModifierServerRpc(0);// we don't have any attack bonuses once we get destroyed
            if (cardToDestroy.GetComponent<Card>().GrabIsEntity() == false)//need to handle entities differently
            {
                cardToDestroy.GetComponent<Card>().SetIsConstantAbilityAppliedServerRpc(false);
                cardToDestroy.GetComponent<Card>().SetConstantAttackModifierServerRpc(0);// we don't have any attack bonuses once we get destroyed
            }
            cardToDestroy.GetComponent<Card>().SetTotalAttackServerRpc(cardToDestroy.GetComponent<Card>().GrabBaseAttack());//attack is back to base attack in case it comes back into play later
            cardToDestroy.GetComponent<Card>().SetRemainingHealthServerRpc(cardToDestroy.GetComponent<Card>().GrabBaseHealth());//we can reset health to base health in case the card comes back into play later
            if (cardToDestroy.GetComponent<Card>().GrabIsUntapped() == false)
            {
                cardToDestroy.GetComponent<Card>().RequestStartRotatingServerRpc(); // we only want to rotate tapped cards
            }
            RequestMoveDestroyedCardToDiscardPileServerRpc(cardToDestroy.GetComponent<NetworkObject>().NetworkObjectId, discardPileLocation.x, discardPileLocation.y, discardPileLocation.z);
        }
    }











    public IEnumerator AttackMovementAndDamageAnimation(Card attackerScript, Card defenderScript)
    {
        float zTarg1Attacker = attackerScript.GrabIsPlayer1Card() ? -2 : 2;
        float zTarg2Attacker = attackerScript.GrabIsPlayer1Card() ? -.2f : .2f;
        float zTarg3Attacker = attackerScript.GrabIsPlayer1Card() ? -2 : 2;

        float zTarg1Defender = attackerScript.GrabIsPlayer1Card() ? 2 : -2;
        float zTarg2Defender = attackerScript.GrabIsPlayer1Card() ? .2f : -.2f;
        float zTarg3Defender = attackerScript.GrabIsPlayer1Card() ? 2 : -2;

        // Vector3 initialAttackerPosition = attackerScript.gameObject.transform.position;
        // Vector3 initialDefenderPosition = defenderScript.gameObject.transform.position;
        yield return StartCoroutine(attackerScript.WaitTilStopMoving());//if we are already moving don't update yet
        yield return StartCoroutine(defenderScript.WaitTilStopMoving());//again if we are already moving don't update yet
        attackerScript.RequestStartMovingServerRpc(new Vector3(0, gameObject.transform.position.y, zTarg1Attacker), .3f);
        defenderScript.RequestStartMovingServerRpc(new Vector3(0, gameObject.transform.position.y, zTarg1Defender), .3f);
        if (defenderScript.GrabIsUntapped()) { defenderScript.RequestStartRotatingDefenderInCombatServerRpc(true); }
        yield return new WaitForSeconds(.45f);
        // yield return new WaitForSeconds(.05f);
        attackerScript.RequestStartMovingServerRpc(new Vector3(0, gameObject.transform.position.y, zTarg2Attacker), .2f);
        defenderScript.RequestStartMovingServerRpc(new Vector3(0, gameObject.transform.position.y, zTarg2Defender), .2f);
        yield return new WaitForSeconds(.1f);
        ParticleEffectManager.GetComponent<RedBoxParticleEffect>().DamageParticleEffectServerRpc(new Vector3(0, 10f, 0));
        while (attackerScript.gameObject.transform.position != new Vector3(0, attackerScript.gameObject.transform.position.y, -.2f) && attackerScript.gameObject.transform.position != new Vector3(0, attackerScript.gameObject.transform.position.y, .2f))
        {
            yield return new WaitForSeconds(.05f);
        }
        attackerScript.RequestStartMovingServerRpc(new Vector3(0, gameObject.transform.position.y, zTarg3Attacker), .5f);
        defenderScript.RequestStartMovingServerRpc(new Vector3(0, gameObject.transform.position.y, zTarg3Defender), .5f);
        while (attackerScript.gameObject.transform.position != new Vector3(0, attackerScript.gameObject.transform.position.y, -2f) && attackerScript.gameObject.transform.position != new Vector3(0, attackerScript.gameObject.transform.position.y, 2f))
        {
            yield return new WaitForSeconds(.1f);
        }
        if(defenderScript.GrabIsUntapped()){ defenderScript.RequestStartRotatingDefenderInCombatServerRpc(false); }
        // attackerScript.RequestStartMovingServerRpc(initialAttackerPosition, .3f);
        // defenderScript.RequestStartMovingServerRpc(initialDefenderPosition, .3f);
        // yield return new WaitForSeconds(.2f);

    }

    public IEnumerator EndOfAttackReturnToStartingFieldPositionIfAlive(Card attackerScript, Card defenderScript, Vector3 initialAttackerPosition, Vector3 initialDefenderPosition, bool attackerSurvived, bool defenderSurvived)
    {
        yield return new WaitForSeconds(.4f);
        if (attackerScript != null && (attackerScript.GrabIsLeader() || attackerSurvived)) { attackerScript.RequestStartMovingServerRpc(initialAttackerPosition, .2f); }
        if (defenderScript != null && (defenderScript.GrabIsLeader() || defenderSurvived)) { defenderScript.RequestStartMovingServerRpc(initialDefenderPosition, .2f); }
        // yield return new WaitForSeconds(.5f);
    }








    public void PlayCard(Vector3 newCardPosition, GameObject cardToPlay, bool isPlayer1Alley, bool isPlayer1GardenField,
                    bool isPlayer2Alley, bool isPlayer2GardenField, GameObject cardToEquipWeaponTo, GameObject cardToDiscardWhenFieldSizeIsMax)
    {


        AbilitiesManager tempAbilityManager = GameObject.Find("AbilitiesManager").GetComponent<AbilitiesManager>();
        if (uiManagerScript.GrabIsMulliganMenuActive() || uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "Draw Card") { return; }// we don't want players doing anything they shouldn't during game start and draw phase
        isRunningPlayCard = true;
        bool isSpellPlayed = false;//an extra bool to check for our server and clientrpc functions called after which will relate to the cards movement

        cardToPlay.GetComponent<Card>().SetInitialRotationReferenceServerRpc();
        int ikzCost = cardToPlay.GetComponent<Card>().GrabIkzCost();
        if (IsHost)//if we are player one
        {
            int ikzAvailable = uiManagerScript.GrabPlayerIKZUsable(true);
            if (ikzAvailable >= ikzCost)
            {
                // uiManagerScript.UpdatePlayerIKZUsableServerRpc(ikzAvailable - ikzCost, true);
                uiManagerScript.SetPlayerIKZUsableServerRpc(true, -ikzCost);

                //Handle playing entity cards
                if (cardToPlay.GetComponent<Card>().GrabIsEntity())
                {
                    if (isPlayer1Alley)
                    {
                        //handle check to make sure we don't need to discard a card on field because its full
                        // yield return StartCoroutine(abilitiesManager.CheckFieldAreaForMaxFieldSizeAndPlayEntityOrReplaceCurrentEntityInAreaThenPlayEntity(true, true, false, true, cardToPlay));

                        cardToPlay.GetComponent<Card>().SetIsInAlleyServerRpc(true);
                    }
                    else if (isPlayer1GardenField)
                    {
                        //handle check to make sure we don't need to discard a card on field because its full
                        // yield return StartCoroutine(abilitiesManager.CheckFieldAreaForMaxFieldSizeAndPlayEntityOrReplaceCurrentEntityInAreaThenPlayEntity(true, false, true, true, cardToPlay));
                        cardToPlay.GetComponent<Card>().SetIsInGardenServerRpc(true);
                    }
                    cardToPlay.GetComponent<Card>().SetWasPlayedThisTurnServerRpc(true);//this is probably redundant but it's ok
                    SetPlayer1EntitiesPlayedThisTurnServerRpc(1);
                    cardToPlay.GetComponent<Card>().SetHasSummoningSicknessServerRpc(true);//this is probably redundant but it's ok
                    // cardToPlay.GetComponent<Card>().UpdateStatsTextServerRpc(true, true);
                    //Handle any on play checks here?
                    StartCoroutine(abilitiesManager.WhenOnPlayAbilityUsedChecks(cardToPlay));
                    Debug.Log("We should be handling any on play etc effects for the entity card player 1 played right here");

                }

                //handle playing spell cards
                else if (cardToPlay.GetComponent<Card>().GrabIsSpell())
                {
                    cardToPlay.GetComponent<Card>().SetWasPlayedThisTurnServerRpc(true);//this is probably redundant but it's ok
                    isSpellPlayed = true;
                    cardToPlay.GetComponent<Card>().SetActiveStatusOfCardBackServerRpc(false, false);

                    //Handle any spell effects checks here for both response and main
                    if (uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "End Response Phase")//if we are in the response phase we can use response abilities which we can know by checking this text
                    {
                        StartCoroutine(tempAbilityManager.WhenResponseAbilityUsedChecks(cardToPlay));
                    }
                    if (uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text != "End Response Phase")//we can call main abilities as long as we aren't in the response phase which we know based off this text
                    {
                        StartCoroutine(tempAbilityManager.WhenMainAbilityUsedChecks(cardToPlay));
                    }
                    Debug.Log("We should be handling any spell effect checks for the spell player 1 just played right here");
                }

                //handle playing weapon/equip cards
                else if (cardToPlay.GetComponent<Card>().GrabIsWeapon())
                {
                    cardToPlay.GetComponent<Card>().SetWasPlayedThisTurnServerRpc(true);//this is probably redundant but it's ok
                    cardToPlay.GetComponent<Card>().SetIsEquippedWeaponServerRpc(true);//we need to update the card so we know it is equipped now
                    ulong cardId = cardToEquipWeaponTo.GetComponent<NetworkObject>().NetworkObjectId;
                    cardToPlay.GetComponent<Card>().SetIdOfCardEquippedToServerRpc(cardId);
                    cardToEquipWeaponTo.GetComponent<Card>().BoostAttackBasedOnWeaponEquipped(cardToPlay);
                    //Handle any weapon effects checks here?
                    StartCoroutine(abilitiesManager.DuringEntityHasWeaponEquippedAbilityUsedChecks(cardToEquipWeaponTo));

                    Debug.Log("We should be handling any weapon effect checks for the weapon player 2 just equipped right here");
                }
                ulong cardToPlayID = cardToPlay.GetComponent<NetworkObject>().NetworkObjectId;
                if (cardToDiscardWhenFieldSizeIsMax != null)
                {

                    //handle sending card to discard and moving new card onto field
                    DealEffectDamage(cardToDiscardWhenFieldSizeIsMax, 9999, false, true);//i think this will take care of everything i need it to
                    RequestMovePlayedCardOntoFieldServerRpc(cardToPlayID, newCardPosition.x, newCardPosition.y, newCardPosition.z, true, isSpellPlayed);//do the movement first in this case
                }
                else
                {
                    RequestMovePlayedCardOntoFieldServerRpc(cardToPlayID, newCardPosition.x, newCardPosition.y + .2f, newCardPosition.z, true, isSpellPlayed);
                }

            }
        }
        if (!IsHost)//if we are player two
        {
            int ikzAvailable = uiManagerScript.GrabPlayerIKZUsable(false);
            if (ikzAvailable >= ikzCost)
            {
                // uiManagerScript.UpdatePlayerIKZUsableServerRpc(ikzAvailable - ikzCost, false);
                uiManagerScript.SetPlayerIKZUsableServerRpc(false, -ikzCost);
                //Handle playing Entities
                if (cardToPlay.GetComponent<Card>().GrabIsEntity())
                {
                    if (isPlayer2Alley)
                    {
                        //handle check to make sure we don't need to discard a card on field because its full
                        // yield return StartCoroutine(abilitiesManager.CheckFieldAreaForMaxFieldSizeAndPlayEntityOrReplaceCurrentEntityInAreaThenPlayEntity(false, true, false, true, cardToPlay));
                        cardToPlay.GetComponent<Card>().SetIsInAlleyServerRpc(true);
                    }
                    else if (isPlayer2GardenField)
                    {
                        //handle check to make sure we don't need to discard a card on field because its full
                        // yield return StartCoroutine(abilitiesManager.CheckFieldAreaForMaxFieldSizeAndPlayEntityOrReplaceCurrentEntityInAreaThenPlayEntity(false, false, true, true, cardToPlay));
                        cardToPlay.GetComponent<Card>().SetIsInGardenServerRpc(true);
                    }
                    cardToPlay.GetComponent<Card>().SetWasPlayedThisTurnServerRpc(true);//this is probably redundant but it's ok
                    SetPlayer2EntitiesPlayedThisTurnServerRpc(1);
                    cardToPlay.GetComponent<Card>().SetHasSummoningSicknessServerRpc(true);//this is probably redundant but it's ok
                    // cardToPlay.GetComponent<Card>().UpdateStatsTextServerRpc(true, true);
                    //Handle any on play checks here?
                    StartCoroutine(abilitiesManager.WhenOnPlayAbilityUsedChecks(cardToPlay));
                    Debug.Log("We should be handling any on play etc effects for the entity card player 2 played right here");

                }

                //handle playing spell cards
                else if (cardToPlay.GetComponent<Card>().GrabIsSpell())
                {
                    cardToPlay.GetComponent<Card>().SetWasPlayedThisTurnServerRpc(true);//this is probably redundant but it's ok
                    isSpellPlayed = true;
                    cardToPlay.GetComponent<Card>().SetActiveStatusOfCardBackServerRpc(false, false);
                    //Handle any spell effects checks here for both response and main
                    if (uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "End Response Phase")//if we are in the response phase we can use response abilities which we can know by checking this text
                    {
                        StartCoroutine(tempAbilityManager.WhenResponseAbilityUsedChecks(cardToPlay));
                    }
                    if (uiManagerScript.actionButton.GetComponentInChildren<TextMeshProUGUI>().text != "End Response Phase")//we can call main abilities as long as we aren't in the response phase which we know based off this text
                    {
                        StartCoroutine(tempAbilityManager.WhenMainAbilityUsedChecks(cardToPlay));
                    }
                    Debug.Log("We should be handling any spell effect checks for the spell player 2 just played right here");
                }

                //handle playing weapon/equip cards
                else if (cardToPlay.GetComponent<Card>().GrabIsWeapon())
                {
                    cardToPlay.GetComponent<Card>().SetWasPlayedThisTurnServerRpc(true);//this is probably redundant but it's ok
                    cardToPlay.GetComponent<Card>().SetIsEquippedWeaponServerRpc(true);//we need to update the card so we know it is equipped now
                    ulong cardId = cardToEquipWeaponTo.GetComponent<NetworkObject>().NetworkObjectId;
                    cardToPlay.GetComponent<Card>().SetIdOfCardEquippedToServerRpc(cardId);
                    cardToEquipWeaponTo.GetComponent<Card>().BoostAttackBasedOnWeaponEquipped(cardToPlay);
                    //Handle any weapon effects checks here?
                    StartCoroutine(abilitiesManager.DuringEntityHasWeaponEquippedAbilityUsedChecks(cardToEquipWeaponTo));
                    Debug.Log("We should be handling any weapon effect checks for the weapon player 2 just equipped right here");
                }
                ulong cardToPlayID = cardToPlay.GetComponent<NetworkObject>().NetworkObjectId;
                if (cardToDiscardWhenFieldSizeIsMax != null)
                {
                    Debug.Log("The card to discard was" + cardToDiscardWhenFieldSizeIsMax.GetComponent<Card>().GrabCardName());
                    //handle sending card to discard and moving new card onto field
                    DealEffectDamage(cardToDiscardWhenFieldSizeIsMax, 9999, false, true);//i think this will take care of everything i need it to
                    RequestMovePlayedCardOntoFieldServerRpc(cardToPlayID, newCardPosition.x, newCardPosition.y, newCardPosition.z, false, isSpellPlayed);//do the movement first in this case
                }
                else
                {
                    RequestMovePlayedCardOntoFieldServerRpc(cardToPlayID, newCardPosition.x, newCardPosition.y + .2f, newCardPosition.z, false, isSpellPlayed);
                }
            }
        }
        // StartCoroutine(HandleHighlightingCardsInHandAndField(.5f));
        StartCoroutine(WaitToUpdatePlayingCardBool());//delay so we cant end turn before updates have gone through

    }
    private IEnumerator WaitToUpdatePlayingCardBool()
    {
        yield return new WaitForSeconds(1.5f);
        isRunningPlayCard = false;
    }




    [ServerRpc(RequireOwnership = false)]
    private void RequestMoveDestroyedCardToDiscardPileServerRpc(ulong cardToPlayID, float xPos, float yPos, float zPos)
    {
        MoveDestroyedCardToDiscardPileClientRpc(cardToPlayID, xPos, yPos, zPos);
    }

    [ClientRpc]
    private void MoveDestroyedCardToDiscardPileClientRpc(ulong DestroyedCardId,float xPos,float yPos,float zPos)
    {
        NetworkObject destroyedCardNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[DestroyedCardId];//lengthy implementation but hopefully it works
        GameObject destroyedCard = destroyedCardNetworkObject.gameObject;
        destroyedCard.GetComponent<Card>().StartMoving(new Vector3(xPos, yPos, zPos), .5f);
    }





    [ServerRpc(RequireOwnership = false)]
    private void RequestMovePlayedCardOntoFieldServerRpc(ulong cardToPlayID, float xPos, float yPos, float zPos, bool isPlayer1, bool isSpellPlayed)
    {
        MovePlayedCardOntoFieldClientRpc(cardToPlayID, xPos, yPos, zPos, isPlayer1, isSpellPlayed);
    }

    [ClientRpc]
    private void MovePlayedCardOntoFieldClientRpc(ulong cardToPlayID, float xPos, float yPos, float zPos, bool isPlayer1, bool isSpellPlayed)
    {
        NetworkObject newCardDrawnNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardToPlayID];//lengthy implementation but hopefully it works
        GameObject cardPlayed = newCardDrawnNetworkObject.gameObject;
        if (isSpellPlayed)//handle movement for spells played
        {
            // cardPlayed.GetComponent<Card>().StartMoving(new Vector3(0, 1f, 0), .3f);
            StartCoroutine(cardPlayed.GetComponent<Card>().RevealCardForTimePeriod(1.5f));
            StartCoroutine(WaitTimeForSpellPlayedToMoveToDiscard(cardPlayed, xPos, yPos, zPos));
        }
        else // handle movement for entities and weapons played
        {
            cardPlayed.GetComponent<Card>().StartMoving(new Vector3(xPos, yPos, zPos), .5f);
        }
        RemoveSpecifiedPlayersCardFromHandList(isPlayer1, cardPlayed);//need to remove from hand to play
        // AdjustCardsInHandsLocations(isPlayer1);//need to update hand card locations for the specified player
        StartCoroutine(WaitToAdjustCardsInHand(isPlayer1, cardPlayed));
    }

    private IEnumerator WaitTimeForSpellPlayedToMoveToDiscard(GameObject cardPlayed, float xPos, float yPos, float zPos)
    {
        yield return new WaitForSeconds(2f);//we will wait 1 second before having the spell move to the discard
        cardPlayed.GetComponent<Card>().StartMoving(new Vector3(xPos, yPos, zPos), .3f);
        cardPlayed.GetComponent<Card>().SetIsInDiscardServerRpc(true);
        // cardPlayed.GetComponent<Card>().HighLightCardWhenActiveAndCanAttackServerRpc(false);
    }
    private IEnumerator WaitToAdjustCardsInHand(bool isPlayer1, GameObject cardPlayed)
    {
        yield return new WaitForSeconds(.3f);
        while (cardPlayed.GetComponent<Card>().GrabIsInHand() && ((player1HandCards.Contains(cardPlayed) && isPlayer1) || (player2HandCards.Contains(cardPlayed) && !isPlayer1)))
        {
            yield return new WaitForSeconds(.3f);
            Debug.Log("we are waiting for the card to be out of hand and out of player hand list and the card is owned by player1 = " + isPlayer1 + " and this is player1 = " + IsHost);
        }
        //only after confirming the card is not in hand anymore do we try adjusting the cards in our hand
        AdjustCardsInHandsLocations(isPlayer1);
    }
    
    

}

