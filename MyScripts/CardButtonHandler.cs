using UnityEngine;
using UnityEngine.UI; // Required for UI components
using Unity.Netcode;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;
using Unity.Services.Authentication;
using System;

public class CardButtonHandler : NetworkBehaviour
{
    private Player player; // Reference to the Player script
    private AbilitiesManager abilitiesManager; // reference to the abilities managerscript in the game
    private UIManager uIManager; // reference to the UIManager script in the game
    private GameManager gameManager; // reference to our static GameManager objects GameManager script
    public GameObject fieldInteractionManager; // reference to the FieldInteractionManager GameObject
    public GameObject endTurnButtonObj; //reference to our end turn button game object
    private Button endTurnButton; // reference to our end turn button button component
    public GameObject actionButtonObj; //reference to our action button game object that this script is attached to
    private Button actionButton; // reference to our action button button component
    public GameObject MulliganYesButton; // reference to the mulligan button that mulligans
    public GameObject MulliganNoButton; // reference to the mulligan button that does not mulligan
    private bool runningEndTurnOperations = false;

    public GameObject DiscardButton; // reference to the discard button
    public GameObject AbilityCheckBackgroundObj; // reference to the discard button
    public GameObject AbilityCheckInfoObj; // reference to the discard button
    public GameObject AbilityCheckConfirmOption1ButtonObj; // reference to the option 1 in our ability check ui
    public GameObject AbilityCheckConfirmOption2ButtonObj; // reference to the option 2 confirm button in our ability check ui
    public GameObject AbilityCheckCancelButtonObj; // reference to the cancel button in our ability check ui
    private bool playerDidFirstDraw = false;// will be used for telling if player 1 has started the game with the both players doing draw 1
    private bool canDoStartTurnDraw = true;//when we end our turn this will go true so when can draw again on our next turn and it will go false when we do the draw, by default we can ofc do our start turn draw
    private bool canPlayCardsOnOurTurn = false;// This will determine whether or not we can play cards for well any scenario playing cards would happen on our turn
    private bool canPlayCardsOnOpponentsTurn = false; //This will determine whether or not we can play cards for well any scenario playing cards would happen on our opponents turn
    private bool endingGame = true;

    private FieldInteractionManager fieldInteractionManagerScript; // the actual script reference
    private void Start()
    {
        Debug.Log("The start function for our action button ran");
        //setting up our abilities manager script and related buttons and info
        abilitiesManager = GameObject.Find("AbilitiesManager").GetComponent<AbilitiesManager>();
        AbilityCheckBackgroundObj.SetActive(false);//just in case
        AbilityCheckConfirmOption1ButtonObj.GetComponent<Button>().onClick.AddListener(OnActivateAbilityOption1);
        AbilityCheckConfirmOption2ButtonObj.GetComponent<Button>().onClick.AddListener(OnActivateAbilityOption2);
        AbilityCheckCancelButtonObj.GetComponent<Button>().onClick.AddListener(OnDontActivateAbility);

        //set up our endTurnButton component for ending our turn
        endTurnButton = endTurnButtonObj.GetComponent<Button>();
        DiscardButton.GetComponent<Button>().onClick.AddListener(OnDiscardCard);//set our discard button up to run our ondiscard function when its clicked
        //set up our action button for drawing and playing cards
        actionButton = GetComponent<Button>();
        actionButton.onClick.AddListener(OnDrawButtonClicked);
        // actionButton.onClick.AddListener(OnEndDefenderSelectPhaseClicked);
        // actionButton.onClick.AddListener(OnEndResponseSelectPhaseClicked);
        // actionButton.onClick.AddListener(OnPlayCardButtonClicked);
        //set up our end turn button listener for ending our turn
        endTurnButton.onClick.AddListener(OnEndTurnButtonClicked);
        MulliganNoButton.GetComponent<Button>().onClick.AddListener(OnAcceptFate);
        MulliganYesButton.GetComponent<Button>().onClick.AddListener(OnDoMulligan);
        //get the reference to our fieldInteractionManager script set up
        fieldInteractionManagerScript = fieldInteractionManager.GetComponent<FieldInteractionManager>();
        //Find our static gameManager
        // Access the GameManager using the static reference
        gameManager = GameManager.Instance;
        uIManager = GameObject.Find("UIManager").GetComponent<UIManager>();
        
    }
    private void LateUpdate()
    {
        if (AbilityCheckBackgroundObj.activeSelf || MulliganNoButton.activeInHierarchy)
        {
            if(actionButton)actionButton.GetComponent<Button>().enabled = false;
            if(endTurnButton)endTurnButton.GetComponent<Button>().enabled = false;
        }
        else
        {
            StartCoroutine(SlightlyDelayEnableButtons());
        }
    }

