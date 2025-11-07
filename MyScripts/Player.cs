using UnityEngine;
using Unity.Netcode;
using Unity.Mathematics;
using TMPro;
using System.Collections;

public class Player : NetworkBehaviour
{
    public GameObject cardPrefab; // Assign your card prefab in the inspector
    private GameManager gameManager; // the GameManager script attached to the statis GameManager network object

    private GameObject cardDataManager; // reference to the card texture manager
    private CardDataManager cardDataManagerScript; // reference to the actual script of the cardDataManager GameObject
    private bool isPlayer1;// our variable for making sure we are player1 aka the host or player2 the client
    private int deckSize = 50;//50 cards in main deck. we do not include leader or gate because of the way i have things set up
    public UIManager uiManager;//ref to our ui manager
    private bool putDeckOnField = false;

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            Debug.Log("Player is connected");
            // Access the GameManager using the static reference
            gameManager = GameManager.Instance;

        }

        // if we are the host then we are player1 otw we are player2
        if (IsHost)
        {
            isPlayer1 = true;
            Debug.Log("We are the host");
        }
        else if (IsClient)
        {
            isPlayer1 = false;// make the client player2
            Debug.Log("We are not the host");
        }

        cardDataManager = GameObject.Find("CardDataManager");
        //if (cardDataManager != null) Debug.Log("We found the CardDataManager");
        cardDataManagerScript = cardDataManager.GetComponent<CardDataManager>();
        //if (cardDataManagerScript != null) Debug.Log("We have our reference to the CardDataManager script too");
        //Gotta initialize our deck based on which player we are
        cardDataManagerScript.InitializeDeckScrambled(isPlayer1);
        // //Get our 50 card deck made and spawned on the field
        // CreatePlayerDeckAndSetUpField();//going to include our leader and gate card plus the 50 card main deck
        StartCoroutine(WaitToPutDeckOnField());

    }

    private IEnumerator WaitToPutDeckOnField()
    {
        while (NetworkManager.Singleton.ConnectedClients.Count != 2)
        {
            yield return new WaitForSeconds(.5f);//wait for half a second then place the deck on the field

        }
        if (NetworkManager.Singleton.ConnectedClients.Count == 2 && !putDeckOnField)
        {
            yield return new WaitForSeconds(2f);
            putDeckOnField = true;//we only want to run this once

            CreatePlayerDeckAndSetUpField();//going to include our leader and gate card plus the 50 card main deck
            StartCoroutine(WaitToHidePreGameUI());//once both players have finished creating their deck we will proceed
        }
    }

    private IEnumerator WaitToHidePreGameUI()
    {
        while(!gameManager){ yield return new WaitForSeconds(.1f); }
        while (gameManager.DidBothPlayersFinishCreatingDeck() == false)
        {
            yield return new WaitForSeconds(.1f);
        }
        //have the gameManager hide the undesired UI elements
        GameObject uiManagerObj = GameObject.Find("UIManager");
        uiManager = uiManagerObj.GetComponent<UIManager>();
        uiManager.GetComponent<UIManager>().HidePreGameUIElements();
    }



    private void FindAllPlayerInstances()
    {
        // Get the list of all spawned network objects
        var spawnedObjects = NetworkManager.Singleton.SpawnManager.SpawnedObjects;

        foreach (var networkObject in spawnedObjects)
        {
            // Check if the object is of the player type
            if (networkObject.Value.TryGetComponent<Player>(out Player player))
            {
                // Do something with the player instance
                Debug.Log("Found player instance: " + player.gameObject.name);
            }
        }
    }

    //called to setup and instantiate the card on the network and the call the function to update it on the clients sides too
    /* we pass a position to spawn, the bool to check which player is requesting,
       an int for knowing which texture array we will be targeting in our cardDataManager, and the actual card Index in said Card Array */
    [ServerRpc]
    public void RequestInstantiateCardServerRpc(Vector3 position, bool requesterIsPlayer1, int cardArrayIndexRef, int cardIndexRef, int deckIndex)
    {
        GameObject card;
        Quaternion cardRotation = Quaternion.identity;//initialize to standard orientation


        
        //rotate the card so it is facing the correct way for player1
        if (requesterIsPlayer1)
        {
            cardRotation = new Quaternion(0, 180, 0, 0);
            // Instantiate the card on the server
            card = Instantiate(cardPrefab, position, cardRotation);
            
        }
        else
        {
            card = Instantiate(cardPrefab, position, cardRotation);
        }
        card.GetComponent<NetworkObject>().Spawn(); // Spawn the card for all clients
        card.GetComponent<Card>().SetIsPlayer1CardServerRpc(requesterIsPlayer1);//make the card player 2s
        Card cardScript = card.GetComponent<Card>();
        //Handle setting up all the values of the card like atk, hp, name, cardtype,subtype 1,2 and 3, ability 1 and 2 type, ability 1 and 2 effect, element, ikz cost, gate power,
        // card.GetComponent<Card>().SetUpCard(cardArrayIndexRef, cardIndexRef); ///////we are working on this rn
        //Start with standardcards entities,spells and weapons
        if (cardArrayIndexRef == 0)
        {
            //set up values for standard entity cards
            cardScript.SetIsInDeckServerRpc(true);//standard cards will start in deck ofc
            cardScript.SetIsEntityServerRpc(cardDataManagerScript.GrabStandardCardsTypeValues(cardIndexRef) == "Entity");//we are an entity in this case
            cardScript.SetIsGateServerRpc(false);
            cardScript.SetIsLeaderServerRpc(false);
            cardScript.SetIsSpellServerRpc(cardDataManagerScript.GrabStandardCardsTypeValues(cardIndexRef) == "Spell");
            cardScript.SetIsWeaponServerRpc(cardDataManagerScript.GrabStandardCardsTypeValues(cardIndexRef) == "Weapon");
            if (cardDataManagerScript.GrabStandardCardsTypeValues(cardIndexRef) == "Entity")
            {
                cardScript.SetBaseAttackServerRpc(cardDataManagerScript.GrabStandardCardsAttackValues(cardIndexRef)); //basic attack value
                cardScript.SetAttackModifierServerRpc(0);//no modifier to start for entities attack modifier which can be a positive or negative value to their total atk (base+ modifier)
                cardScript.SetBaseHealthServerRpc(cardDataManagerScript.GrabStandardCardsHealthValues(cardIndexRef));
                cardScript.SetTotalAttackServerRpc(cardDataManagerScript.GrabStandardCardsAttackValues(cardIndexRef));//it will just be our basic attack value to start
                cardScript.SetRemainingHealthServerRpc(cardDataManagerScript.GrabStandardCardsHealthValues(cardIndexRef));//remaining health will be base health to start
                cardScript.SetHealthModifierServerRpc(0);//no modifier to start
            }
            cardScript.SetWeaponAttackServerRpc(cardDataManagerScript.GrabStandardCardsWeaponAttackPlusValues(cardIndexRef));
            cardScript.SetIkzCostServerRpc(cardDataManagerScript.GrabStandardCardsIKZValues(cardIndexRef));
            cardScript.SetCardNameServerRpc(cardDataManagerScript.GrabStandardCardsNameValues(cardIndexRef));
            cardScript.SetGatePowerServerRpc(cardDataManagerScript.GrabStandardCardsGatePowerValues(cardIndexRef));
            cardScript.SetElementServerRpc(cardDataManagerScript.GrabStandardCardsElementValues(cardIndexRef));
            cardScript.SetSubType1ServerRpc(cardDataManagerScript.GrabStandardCardsSubType1Values(cardIndexRef));
            cardScript.SetSubType2ServerRpc(cardDataManagerScript.GrabStandardCardsSubType2Values(cardIndexRef));
            cardScript.SetSubType3ServerRpc(cardDataManagerScript.GrabStandardCardsSubType3Values(cardIndexRef));

            string tempAbilityName1 = cardDataManagerScript.GrabStandardCardsAbilityType1Values(cardIndexRef);
            string tempAbilityName2 = cardDataManagerScript.GrabStandardCardsAbilityType2Values(cardIndexRef);
            if (tempAbilityName1 != "No Ability" || tempAbilityName2 != "No Ability")//Make certain we have an ability whether in category 1 or 2
            {
                //then check to see if either ability1 or ability2name meets the requirements
                bool boolToPass = new bool();//give us a bool we can work with
                cardScript.SetAbility1FlavorTextServerRpc(cardDataManagerScript.GrabStandardCardsAbility1Values(cardIndexRef));
                cardScript.SetAbility2FlavorTextServerRpc(cardDataManagerScript.GrabStandardCardsAbility2Values(cardIndexRef));

                cardScript.SetHasAfterAttackAbilityServerRpc(boolToPass = tempAbilityName1 == "After Attacking" || tempAbilityName2 == "After Attacking");
                cardScript.SetHasAlleyOnlyAbilityServerRpc(boolToPass = tempAbilityName1 == "Alley Only Ability" || tempAbilityName2 == "Alley Only Ability");
                cardScript.SetHasCarapaceAbilityServerRpc(boolToPass = tempAbilityName1 == "Carapace 1" || tempAbilityName2 == "Carapace 1");
                cardScript.SetHasChargeAbilityServerRpc(boolToPass = tempAbilityName1 == "Charge" || tempAbilityName2 == "Charge");
                cardScript.SetHasDefenderAbilityServerRpc(boolToPass = tempAbilityName1 == "Defender" || tempAbilityName2 == "Defender");
                cardScript.SetHasEndOfYourTurnAbilityServerRpc(boolToPass = tempAbilityName1 == "End of Your Turn" || tempAbilityName2 == "End of Your Turn");
                cardScript.SetHasFrozenAbilityServerRpc(boolToPass = tempAbilityName1 == "Gives Frozen" || tempAbilityName2 == "Gives Frozen");
                cardScript.SetHasGardenOnlyAbilityServerRpc(boolToPass = tempAbilityName1 == "Garden Only Ability" || tempAbilityName2 == "Garden Only Ability");
                cardScript.SetHasGodModeAbilityServerRpc(boolToPass = tempAbilityName1 == "Godmode" || tempAbilityName2 == "Godmode");
                cardScript.SetHasEntitiesInBothGardensAbilityServerRpc(boolToPass = tempAbilityName1 == "EntitiesInBothGardenCheck" || tempAbilityName2 == "EntitiesInBothGardenCheck");
                cardScript.SetHasInfiltrateAbilityServerRpc(boolToPass = tempAbilityName1 == "Infiltrate" || tempAbilityName2 == "Infiltrate");
                cardScript.SetHasMainAbilityServerRpc(boolToPass = tempAbilityName1 == "Main" || tempAbilityName2 == "Main");


                cardScript.SetHasEntitiesInBothGardensAbilityServerRpc(boolToPass = tempAbilityName1 == "EntitiesInBothGardenCheck" || tempAbilityName2 == "EntitiesInBothGardenCheck");
                cardScript.SetHasLeaderEquippedAbilityServerRpc(boolToPass = tempAbilityName1 == "LeaderEquipped Check" || tempAbilityName2 == "LeaderEquipped Check");
                cardScript.SetHasCardEffectDmgNullifierAbilityServerRpc(boolToPass = tempAbilityName1 == "CardEffectDmgNullifier" || tempAbilityName2 == "CardEffectDmgNullifier");
                cardScript.SetHasAlleyAttackAbilityServerRpc(boolToPass = tempAbilityName1 == "AlleyAttack" || tempAbilityName2 == "AlleyAttack");
                cardScript.SetHasInPlayCheckAbilityServerRpc(boolToPass = tempAbilityName1 == "InPlayCheck" || tempAbilityName2 == "InPlayCheck");
                cardScript.SetHasDiscardCheckAbilityServerRpc(boolToPass = tempAbilityName1 == "DiscardCheck" || tempAbilityName2 == "DiscardCheck");
                cardScript.SetHasElementCheckAbilityServerRpc(boolToPass = tempAbilityName1 == "ElementCheck" || tempAbilityName2 == "ElementCheck");
                cardScript.SetHasEntityEquippedWithWeaponAbilityServerRpc(boolToPass = tempAbilityName1 == "EntityEquippedWithWeapon" || tempAbilityName2 == "EntityEquippedWithWeapon");


                cardScript.SetHasOncePerTurnAbilityServerRpc(boolToPass = tempAbilityName1 == "Once/Turn" || tempAbilityName2 == "Once/Turn");
                cardScript.SetHasOnPlayAbilityServerRpc(boolToPass = tempAbilityName1 == "On Play" || tempAbilityName2 == "On Play");
                cardScript.SetHasOnPlayInAlleyOnlyAbilityServerRpc(boolToPass = tempAbilityName1 == "On Play In Alley Only" || tempAbilityName2 == "On Play In Alley Only");//this one may not be used rn but that's ok
                cardScript.SetHasOnPlayInGardenOnlyAbilityServerRpc(boolToPass = tempAbilityName1 == "On Play in Garden Only" || tempAbilityName2 == "On Play in Garden Only");
                cardScript.SetHasResponseAbilityServerRpc(boolToPass = tempAbilityName1 == "Response" || tempAbilityName2 == "Response");
                cardScript.SetHasShockedAbilityServerRpc(boolToPass = tempAbilityName1 == "GivesShocked" || tempAbilityName2 == "GivesShocked");
                cardScript.SetHasStartOfYourTurnAbilityServerRpc(boolToPass = tempAbilityName1 == "Start of Your Turn" || tempAbilityName2 == "Start of Your Turn");
                cardScript.SetHasTapAbilityServerRpc(boolToPass = tempAbilityName1 == "On Tap" || tempAbilityName2 == "On Tap");
                cardScript.SetHasWhenAttackedAbilityServerRpc(boolToPass = tempAbilityName1 == "When Attacked" || tempAbilityName2 == "When Attacked");
                cardScript.SetHasWhenAttackingAbilityServerRpc(boolToPass = tempAbilityName1 == "When Attacking" || tempAbilityName2 == "When Attacking");
                cardScript.SetHasWhenEquippedAbilityServerRpc(boolToPass = tempAbilityName1 == "When Equipped" || tempAbilityName2 == "When Equipped");
                cardScript.SetHasWhenEquippingAbilityServerRpc(boolToPass = tempAbilityName1 == "When Equipping" || tempAbilityName2 == "When Equipping");

            }

        }

        //handle leader cards here
        else if (cardArrayIndexRef == 1)
        {
            cardScript.SetIsInDeckServerRpc(false);//already on field in leader spot
            cardScript.SetIsLeaderServerRpc(true);
            cardScript.SetIsEntityServerRpc(false);//we are an entity in this case
            cardScript.SetIsGateServerRpc(false);
            cardScript.SetIsSpellServerRpc(false);
            cardScript.SetIsWeaponServerRpc(false);
            if (cardIndexRef == 0 || cardIndexRef == 1)//handle Raizan setup
            {
                cardScript.SetCardNameServerRpc("Raizan");//need to set up data for this real quick
                cardScript.SetHasOncePerTurnAbilityServerRpc(true);//her ability can be used once per turn
                cardScript.SetHasEntityEquippedWithWeaponAbilityServerRpc(true);//the ability of Raizan is dependent on whether the target is equipped with a weapon so we are going to say true in this case
                cardScript.SetAbilityCostStatServerRpc(1);//not too worried about this but for now we will say it costs 1
                cardScript.SetHasIKZCostAbilityServerRpc(true);//we do have an ability that costs ikz to use
                cardScript.SetHasGiveChargeAbilityServerRpc(true);// her ability gives a target charge under certain conditions
                cardScript.SetAbility1FlavorTextServerRpc("(Once per turn) Pay 1 IKZ: Give an entity equipped with a wepaon card CHARGE.(it can attack the same turn it enters the garden)");
                cardScript.SetElementServerRpc("Lightning");
            }
            else if (cardIndexRef == 2 || cardIndexRef == 3)
            {
                cardScript.SetCardNameServerRpc("Shao");//need to set up data for this real quick
                cardScript.SetHasOncePerTurnAbilityServerRpc(true);//her ability can be used once per turn
                cardScript.SetHasResponseAbilityServerRpc(true);// Can be used in response to an opponent attacking one of the defending players units
                cardScript.SetAbilityCostStatServerRpc(1);//just setting for the hell of it really
                cardScript.SetHasIKZCostAbilityServerRpc(true);//we do have an ability that costs ikz to use
                cardScript.SetHasGiveChargeAbilityServerRpc(true);// her ability gives a target charge under certain conditions
                cardScript.SetAbility1FlavorTextServerRpc("(Once per turn, Response)(Can be played once per turn in response to an opponents attack during the beginning of the defending players response step) Pay 1 IKZ: Reduce target Leader's or Entity's attack by 1 until the end of the turn");
                cardScript.SetElementServerRpc("Water");
            }
            cardScript.SetBaseAttackServerRpc(0);//no attack stat to start
            cardScript.SetAttackModifierServerRpc(0);//this ofc is also zero since we have no bonuses to start with
            cardScript.SetTotalAttackServerRpc(0);//total ofc is also 0
            cardScript.SetBaseHealthServerRpc(20);//pretty sure everyone has 20 max health rn
            cardScript.SetRemainingHealthServerRpc(20);// we ofc have max hp remaining to start



        }

        //Handle Gate cards here
        else if (cardArrayIndexRef == 2)
        {
            cardScript.SetIsInDeckServerRpc(false);//already on field in gate spot
            cardScript.SetIsGateServerRpc(true);
            cardScript.SetIsEntityServerRpc(false);//we are an entity in this case
            cardScript.SetIsLeaderServerRpc(false);
            cardScript.SetIsSpellServerRpc(false);
            cardScript.SetIsWeaponServerRpc(false);
            //need to add ability stuff still
            if (cardIndexRef == 0)// set up Hydromancy-Gate
            {
                cardScript.SetHasTapAbilityServerRpc(true);//we can tap the gate to activate its ability
                cardScript.SetAbility1FlavorTextServerRpc("Tap this gate, then you may Portal(move) one untapped Entity from the Alley to the Garden and then untap/recover IKZ up to the Gate Power of the portaled card");
                cardScript.SetCardNameServerRpc("Hydromancy Gate");
                cardScript.SetElementServerRpc("Water");
            }
            else if (cardIndexRef == 1)// set up Surge-Gate
            {
                cardScript.SetHasTapAbilityServerRpc(true);//we can tap the gate to activate its ability
                cardScript.SetAbility1FlavorTextServerRpc("Tap this gate, then you may Portal(move) one untapped Entity from the Alley to the Garden, then you may play from your discard pile a Weapon with IKZ Cost less than or equal to the Gate Power of the portaled card");
                cardScript.SetCardNameServerRpc("Surge Gate");
                cardScript.SetElementServerRpc("Lightning");
            }
        }
        else
        {
            //nothing to do here tbh, just for readability
        }

        //Universal so doesn't matter what card we are
        cardScript.SetIsFrozenServerRpc(false);//nothing starts frozen
        cardScript.SetIsInAlleyServerRpc(false);//nothing starts in the alley
        
        cardScript.SetIsInDiscardServerRpc(false);//nothing starts in the discard
        cardScript.SetIsInGardenServerRpc(false);//nothing starts in the garden
        cardScript.SetIsInHandServerRpc(false);//not sure if i will use this but no we are not in hand to start
        cardScript.SetIsShockedServerRpc(false);//we are not shocked to start
        cardScript.SetIsUntappedServerRpc(true);//we are untapped to start
        cardScript.SetHasSummoningSicknessServerRpc(true);//we are untapped to start
        // We are working on the above rn


        // Get the Renderer component of the instantiated GameObject
        Renderer renderer = card.GetComponent<Renderer>();

        if (renderer != null && cardDataManagerScript.GrabCardArtTextures(cardArrayIndexRef).Length >= 0)
        {
            //Debug.Log("We had a renderer and the card array which is not empty");

            

            // Call the ClientRpc to update clients with the texture and orientation
            UpdateCardClientRpc(card.GetComponent<NetworkObject>().NetworkObjectId, cardArrayIndexRef, cardIndexRef, cardRotation, deckIndex,requesterIsPlayer1);
        }
    }

    //Only called when the card is first instantiated, will use a different function to update during gameplay
    [ClientRpc]
    private void UpdateCardClientRpc(ulong networkObjectId, int cardArrayIndexRef, int cardTextureIndex, Quaternion rotation, int deckIndex, bool requesterWasPlayer1)
    {
        // Find the card using the NetworkObjectId
        NetworkObject networkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[networkObjectId];

        if (networkObject != null)
        {
            Debug.Log("The client found the network object in the UpdateCardClientRpc function");
            GameObject card = networkObject.gameObject;
            if (requesterWasPlayer1)//the host made the card so player2/client needs to know it is the hosts
            {
                card.GetComponent<Card>().SetIsPlayer1CardServerRpc(true);
            }
            else if (!requesterWasPlayer1)//the client made the card so the host/player1 needs to know it is the clients
            {
                card.GetComponent<Card>().SetIsPlayer1CardServerRpc(false);
            }
            gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();//verify that we have our gameMaanger regardless of who is trying to access it
            //We pass -1 if cards don't go in deck so we are checking to make sure we want to put this card in the deck
            if (deckIndex >= 0)
            {
                gameManager.AddCardToSpecifiedPlayersDeckList(requesterWasPlayer1, card); //Have the clients update the gameManagers Decks based on which player requested the card to be instantiated earlier in the ServerRPC
            }
            Renderer renderer = card.GetComponent<Renderer>();

            if (renderer != null && cardDataManagerScript.GrabCardArtTextures(cardArrayIndexRef).Length >= cardTextureIndex)
            {
                // Set the Albedo of the material to the selected texture
                Material newMaterial = new Material(renderer.material);
                newMaterial.mainTexture = cardDataManagerScript.GrabCardArtTexture(cardArrayIndexRef, cardTextureIndex);
                renderer.material = newMaterial;
                //Debug.Log("The clients card should now be showing " + newMaterial);

                // Set the rotation of the card
                card.transform.rotation = rotation;
            }
        }
    }
    /*we pass the position the card will be played, indexRef for which cardArray to pull from, and the actual index of the card in the cardArray so that the card can be put into the game, and also 
        we have our DeckIndex for referencing what the index in the player1 or player2 deck we are at for our gameManager to do updates with later in the server/client RPC calls
    */
    //Note the name of this function and potentially its file location may change soon.
    public void CreatePlayerCard(Vector3 position, int cardArrayIndexRef, int cardIndexRef, int deckIndex)
    {

        //Make sure the right player is trying to create cards
        if (IsOwner)
        //  if (IsOwner && (isPlayer1 && isPlayer1Turn || !isPlayer1 && !isPlayer1Turn))
        {
            //Debug.Log("When we tried to play the card the player1 and isPlayer1Turn values were: " + isPlayer1 + "  " + gameManager.GrabIsPlayer1TurnBool());
            RequestInstantiateCardServerRpc(position, isPlayer1, cardArrayIndexRef, cardIndexRef, deckIndex);
        }
        else
        {
            //Debug.Log("When we tried to play the card amd failed the player1 and isPlayer1Turn values were: " + isPlayer1 + "  " + gameManager.GrabIsPlayer1TurnBool() + "and we were the owner is " + IsOwner);

        }
    }

    private void CreatePlayerDeckAndSetUpField()
    {
        if (IsOwner)
        {
            GameObject uiManagerObj = GameObject.Find("UIManager");
            uiManager = uiManagerObj.GetComponent<UIManager>();
            uiManager.GetComponent<UIManager>().OnMatchStarting(isPlayer1);//Depending on if we are player 1 we will want to set the action button text differently to start the game
            Vector3 deckLocation;
            Vector3 leaderLocation;
            Vector3 gateLocation;
            //find player1 or player2 deck location and intialize deck scrambled
            if (isPlayer1)
            {
                deckLocation = GameObject.FindGameObjectWithTag("Player1DeckArea").transform.position + new Vector3(0, .55f, 0);
                leaderLocation = GameObject.FindGameObjectWithTag("Player1LeaderArea").transform.position + new Vector3(0, .1f, 0);
                gateLocation = GameObject.FindGameObjectWithTag("Player1GateArea").transform.position + new Vector3(0, .1f, 0);

            }
            else
            {
                deckLocation = GameObject.FindGameObjectWithTag("Player2DeckArea").transform.position + new Vector3(0, .55f, 0);
                leaderLocation = GameObject.FindGameObjectWithTag("Player2LeaderArea").transform.position + new Vector3(0, .1f, 0);
                gateLocation = GameObject.FindGameObjectWithTag("Player2GateArea").transform.position + new Vector3(0, .1f, 0);
            }
            //request standard cards in the deck be created deckSize times
            for (int i = 0; i < deckSize; i++)
            {
                //when we create the player card it will spawn at the deck location pull from standardcardimages list and grab the appropriate card index based on the players deck card indexes 
                //Debug.Log("When creating the deck the card number: " + i + " Should be referencing the standard card image at the index of: " + cardDataManagerScript.GrabLocalPlayersDeckCardIndex(i) +
                //" which would refer to said standardcard image: " + cardDataManagerScript.GrabCardArtTexture(0, i));//we are grabbing from the standardcard texture array so we pass 0 then the index in the GrabCardARtTexture function
                CreatePlayerCard(deckLocation, 0, cardDataManagerScript.GrabLocalPlayersDeckCardIndex(i), i);
                deckLocation = StaggerPosition(deckLocation, 0, -.01f, 0);
            }
            //handle putting the leader card on the field remembering that 1 references the leader card textures array
            CreatePlayerCard(leaderLocation, 1, cardDataManagerScript.GrabLocalPlayersLeaderCardIndex(), -1);
            //handle putting the gate card on the field remembering that 2 references the gate card textures array
            CreatePlayerCard(gateLocation, 2, cardDataManagerScript.GrabLocalPlayersGateCardIndex(), -1);
            //tell the gameManager that we are done
            if (IsHost) { gameManager.SetPlayer1FinishedCreatingDeckServerRpc(true); }
            else if (!IsHost) { gameManager.SetPlayer2FinishedCreatingDeckServerRpc(true); }
        }
    }

    private Vector3 StaggerPosition(Vector3 prevLocation, float xStagger, float yStagger, float zStagger)
    {
        Vector3 temp = new Vector3(prevLocation.x + xStagger, prevLocation.y + yStagger, prevLocation.z + zStagger);
        return temp;
    }

    public bool GrabIsPlayer1Bool()
    {
        Debug.Log("This person is player1" + isPlayer1.ToString());
        return isPlayer1;
    }
    //returns true if we are the owner and we are player1 on player1turn or we areplayer2 on their turn
    private bool checkOwnershipAndTurn() {
        return IsOwner && (isPlayer1 && gameManager.GrabIsPlayer1TurnBool() || (!isPlayer1 && !gameManager.GrabIsPlayer1TurnBool()));
    }

    public void EndTurn()
    {
        if (checkOwnershipAndTurn())
        {
            Debug.Log("In the EndTurn function call we are the owner = " + IsOwner + " and we are player1 = " + isPlayer1 + " and we are on player1's turn = " + gameManager.GrabIsPlayer1TurnBool());
            gameManager.RequestUpdatePlayerTurnServerRpc(isPlayer1);//We need to know who is requesting the update so we know whose actiontext to adjust when this call comes through over the server. the local player adjusts their own text locally
        }
        else if (IsOwner) Debug.Log("It is not our turn so we can't end it right now anyways");
    }


    //function to request the gameManager to have players draw cards, handling general drawing on turn, first turn drawing, and special draw rules
    public void DrawCards(bool isFirstDraw, bool isSpecialDraw, int specialDrawAmount, bool playerDidMullgan)
    {
        //check for first draw conditions, then special draw and lastly we will check for the standard draw that happens at the start of a players turn
        if (isPlayer1 && IsOwner && isFirstDraw)//a bit redundant with the player1 check and isowner but for now will keep it this way only player1 will be calling this 
        {
            gameManager.RequestDrawCardsServerRpc(7, true, true, false);// we need to make sure to set this back to 7 later
            return;//make sure we end the function here
        }
        else if (IsOwner && isSpecialDraw && playerDidMullgan)
        {
            if (isPlayer1)
            {
                gameManager.RequestDrawCardsServerRpc(specialDrawAmount, true, false, true);
            }
            else if (isPlayer1 == false)
            {
                gameManager.RequestDrawCardsServerRpc(specialDrawAmount, false, true, true);
            }
            return;
        }
        else if (IsOwner && isSpecialDraw)//basically a draw that happens because of a card activation ability or effect
        {
            if (isPlayer1)
            {
                gameManager.RequestDrawCardsServerRpc(specialDrawAmount, true, false, false);
            }
            else if (isPlayer1 == false)
            {
                gameManager.RequestDrawCardsServerRpc(specialDrawAmount, false, true, false);
            }
            return;
        }
        else if (checkOwnershipAndTurn())
        {
            Debug.Log("We got to the point where we are requesting a normal draw that happens at start of turn");
            if (isPlayer1)
            {
                gameManager.RequestDrawCardsServerRpc(1, true, false, false);
            }
            else if (isPlayer1 == false)
            {
                gameManager.RequestDrawCardsServerRpc(1, false, true, false);
            }
            return;
        }
    }

}