    private IEnumerator SlightlyDelayEnableButtons()
    {
        yield return new WaitForSeconds(.1f);
        if(actionButton)actionButton.GetComponent<Button>().enabled = true;
        if(endTurnButton)endTurnButton.GetComponent<Button>().enabled = true;
    }


    

    //several functions related to abilities activation or cancellation and showing the UI for doing so
    public void ShowAbilityDecisionUI(bool shouldShow, string AbilityTextToDisplay, string Button1Text, string Button2Text, string Button3Text)
    {
        Debug.Log("The showabilitydecisionui function was ran");
        if (shouldShow)
        {
            endTurnButtonObj.GetComponent<Button>().enabled = false;
            AbilityCheckConfirmOption1ButtonObj.SetActive(Button1Text == "" ? false : true);//if we dont have text it will not be active otw it will be
            AbilityCheckConfirmOption2ButtonObj.SetActive(Button2Text == "" ? false : true);//if we dont have text it will not be active otw it will be
            AbilityCheckCancelButtonObj.SetActive(Button3Text == "" ? false : true);
            AbilityCheckCancelButtonObj.GetComponentInChildren<TextMeshProUGUI>().text = "Skip Abilitiy Activation";
            AbilityCheckConfirmOption1ButtonObj.GetComponentInChildren<TextMeshProUGUI>().text = Button1Text;
            AbilityCheckConfirmOption2ButtonObj.GetComponentInChildren<TextMeshProUGUI>().text = Button2Text;

            Debug.Log("We should be showing the ability decision ui after this line");
            AbilityCheckBackgroundObj.SetActive(true);
            Debug.Log("We should now be showing the ability decision ui" + AbilityCheckBackgroundObj.activeSelf);
            AbilityCheckInfoObj.GetComponent<TextMeshProUGUI>().text = AbilityTextToDisplay;
            ShowWaitingForOpponentAbilityUIServerRpc(IsHost, true);
        }
        if (!shouldShow)
        {
            ShowWaitingForOpponentAbilityUIServerRpc(IsHost, false);
            AbilityCheckBackgroundObj.SetActive(false);
            endTurnButtonObj.GetComponent<Button>().enabled = true;
        }
    }

    //this will be used for when the info popping up is the same for both players like when i want to tell them that a card is being shocked
    [ServerRpc(RequireOwnership = false)]
    public void ShowAbilityInfoUIForBothPlayersServerRpc(bool shouldShow, string AbilityTextToDisplay)
    {
        ShowAbilityInfoUIForBothPlayersClientRpc(shouldShow, AbilityTextToDisplay);
    }
    [ClientRpc]
    private void ShowAbilityInfoUIForBothPlayersClientRpc(bool shouldShow, string AbilityTextToDisplay)
    {
        Debug.Log("The showabilityInfonui function was ran");
        if (shouldShow)
        {
            AbilityCheckConfirmOption1ButtonObj.SetActive(false);//if we dont have text it will not be active otw it will be
            AbilityCheckConfirmOption2ButtonObj.SetActive(false);//if we dont have text it will not be active otw it will be
            AbilityCheckCancelButtonObj.SetActive(false);
            Debug.Log("We should be showing the ability info ui after this line");
            AbilityCheckBackgroundObj.SetActive(true);
            Debug.Log("We should now be showing the ability decision ui" + AbilityCheckBackgroundObj.activeSelf);
            AbilityCheckInfoObj.GetComponent<TextMeshProUGUI>().text = AbilityTextToDisplay;
        }
        if (!shouldShow)
        {
            AbilityCheckBackgroundObj.SetActive(false);
        }
    }
    public void ShowWaitingForAbilityDecisionUI(bool shouldShow, string AbilityTextToDisplay, string Button1Text, string Button2Text, string Button3Text)
    {
        Debug.Log("The showabilitydecisionui function was ran");
        if (shouldShow)
        {
            AbilityCheckConfirmOption1ButtonObj.SetActive(Button1Text == "" ? false : true);//if we dont have text it will not be active otw it will be
            AbilityCheckConfirmOption2ButtonObj.SetActive(Button2Text == "" ? false : true);//if we dont have text it will not be active otw it will be
            AbilityCheckCancelButtonObj.SetActive(Button3Text == "" ? false : true);
            AbilityCheckCancelButtonObj.GetComponentInChildren<TextMeshProUGUI>().text = "Skip Abilitiy Activation";
            AbilityCheckConfirmOption1ButtonObj.GetComponentInChildren<TextMeshProUGUI>().text = Button1Text;
            AbilityCheckConfirmOption2ButtonObj.GetComponentInChildren<TextMeshProUGUI>().text = Button2Text;

            Debug.Log("We should be showing the ability decision ui after this line");
            AbilityCheckBackgroundObj.SetActive(true);
            Debug.Log("We should now be showing the ability decision ui" + AbilityCheckBackgroundObj.activeSelf);
            AbilityCheckInfoObj.GetComponent<TextMeshProUGUI>().text = AbilityTextToDisplay;
        }
        if (!shouldShow)
        {
            AbilityCheckBackgroundObj.SetActive(false);
        }
    }
    [ServerRpc(RequireOwnership = false)]
    private void ShowWaitingForOpponentAbilityUIServerRpc(bool abilityUserIsHost, bool shouldShow)
    {
        ShowWaitingForOpponentAbilityUIClientRpc(abilityUserIsHost, shouldShow);
    }
    [ClientRpc]
    private void ShowWaitingForOpponentAbilityUIClientRpc(bool abilityUserIsHost, bool shouldShow)
    {
        if ((IsHost && !abilityUserIsHost) || (!IsHost && abilityUserIsHost))
        {
            ShowWaitingForAbilityDecisionUI(shouldShow, "waiting on opponent to finish using cards ability", "", "", "");
        }
    }

    private void OnActivateAbilityOption1()
    {
        abilitiesManager.SetIsActivatingAbilityOption1Value(true);
        ShowAbilityDecisionUI(false, "", "", "", "");
    }
    
    private void OnActivateAbilityOption2()
    {
        abilitiesManager.SetIsActivatingAbilityOption2Value(true);
        ShowAbilityDecisionUI(false, "", "", "","");
    }

    private void OnDontActivateAbility()
    {
        abilitiesManager.SetIsActivatingAbilityOption1Value(false);
        abilitiesManager.SetIsActivatingAbilityOption2Value(false);
        
        ShowAbilityDecisionUI(false, "", "", "","");
    }

    //End of abilities functions

    private void OnEndDefenderSelectPhaseClicked()//handle ending
    {
        FindPlayer();
        if (((player.GrabIsPlayer1Bool() && gameManager.GrabDefendingPlayerIsPlayer1()) || (!player.GrabIsPlayer1Bool() && !gameManager.GrabDefendingPlayerIsPlayer1())) && gameManager.GrabIsDefendingPlayerSelectingBlocker())
        {
            ulong noSelectedValue = 9999;
            StartCoroutine(gameManager.HandleWhenAttackedAbilities());//this runs when we click on the end defender selection button
            gameManager.RequestDefenderBeSetAndMoveToWhenAttackedServerRpc(noSelectedValue, false);
            RemoveAllActionButtonListeners();
            // actionButton.onClick.AddListener(OnEndWhenAttackedAbilityStepClickedListener);
        }
    }

    public void RemoveOnEndDefenderSelectPhaseClickedListener()
    {
        actionButton.onClick.AddListener(OnEndDefenderSelectPhaseClicked);
    }

    public void AddOnEndWhenAttackedAbilityStepClickedListener()
    {
        actionButton.onClick.AddListener(OnEndWhenAttackedAbilityStepClickedListener);
        // gameManager.HandleWhenAttackedAbilities();//this might still be useful?
    }

    public void AddOnEndResponseSelectPhaseClickedListener()
    {
        actionButton.onClick.AddListener(OnEndResponseSelectPhaseClicked);
    }
    public void AddOnEndCombatResolutionPhaseClickedListener()
    {
        actionButton.onClick.AddListener(OnEndCombatResolutionPhaseClicked);
    }

    public void RemoveOnEndTurnButtonClickedListener()
    {
        endTurnButton.onClick.RemoveListener(OnEndTurnButtonClicked);
    }

    public void RemoveAllActionButtonListeners()
    {
        actionButton.onClick.RemoveAllListeners();
    }

    public void AddDrawListener()
    {
        actionButton.onClick.AddListener(OnDrawButtonClicked);
    }



    private void OnEndResponseSelectPhaseClicked()
    {
        FindPlayer();
        if ((player.GrabIsPlayer1Bool() && gameManager.GrabDefendingPlayerIsPlayer1() || !player.GrabIsPlayer1Bool() && !gameManager.GrabDefendingPlayerIsPlayer1()) && gameManager.GrabIsDefendingPlayerActivatingResponseCardsOrAbilities())
        {

            RemoveAllActionButtonListeners();//just full wipe
            actionButton.onClick.AddListener(OnEndDefenderSelectPhaseClicked);
            gameManager.RequestMoveToDefenderSelectionStepServerRpc();
        }
    }
    private void OnEndCombatResolutionPhaseClicked()//this is only available after we have ended the when attacked phase and i think it should be the non defender ending it because we're dealing with after attacking abilities more than anything i believe
    {
        // FindPlayer();
        // if (player.GrabIsPlayer1Bool() && !gameManager.GrabDefendingPlayerIsPlayer1() || !player.GrabIsPlayer1Bool() && gameManager.GrabDefendingPlayerIsPlayer1())
        // {

            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(OnDrawButtonClicked);
            endTurnButton.onClick.AddListener(OnEndTurnButtonClicked);//we need to bring this back since we got rid of it when we started an attack or potentially any other action
            gameManager.RequestEndCombatResolutionPhaseServerRpc();
            // actionButton.onClick.RemoveListener(OnEndCombatResolutionPhaseClicked);
        // }
    }

    private void OnEndWhenAttackedAbilityStepClickedListener()
    {
        Debug.Log("the on end when attacked ability step button was clicked and the function was ran");
        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(OnDrawButtonClicked);
        gameManager.RequestMoveToCombatResolutionPhaseServerRpc();
        // actionButton.onClick.RemoveListener(OnEndWhenAttackedAbilityStepClickedListener);
        // actionButton.onClick.AddListener(OnEndCombatResolutionPhaseClicked); // i dont think we need this because defender is no longer involved in the process
    }

    private void OnDoMulligan()
    {
        FindPlayer();
        HandleOnDrawButtonClickedEvents(player.GrabIsPlayer1Bool() == false, player.GrabIsPlayer1Bool(), player.GrabIsPlayer1Bool(), false, false, true, 7, true);
        HideMulliganMenu();//don't need to see this anymore
    }

    private void OnAcceptFate()
    {
        HideMulliganMenu();
    }

    private void HideMulliganMenu()
    {
        // Get the parent transform of the current object
        Transform parentTransform = MulliganNoButton.transform.parent;

        // Check if the parent exists
        if (parentTransform != null)
        {
            // Set the parent game object active to false
            parentTransform.gameObject.SetActive(false);
            
            uIManager.SetMulliganMenuActive(false);
            Debug.Log("Parent object has been deactivated.");
        }
        else
        {
            Debug.LogWarning("This object has no parent.");
        }
    }

    // Method to find all selected cards for a specific player
    public List<GameObject> GetSelectedCards(bool isPlayer1)
    {
        List<GameObject> selectedCards = new List<GameObject>();

        // Find all NetworkObjects in the scene
        NetworkObject[] networkObjects = FindObjectsOfType<NetworkObject>();

        foreach (NetworkObject networkObject in networkObjects)
        {
            // Get the GameObject associated with the NetworkObject
            GameObject cardGameObject = networkObject.gameObject;

            // Try to get the Card component
            Card card = cardGameObject.GetComponent<Card>();
            if (card != null)
            {
                // Check if the card is selected and if it belongs to the specified player
                if (card.GrabIsSelected() && card.GrabIsPlayer1Card() == isPlayer1)
                {
                    selectedCards.Add(cardGameObject); // Add the card GameObject to the list
                }
            }
        }

        return selectedCards; // Return the list of selected cards
    }

    private void OnDiscardCard()
    {
        FindPlayer();
        bool isPlayer1 = player.GetComponent<Player>().GrabIsPlayer1Bool();//check and set if we are player 1
        Debug.Log("When the player hit the discard button isplayer1 value was " + isPlayer1 + " so depending on this we should start running discard functions in gameManager");
        List<GameObject> discardCards = GetSelectedCards(isPlayer1);// whatever cards are selected are the ones we need to discard, should probably update logic so we have to have
        if (discardCards.Count >= 1)
        {
            gameManager.CanStartDiscardingSelectedPlayersCards(discardCards, isPlayer1);//takes in our discardcards list which should only be 1 as the logic currently stands and take in whether we are player 1 or not
            Debug.Log("We did end up getting to the loop that will start discarding");
        }

    }



    public void FindPlayer()
    {
        if (player == null)
        {
            // Find the local player instance
            player = NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<Player>();
        }
        else Debug.Log("We have already found and assigned the player");//we already have a player
    }

    public bool VerifyRightPlayerRightSideRightTurn()
    {
        FindPlayer();
        //make sure that the right player is trying to play cards on their side of the field on their turn. otherwise we don't do anything further
        if ((fieldInteractionManagerScript.GrabIsPlayer1SideBool() == true && player.GrabIsPlayer1Bool() == true && gameManager.GrabIsPlayer1TurnBool() == true)
                || (fieldInteractionManagerScript.GrabIsPlayer1SideBool() == false && player.GrabIsPlayer1Bool() == false && gameManager.GrabIsPlayer1TurnBool() == false))
        {
            Debug.Log("It was the right player on the right side of the field on the right turn");
            return true;
        }
        else
        {
            // log that the player was trying to play a card on the wrong side of the field or when it wasn't their turn
            Debug.Log("The player tried playing a card on their opponents side of the field or when it wasn't their turn. current turn is player 1 turn: " + gameManager.GrabIsPlayer1TurnBool() + "player is player 1 = " + player.GrabIsPlayer1Bool() +
                "Side of field is player 1 side = " + fieldInteractionManagerScript.GrabIsPlayer1SideBool());
            return false;
        }
    }

    public bool VerifyRightPlayerRightTurn()
    {
        FindPlayer();
        //make sure that the right player is trying to play cards on their side of the field on their turn. otherwise we don't do anything further
        if ((player.GrabIsPlayer1Bool() == true && gameManager.GrabIsPlayer1TurnBool() == true)
                || (player.GrabIsPlayer1Bool() == false && gameManager.GrabIsPlayer1TurnBool() == false))
        {
            Debug.Log("It was the right player on the right turn");
            return true;
        }
        else
        {
            // log that the player was trying to play a card on the wrong side of the field or when it wasn't their turn
            Debug.Log("The player tried playing a main spell card when it wasn't their turn or maybe they tried attacking");
            return false;
        }
    }
    public bool VerifyRightPlayerOpponentsTurn()//this is for response effects checks
    {
        FindPlayer();
        //make sure that the right player is trying to play response cards on the opponents turn otherwise we don't do anything further
        if ((player.GrabIsPlayer1Bool() == true && gameManager.GrabIsPlayer1TurnBool() == false)
                || (player.GrabIsPlayer1Bool() == false && gameManager.GrabIsPlayer1TurnBool() == true))
        {
            Debug.Log("It was the defending player on the opponents turn when the opponent attacked. or it should be otw idk why this is getting called");
            return true;
        }
        else
        {
            // log that the player was trying to play a card on the wrong side of the field or when it wasn't their turn
            Debug.Log("The player tried playing a response card when it was their turn which you can't do unless it is also a main card. That or this check just popped and everything is going accordingly still");
            return false;
        }
    }


    private void OnEndTurnButtonClicked()
    {

        //make sure we have found our player before we try to run the EndTurn function
        FindPlayer();
        if (player != null && uIManager.GrabIsMulliganMenuActive() == false && AbilityCheckBackgroundObj.activeInHierarchy == false && uIManager.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "Play Card" && gameManager.GrabIsRunningPlayCard() != true && runningEndTurnOperations == false)
        {
            runningEndTurnOperations = true;
            canPlayCardsOnOpponentsTurn = true; // we can now play cards that can be played on opponents turn when the conditions are met to do so
            canPlayCardsOnOurTurn = false; // we can no longer play cards that require it to be our turn on our turn
            canDoStartTurnDraw = true; //we will be able to do our start draw again next turn
            actionButtonObj.GetComponentInChildren<TextMeshProUGUI>().text = "Waiting to respond to Opponents Actions";
            // player.EndTurn();
            StartCoroutine(HandleEndTurn());

            endTurnButtonObj.SetActive(false); //We don't want to see this button or be able to interact with it until it is our turn again

        }
    }
    private IEnumerator HandleEndTurn()
    {
        Debug.Log("We started handling end turn abilities");
        yield return StartCoroutine(gameManager.HandleEndTurnAbilitiesChecks(gameManager.GrabIsPlayer1TurnBool()));//we haven't updated turn yet os it would be true that current player turn player would be the turn ender
        Debug.Log("We finished handling end turn abilities and will proceed to our normal end turn stuff");
        player.EndTurn();
        runningEndTurnOperations = false;
    }
    //run the draw cards function for the first draw and update the button to be used for playing cards or keep same if its player 2 since they get another draw when their turn starts
    private void OnDrawButtonClicked()
    {
        //Just make sure we have the player or find it otw
        FindPlayer();
        if (player != null)
        {
            Debug.Log("We ran the firstDrawButtonClicked function");


            if (player.GrabIsPlayer1Bool() == true && playerDidFirstDraw == false) // we don't need to check turns because this is the very first draw of the game to get both players hands. we just ned to know we are player1 and we haven't drawn yet
            {
                //player.DrawCards(true, false, 0); //do the game starting draw
                Debug.Log("we were player1 when the onfristdrawdutton clicked function was ran");
                // Cant do start draw anymore,can play cards on our turn, can end turn, it is first draw so to speak for player 1 so do update didfirstdraw bool, it is the first draw of game so both draw 7, not a special draw, no special draw to be done
                HandleOnDrawButtonClickedEvents(false, true, true, true, true, false, 0, false);
            }
            else if (player.GrabIsPlayer1Bool() == false && gameManager.GrabIsPlayer1TurnBool() == false && playerDidFirstDraw == false)//make sure we are player 2 and it is not player 1s turn and its our first draw
            {
                Debug.Log("We got to this part of the logic and the playerDidFirstDraw = " + playerDidFirstDraw);
                //player.DrawCards(false, false, 0); //do the normal 1 card draw since player 2 gets to draw on their first turn
                // Cant do start draw anymore,can play cards on our turn, can end turn, it is first draw for player 2 so we do update didfirstdraw bool, it is the first draw of game so both draw 7, not a special draw, no special draw to be done
                HandleOnDrawButtonClickedEvents(false, true, true, true, false, false, 0, false);
            }
            //this deals with the normal start of turn draw and makes sure we can do the start turn draw and that it is the correct player on the correct turn
            else if (canDoStartTurnDraw && (player.GrabIsPlayer1Bool() && gameManager.GrabIsPlayer1TurnBool() || player.GrabIsPlayer1Bool() == false && gameManager.GrabIsPlayer1TurnBool() == false))
            {
                //player.DrawCards(false, false, 0); //do the normal 1 card draw since player 2 gets to draw on their first turn
                // Cant do start draw anymore, Can play cards on our turn, Can end turn, do not update didfirstdraw bool, it is not the first draw of game so both do not draw 7, not a special draw, no special draw to be done
                Debug.Log("We got to this part of the logic and the canDoStartTurnDraw = " + canDoStartTurnDraw);
                HandleOnDrawButtonClickedEvents(false, true, true, false, false, false, 0, false);
            }

        }
    }

    public void OnEndGameButtonClicked()
    {
        if (IsHost) { ShutdownNetworkServerRpc(10000); }
        if (!IsHost) { ShutdownNetworkServerRpc(NetworkManager.Singleton.LocalClientId); }
    }

    private IEnumerator EndGameAndREloadForBothPlayers(ulong player2ClientID)
    {
        uIManager.EndGamePanel.SetActive(false);
        if (NetworkManager.Singleton.ConnectedClients.Count == 1)
        {
            //do nothing but jump forward to logic
        }
        else//handle the matter of both players being around
        {    
            for (int i = 5; i > 0; i--)
            {
                if(IsHost){ ShowAbilityInfoUIForBothPlayersServerRpc(true, "The game will end in " + i + " seconds"); }
                // ShowAbilityDecisionUI(true, "The game will end in " + i + " seconds", "", "", "");
                yield return new WaitForSeconds(1f);
            }
        }
        Scene currentScene = SceneManager.GetActiveScene();
        NetworkManager networkManager = NetworkManager.Singleton;
        if (IsHost)
        {
            if (player2ClientID != 10000) NetworkManager.Singleton.DisconnectClient(player2ClientID);
            // NetworkManager.Singleton.DisconnectClient(networkManager.LocalClientId);
            networkManager.Shutdown();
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
            SceneManager.LoadScene(currentScene.name);

        }

        // Reload the current scene
        yield return new WaitForSeconds(.1f);
        currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    // Call this method to shut down the network without destroying the NetworkManager
    [ServerRpc(RequireOwnership = false)]
    public void ShutdownNetworkServerRpc(ulong clientId)
    {
        
        ShutdownNetworkClientRpc(clientId);
    }
    [ClientRpc]
    private void ShutdownNetworkClientRpc(ulong player2ClientID)
    {
        endingGame = true;
        StartCoroutine(EndGameAndREloadForBothPlayers(player2ClientID));
    }

    //used in our OnDrawButtonClicked function to do most the work and reduce repeated lines
    private void HandleOnDrawButtonClickedEvents(bool statusCanDoStartTurnDraw, bool statusCanPlayCardsOnOurTurn, bool newActiveStatusEndTurnButtonObj, bool doWeUpdatePlayerDidFirstDraw, bool isGamesFirstDraw7, bool isSpecialDraw, int specialDrawAmount, bool playerDidMulligan)
    {
        if (playerDidFirstDraw == false) { playerDidFirstDraw = true; abilitiesManager.RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false); }
        canDoStartTurnDraw = statusCanDoStartTurnDraw;
        canPlayCardsOnOurTurn = statusCanPlayCardsOnOurTurn;
        canPlayCardsOnOpponentsTurn = false;
        endTurnButtonObj.SetActive(newActiveStatusEndTurnButtonObj);//we can now end our turn
        if (playerDidMulligan == false)
        {
            actionButtonObj.GetComponentInChildren<TextMeshProUGUI>().text = "Play Card";//we are now waiting for the player to make decisions or actions with their cards

        }
        if (doWeUpdatePlayerDidFirstDraw) { playerDidFirstDraw = true; }//this will only happen once for each player
        player.DrawCards(isGamesFirstDraw7, isSpecialDraw, specialDrawAmount, playerDidMulligan);
        abilitiesManager.RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);//dont let player do anything but draw until they have drawn
        abilitiesManager.RequestSetActivationZoneCoverActiveStatusServerRpc(false);//we can interact with the activation zone again

    }

    public bool GrabCanPlayCardsOnOurTurn()
    {
        return canPlayCardsOnOurTurn;
    }
    public bool GrabCanPlayCardsOnOpponentsTurn()
    {
        return canPlayCardsOnOpponentsTurn;
    }

}

