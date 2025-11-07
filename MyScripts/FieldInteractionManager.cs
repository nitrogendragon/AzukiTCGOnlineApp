using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.Netcode;
using UnityEngine.UI;
using NUnit.Framework;

public class FieldInteractionManager : NetworkBehaviour
{
    public Vector3 targetFieldPosition; // the field position being targeted
    private List<Vector3> Player1HandAreasLocations = new List<Vector3>();//start empty
    private List<Vector3> Player2HandAreasLocations = new List<Vector3>();//start empty
    private List<bool> OccupiedPlayer1HandAreas = new List<bool>();//start empty
    private List<bool> OccupiedPlayer2HandAreas = new List<bool>();//start empty
    private GameObject cardToEquipWeaponTo; //this will be used in our click checker to pass the equip target entity or leader card to the play card function so we can do stuff with it
    private GameManager gameManager; // reference to our static GameManager objects GameManager script
    private UIManager uiManager; // reference to the players UIManager gameobjects UIManager script
    private AbilitiesManager abilitiesManager; //refernce to the players abilitiesManager which we will use for conditional abilities checks with our raycast to target cards and activate abilities accordingly
    private ulong idOfCardToDiscardWhenPlayingAndFieldSizeMax;
    private GameObject cardToDiscardWhenPlayingAndFieldSizeMax;

    private bool isPlayer1Side; // a bool to know if we hit a spot that is player1s or not
    private bool isPlayer1Alley; // a bool to know if we hit a spot that is player1 alley
    private bool isPlayer1GardenField; // a bool to know if we hit a spot that is player1 garden/field
    private bool isPlayer2Alley; // a bool to know if we hit a spot that is player2 alley
    private bool isPlayer2GardenField; // a bool to know if we hit a spot that is player2 garden/field
    private bool isEquippableEntityOrLeader; // a bool to know if we hit an entity or leader that we can equip to aka our own cards.
    private bool isPlayingMainPhaseSpellCard; // a bool to know if we are playing a spell card which will affect some logic checks regarding same player same field
    private bool isPlayingResponseSpellCard; // a bool to know if we are palying a spell card that can be played in response to an opponents attack declaration and it will affect some logic checks regarding same player same field and whose turn it is
    private bool isPlayingAnyPhaseSpellCard; // a bool to know if we are palying a spell card that can be played in response to an opponents attack declaration and it will affect some logic checks regarding same player same field and whose turn it is

    //the list of all tags for field areas
    private List<string> fieldTagsList = new List<string>
    {
        "Player1FieldArea",//0
        "Player1AlleyArea",//1
        "Player1HandArea",//2
        "Player1DeckArea",//3
        "Player1Discard",//4
        "Player1LeaderArea",//5
        "Player1GateArea",//6
        "Player2FieldArea",//7
        "Player2AlleyArea",//8
        "Player2HandArea",//9
        "Player2DeckArea",//10
        "Player2Discard",//11
        "Player2LeaderArea",//12
        "Player2GateArea"//13
    };

    void Start()
    {
        Vector3 adjustedLoc;
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag(fieldTagsList[2]))
        {
            adjustedLoc = obj.transform.position + new Vector3(0, .1f, 0);//adjust so when cards would be played they will be visible for sure
            Player1HandAreasLocations.Add(obj.transform.position);
            OccupiedPlayer1HandAreas.Add(false);//set each one to false because it isn't ocupied yet
        }
        foreach (GameObject obj in GameObject.FindGameObjectsWithTag(fieldTagsList[9]))
        {
            adjustedLoc = obj.transform.position + new Vector3(0, .1f, 0);//adjust so when cards would be played they will be visible for sure
            Player2HandAreasLocations.Add(obj.transform.position);
            OccupiedPlayer2HandAreas.Add(false);// set each one to false because it isn't occupied yet
        }
        gameManager = GameManager.Instance;
        uiManager = GameObject.Find("UIManager").GetComponent<UIManager>();
        abilitiesManager = GameObject.Find("AbilitiesManager").GetComponent<AbilitiesManager>();
    }

    void Update()
    {
        // Check if the left mouse button is clicked
        if (Input.GetMouseButtonDown(0))
        {
            CheckClickedObjectTagAndRunAppropriateFunction();
        }
    }


    //get the position of one of the card areas on the playing field and return it but slightly modified on the y axis so the card will be rendered above it
    private Vector3 ReturnFieldPosition(GameObject cardArea)
    {
        // Get the current position of the GameObject
        Vector3 currentPosition = cardArea.transform.position;

        // Add 0.1 to the Y-axis
        currentPosition.y += 0.1f;

        // return the new position
        return transform.position = currentPosition;
    }

    private void CheckClickedObjectTagAndRunAppropriateFunction()
    {
        // Create a ray from the camera to the mouse position
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // Perform the raycast
        if (Physics.Raycast(ray, out hit))
        {
            // Get the GameObject that was hit
            GameObject clickedObject = hit.collider.gameObject;
            

            // we are not allowing any card interactions at this time so just end here
            if (abilitiesManager.GrabIsNotAllowingCardInteractions())
            {
                return; //do not continue under these circumstances
            }
            //handle checks for weapons to equip from surge gate ability
            if (abilitiesManager.GrabIsCheckingForWeaponNowEquipped())
            {
                //maybe do something here eventually
            }
            
            //Handle discarding for abilities
            if (abilitiesManager.GrabIsDiscardingCardsInHandForAbility())
            {
                Debug.Log("We are attempting to discard cards in hand");
                if (clickedObject && clickedObject.GetComponent<Card>() && clickedObject.GetComponent<Card>().GrabIsInHand() &&
                    (IsHost && clickedObject.GetComponent<Card>().GrabIsPlayer1Card() || !IsHost && clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == false))
                // (clickedObject.GetComponent<Card>().GrabIsPlayer1Card() && abilitiesManager.GrabIsPlayer1Activating() || abilitiesManager.GrabIsPlayer1Activating() == false && clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == false))//may have to come back to this later
                {
                    Debug.Log("The card clicked was a card in the players hand");
                    Vector3 targetPosition = clickedObject.GetComponent<Card>().GrabIsPlayer1Card() ? GameObject.Find("Player1DiscardArea").transform.position : GameObject.Find("Player2DiscardArea").transform.position;
                    clickedObject.GetComponent<Card>().SetIsInDiscardServerRpc(true);
                    ulong clickObjectNetworkId = clickedObject.GetComponent<NetworkObject>().NetworkObjectId;
                    gameManager.RemoveSpecifiedPlayersCardFromHandListServerRpc(clickedObject.GetComponent<Card>().GrabIsPlayer1Card(), clickObjectNetworkId);//we can't be forgetting to remove the card from our hand now
                    // gameManager.AdjustCardsInHandsLocations(clickedObject.GetComponent<Card>().GrabIsPlayer1Card());//make sure to update our hand card locations
                    clickedObject.GetComponent<Card>().RequestStartMovingServerRpc(targetPosition, .5f);
                    abilitiesManager.UpdateDiscardCountForAbility(1);
                }
                return; // do not continue under these circumstances
            }
            
            //Handle selecting card to apply response abilities to
            if (abilitiesManager.GrabIsSelectingCardToApplyResponseAbilityTo())
            {
                if (clickedObject && clickedObject.GetComponent<Card>() && (clickedObject.GetComponent<Card>().GrabIsEntity() && (clickedObject.GetComponent<Card>().GrabIsInGarden() || clickedObject.GetComponent<Card>().GrabIsInAlley() ||
                    clickedObject.GetComponent<Card>().GrabIsBeingChecked()) || clickedObject.GetComponent<Card>().GrabIsLeader() || clickedObject.GetComponent<Card>().GrabIsBeingChecked())
                    )
                {
                    abilitiesManager.SetCardToApplyResponseAbilityTo(clickedObject);
                    Debug.Log("We have hit a potentially valid card to target with a response ability and it is " + clickedObject.GetComponent<Card>().GrabCardName());
                }
                return;//do not continue under these circumstances
            }

            //Handle selecting card to apply onplay abilities to
            if (abilitiesManager.GrabIsSelectingCardToApplyOnPlayAbilityTo())
            {
                if (clickedObject && clickedObject.GetComponent<Card>() && (clickedObject.GetComponent<Card>().GrabIsEntity() && (clickedObject.GetComponent<Card>().GrabIsInGarden() || clickedObject.GetComponent<Card>().GrabIsInAlley() ||
                    clickedObject.GetComponent<Card>().GrabIsBeingChecked()) || clickedObject.GetComponent<Card>().GrabIsLeader() || clickedObject.GetComponent<Card>().GrabIsBeingChecked())
                    )
                {
                    abilitiesManager.SetCardToApplyOnPlayAbilityTo(clickedObject);
                    Debug.Log("We have hit a potentially valid card to target with a on play ability and it is " + clickedObject.GetComponent<Card>().GrabCardName());
                }
                return;//do not continue under these circumstances
            }
            //Handle selecting card to use end turn ability of
            if (abilitiesManager.GrabIsSelectingCardToActivateEndOfTurnAbility())
            {
                if (clickedObject && clickedObject.GetComponent<Card>() && (clickedObject.GetComponent<Card>().GrabIsEntity() && (clickedObject.GetComponent<Card>().GrabIsInGarden() || clickedObject.GetComponent<Card>().GrabIsInAlley() ||
                    clickedObject.GetComponent<Card>().GrabIsBeingChecked()) || clickedObject.GetComponent<Card>().GrabIsLeader() || clickedObject.GetComponent<Card>().GrabIsBeingChecked())
                    )
                {
                    abilitiesManager.SetCardToRunEndTurnAbilityOf(clickedObject);
                    Debug.Log("We have hit a potentially valid card to target with a end turn ability and it is " + clickedObject.GetComponent<Card>().GrabCardName());
                }
                return;//do not continue under these circumstances
            }
            //handle selecting card to apply onplay abilities to that are in the players hand
            if (abilitiesManager.GrabIsSelectingCardToApplyOnPlayAbilityToInHand())
            {
                if (clickedObject && clickedObject.GetComponent<Card>() && (clickedObject.GetComponent<Card>().GrabIsEntity() && (clickedObject.GetComponent<Card>().GrabIsInHand() ||
                    clickedObject.GetComponent<Card>().GrabIsBeingChecked()) || clickedObject.GetComponent<Card>().GrabIsLeader() || clickedObject.GetComponent<Card>().GrabIsBeingChecked())
                    )
                {
                    abilitiesManager.SetCardToApplyOnPlayAbilityTo(clickedObject);
                    Debug.Log("We have hit a potentially valid card to target with a on play ability and it is " + clickedObject.GetComponent<Card>().GrabCardName());
                }
                return;//do not continue under these circumstances
            }

            //Handle selecting card to apply afterAttacking abilities to
            if (abilitiesManager.GrabIsSelectingCardToApplyAfterAttackingAbilityTo())
            {
                Debug.Log("we are trying to select a card to apply after attacking abilities to");
                if (clickedObject && clickedObject.GetComponent<Card>() && (clickedObject.GetComponent<Card>().GrabIsEntity() && (clickedObject.GetComponent<Card>().GrabIsInGarden() || clickedObject.GetComponent<Card>().GrabIsInAlley() ||
                    clickedObject.GetComponent<Card>().GrabIsBeingChecked()) || clickedObject.GetComponent<Card>().GrabIsLeader() || clickedObject.GetComponent<Card>().GrabIsBeingChecked())
                    )
                {
                    abilitiesManager.SetCardToApplyAfterAttackingAbilityTo(clickedObject);
                    Debug.Log("We have hit a potentially valid card to target with a after attacking ability to and it is " + clickedObject.GetComponent<Card>().GrabCardName());
                }
                else { Debug.Log("in the grabbing card to apply after attacking ability to in fieldinteraction manager click checks, we clicked on something that didn't meet the requirements"); }
                return;//do not continue under these circumstances
            }

            //Handle Selecting Cards to apply once per turn abilities to
            if (abilitiesManager.GrabIsSelectingCardToApplyOncePerTurnAbilityTo())
            {
                if (clickedObject && clickedObject.GetComponent<Card>() && (clickedObject.GetComponent<Card>().GrabIsEntity() && (clickedObject.GetComponent<Card>().GrabIsInGarden() || clickedObject.GetComponent<Card>().GrabIsInAlley() ||
                    clickedObject.GetComponent<Card>().GrabIsBeingChecked()) || clickedObject.GetComponent<Card>().GrabIsLeader() || clickedObject.GetComponent<Card>().GrabIsBeingChecked())
                    )
                {
                    abilitiesManager.SetCardToApplyOncePerTurnAbilityTo(clickedObject);
                    Debug.Log("We have hit a potentially valid card to target with a once per turn ability and it is " + clickedObject.GetComponent<Card>().GrabCardName());
                }
                return;//do not continue under these circumstances
            }
            

            //Handle selecting card to apply main abilities to
            if (abilitiesManager.GrabIsSelectingCardToApplyMainAbilityTo())
            {
                if (clickedObject && clickedObject.GetComponent<Card>() && (clickedObject.GetComponent<Card>().GrabIsEntity() && (clickedObject.GetComponent<Card>().GrabIsInGarden() || clickedObject.GetComponent<Card>().GrabIsInAlley() ||
                clickedObject.GetComponent<Card>().GrabIsBeingChecked()) || clickedObject.GetComponent<Card>().GrabIsLeader() || clickedObject.GetComponent<Card>().GrabIsBeingChecked())
                    )
                {
                    abilitiesManager.SetCardToApplyMainAbilityTo(clickedObject);
                    Debug.Log("We have hit a potentially valid card to target with a main ability and it is " + clickedObject.GetComponent<Card>().GrabCardName());
                }
                else if (clickedObject && clickedObject.GetComponent<Card>())
                {
                    Debug.Log("invalid target hit" + clickedObject.GetComponent<Card>().GrabCardName());
                }
                else { Debug.Log("At least we know the selecting card to apply main ability to is running rn"); }
                return;//do not continue under these circumstances
            }


                    //check if we hit player1's or player2's side of the field and update isPlayer1Side bool accordingly. the first 7 indices belong to player1, the rest to player2
            for (int index = 0; index < 14; index++)
            {
                if (index < 7 && clickedObject.CompareTag(fieldTagsList[index])) { isPlayer1Side = true; Debug.Log("the side is player1's " + isPlayer1Side); break; }
                else if (clickedObject.CompareTag(fieldTagsList[index])) { isPlayer1Side = false; Debug.Log("the side is player1's " + isPlayer1Side); break; }
            }
            
            //extra checks for clicking on cards, this is meant for situations where we are trying to equip weapons


            //check if it is player1 or player2 alley or garden and update some variables accordingly
            if (clickedObject == null)
            {
                //reset targetFieldPosition
                targetFieldPosition = new Vector3(0, 0, 0);
                //reset our playerxalley/gardenfield bools, weapon bool, and spell bools
                isPlayer1Alley = false; isPlayer1GardenField = false; isPlayer2Alley = false; isPlayer2GardenField = false;
                isEquippableEntityOrLeader = false; isPlayingMainPhaseSpellCard = false; isPlayingResponseSpellCard = false; isPlayingAnyPhaseSpellCard = false;
                Debug.Log("Clicked on an object without the specified tag, targetFieldPosition has been reset to " + targetFieldPosition);
                return;//end function after some cleanup
            }
            // if(abilitiesManager.GrabIsDecidingAbilityOptionToUse()){ Debug.Log("We were deciding whether or not to use an ability so we couldn't do anything else"); return; }

            //Handle clicks when Leader or Portal Card is selected
            if (clickedObject && uiManager.GrabLastSelectedCard() != null && (uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsLeader() || uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsGate()) && clickedObject == GameObject.Find("ActivationZone") &&
                gameManager.GrabIsAttackingPlayerActivatingAfterAttackingAbilities() == false &&
                gameManager.GrabIsDefendingPlayerActivatingWhenAttackedAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingWhenAttackingAbilities() == false)
            {
                Debug.Log("we had a leader selected and clicked on the activation zone so we should start the whenleaderabilityusedchecks");
                StartCoroutine(abilitiesManager.WhenActivatableAbilityUsedChecks(uiManager.GrabLastSelectedCard()));
            }

            //Handle clicks When Entity in Alley or garden is selected that has activatable ability
            else if (gameManager.GrabIsDefendingPlayerSelectingBlocker() == false && clickedObject && uiManager.GrabLastSelectedCard() != null && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsEntity() &&
                (uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabCardName() == "Raimaru the Stolen" || uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsInAlley() || uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsInGarden()) &&
                   uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsFrozen() == false && clickedObject == GameObject.Find("ActivationZone") && gameManager.GrabIsDefendingPlayerActivatingWhenAttackedAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingWhenAttackingAbilities() == false)
            {
                Debug.Log("We had a entity selected that was in the alley so we are going to check for  activation abilities");
                StartCoroutine(abilitiesManager.WhenActivatableAbilityUsedChecks(uiManager.GrabLastSelectedCard()));
            }    



            //Handle defender card selection when it is defenderselectionphase and we are not in any other combat related phase
            if (gameManager.GrabIsDefendingPlayerActivatingResponseCardsOrAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingAfterAttackingAbilities() == false &&
                gameManager.GrabIsDefendingPlayerActivatingWhenAttackedAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingWhenAttackingAbilities() == false &&

                uiManager.GrabLastSelectedCard() && clickedObject && clickedObject.gameObject == GameObject.Find("ActivationZone") &&
                (gameManager.GrabDefendingPlayerIsPlayer1() && gameManager.GrabIsDefendingPlayerSelectingBlocker() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card() ||
                    gameManager.GrabDefendingPlayerIsPlayer1() == false && gameManager.GrabIsDefendingPlayerSelectingBlocker() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card() == false)
                 && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabHasDefenderAbility() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsUntapped() &&
                uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsFrozen() == false && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsInGarden())
            {
                Debug.Log("we got here in the defender step");
                ulong defenderCardNetworkID = uiManager.GrabLastSelectedCard().GetComponent<NetworkObject>().NetworkObjectId;
                Debug.Log("The defender selecteds id is: " + defenderCardNetworkID.ToString());
                Debug.Log("Player 1 or Player 2 while being the defender has a defender selected and clicked on the playing field");
                StartCoroutine(gameManager.HandleWhenAttackedAbilities());//this runs when we switch to a new defender when clicking the activation zone
                gameManager.RequestDefenderBeSetAndMoveToWhenAttackedServerRpc(defenderCardNetworkID, true);
            }
            else
            {
                // Debug.Log("The card selected " + uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabCardName() + " is  a defender? = " + uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabHasDefenderAbility() +
                // "And also the clicked object was the Playing Field = " + clickedObject.gameObject.name);
                // Debug.Log("  Last selected card = " +uiManager.GrabLastSelectedCard() + " clickedObject  " + clickedObject + " defendingplayerisplayer1 = " +
                // gameManager.GrabDefendingPlayerIsPlayer1() + " isdefendingplayerselectingblocker = " + gameManager.GrabIsDefendingPlayerSelectingBlocker() + " ishost = " + IsHost);
            }

            //Let's try to handle battle logic attack click interaction 
            // here when we are not in defender selection phase and not in response selection phase
            //We can run the start of Attack function if we have a card selected and we clicked on a card, 
            //we cant be in any other phases when trying to attack other than theoretical main phase which we don't keep track of
            //the attacking card needs to be in the garden or be a leader and the card being attacked needs to be either an entity in the garden or a leader
            if (uiManager.GrabLastSelectedCard() != null && gameManager.GrabIsDefendingPlayerSelectingBlocker() == false && gameManager.GrabIsDefendingPlayerActivatingResponseCardsOrAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingAfterAttackingAbilities() == false &&
                gameManager.GrabIsDefendingPlayerActivatingWhenAttackedAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingWhenAttackingAbilities() == false &&

                (uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsInGarden() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsEntity() &&
                uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsUntapped() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabHasSummoningSickness() == false
                || uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsLeader() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsUntapped())

                && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsFrozen() == false && clickedObject.GetComponent<Card>() && clickedObject.GetComponent<Card>().GrabIsPlayer1Card() != uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card() &&
                //either we can attack alley units or we are attacking a tapped garden entity or leader
                ((uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabHasAlleyAttackAbility() && clickedObject.GetComponent<Card>().GrabIsEntity() && clickedObject.GetComponent<Card>().GrabIsInAlley()) ||
                (clickedObject.GetComponent<Card>().GrabIsEntity() && clickedObject.GetComponent<Card>().GrabIsInGarden() && clickedObject.GetComponent<Card>().GrabIsUntapped() == false) ||
                    clickedObject.GetComponent<Card>().GrabIsLeader())
                )
            {
                gameManager.SetInitialAttackTargetCardIdServerRpc(clickedObject.GetComponent<NetworkObject>().NetworkObjectId);//we will set the clicked card as the temp attack target / defender card
                //we will pass the clicked object which is the attack target and we will pass the uiManagers last selected card which is the attacker
                CheckCanAttackAndRequestAttack(clickedObject, uiManager.GrabLastSelectedCard());
                return;//just in case this is messing something up
            }








            //handle playing entities in open field spaces
            //handle player1 garden tag 0
            else if (((clickedObject.CompareTag(fieldTagsList[0]) && uiManager.GrabLastSelectedCard() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsEntity()) ||
                (clickedObject.GetComponent<Card>() && clickedObject.GetComponent<Card>().GrabIsInGarden() && clickedObject.GetComponent<Card>().GrabIsPlayer1Card() && uiManager.GrabLastSelectedCard() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsEntity() &&
                        clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card() &&
                    gameManager.FindAllEntitiesInTargetArea(true, false, true, false, false, false).Length >= 5)) &&
                gameManager.GrabIsDefendingPlayerSelectingBlocker() == false && gameManager.GrabIsDefendingPlayerActivatingResponseCardsOrAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingAfterAttackingAbilities() == false &&
                gameManager.GrabIsDefendingPlayerActivatingWhenAttackedAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingWhenAttackingAbilities() == false)
            {
                isPlayer1GardenField = true; isPlayer1Alley = false; isPlayer2GardenField = false; isPlayer2Alley = false; targetFieldPosition = ReturnFieldPosition(clickedObject);
                if (clickedObject.GetComponent<Card>() && clickedObject.GetComponent<Card>().GrabIsEntity() && clickedObject.GetComponent<Card>().GrabIsInGarden() && gameManager.FindAllEntitiesInTargetArea(true, false, true, false, false, false).Length >= 5 &&
                    clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card())
                { isPlayer1Side = true; cardToDiscardWhenPlayingAndFieldSizeMax = clickedObject; Debug.Log("We are going to discard a entity in player 1 garden to play a new entity"); }//we will store this just in case regardless
                else { cardToDiscardWhenPlayingAndFieldSizeMax = null; Debug.Log("We are not going to discard a entity in player 1 garden to play a new entity"); }
            }

            //handle player1 alley tag 1
            else if (((clickedObject.CompareTag(fieldTagsList[1]) && uiManager.GrabLastSelectedCard() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsEntity()) ||
                (clickedObject.GetComponent<Card>() && clickedObject.GetComponent<Card>().GrabIsInAlley() && clickedObject.GetComponent<Card>().GrabIsPlayer1Card() && uiManager.GrabLastSelectedCard() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsEntity() &&
                    clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card() &&
                    gameManager.FindAllEntitiesInTargetArea(true, true, false, false, false, false).Length >= 5)) &&
                gameManager.GrabIsDefendingPlayerSelectingBlocker() == false && gameManager.GrabIsDefendingPlayerActivatingResponseCardsOrAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingAfterAttackingAbilities() == false &&
                gameManager.GrabIsDefendingPlayerActivatingWhenAttackedAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingWhenAttackingAbilities() == false)
            {
                isPlayer1GardenField = false; isPlayer1Alley = true; isPlayer2GardenField = false; isPlayer2Alley = false; targetFieldPosition = ReturnFieldPosition(clickedObject);
                if (clickedObject.GetComponent<Card>() && clickedObject.GetComponent<Card>().GrabIsEntity() && clickedObject.GetComponent<Card>().GrabIsInAlley() && gameManager.FindAllEntitiesInTargetArea(true, true, false, false, false, false).Length >= 5 &&
                    clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card())
                { isPlayer1Side = true; cardToDiscardWhenPlayingAndFieldSizeMax = clickedObject; Debug.Log("We are going to discard a entity in player 1 alley to play a new entity"); }//we will store this just in case regardless
                else { cardToDiscardWhenPlayingAndFieldSizeMax = null; Debug.Log("We are not going to discard a entity in player 1 alley to play a new entity"); }
            }

            //handle player2 garden tag 7
            else if (((clickedObject.CompareTag(fieldTagsList[7]) && uiManager.GrabLastSelectedCard() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsEntity()) ||
                (clickedObject.GetComponent<Card>() && clickedObject.GetComponent<Card>().GrabIsInGarden() && clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == false && uiManager.GrabLastSelectedCard() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsEntity() &&
                    clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card() &&
                    gameManager.FindAllEntitiesInTargetArea(false, false, true, false, false, false).Length >= 5)) &&
                gameManager.GrabIsDefendingPlayerSelectingBlocker() == false && gameManager.GrabIsDefendingPlayerActivatingResponseCardsOrAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingAfterAttackingAbilities() == false &&
                gameManager.GrabIsDefendingPlayerActivatingWhenAttackedAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingWhenAttackingAbilities() == false)
            {
                isPlayer1GardenField = false; isPlayer1Alley = false; isPlayer2GardenField = true; isPlayer2Alley = false; targetFieldPosition = ReturnFieldPosition(clickedObject);
                if (clickedObject.GetComponent<Card>() && clickedObject.GetComponent<Card>().GrabIsEntity() && clickedObject.GetComponent<Card>().GrabIsInGarden() && gameManager.FindAllEntitiesInTargetArea(false, false, true, false, false, false).Length >= 5 &&
                    clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card())
                { isPlayer1Side = false; cardToDiscardWhenPlayingAndFieldSizeMax = clickedObject; Debug.Log("We are going to discard a entity in player 2 garden to play a new entity"); }//we will store this just in case regardless
                else { cardToDiscardWhenPlayingAndFieldSizeMax = null; Debug.Log("We are not going to discard a entity in player 2 garden to play a new entity"); }
            }

            //handle player2 alley tag 8
            else if (((clickedObject.CompareTag(fieldTagsList[8]) && uiManager.GrabLastSelectedCard() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsEntity()) ||
                (clickedObject.GetComponent<Card>() && clickedObject.GetComponent<Card>().GrabIsInAlley() && clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == false && uiManager.GrabLastSelectedCard() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsEntity() &&
                    clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card() &&
                    gameManager.FindAllEntitiesInTargetArea(false, true, false, false, false, false).Length >= 5)) &&
                gameManager.GrabIsDefendingPlayerSelectingBlocker() == false && gameManager.GrabIsDefendingPlayerActivatingResponseCardsOrAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingAfterAttackingAbilities() == false &&
                gameManager.GrabIsDefendingPlayerActivatingWhenAttackedAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingWhenAttackingAbilities() == false)
            {
                isPlayer1GardenField = false; isPlayer1Alley = false; isPlayer2GardenField = false; isPlayer2Alley = true; targetFieldPosition = ReturnFieldPosition(clickedObject);
                if (clickedObject.GetComponent<Card>() && clickedObject.GetComponent<Card>().GrabIsEntity() && clickedObject.GetComponent<Card>().GrabIsInAlley() && gameManager.FindAllEntitiesInTargetArea(false, true, false, false, false, false).Length >= 5 &&
                    clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card())
                { isPlayer1Side = false; cardToDiscardWhenPlayingAndFieldSizeMax = clickedObject; Debug.Log("We are going to discard a entity in player 2 alley to play a new entity"); }//we will store this just in case regardless
                else{ cardToDiscardWhenPlayingAndFieldSizeMax = null; Debug.Log("We are not going to discard a entity in player 1 alley to play a new entity"); }
            }








            //handle if we have selected a weapon that is not equipped and clicked on an entity or leader that is ours and is in play in the alley or gardenfield and we're not in combat
            else if (clickedObject && clickedObject.CompareTag("Card") && uiManager.GrabLastSelectedCard() != null &&
            gameManager.GrabIsDefendingPlayerSelectingBlocker() == false && gameManager.GrabIsDefendingPlayerActivatingResponseCardsOrAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingAfterAttackingAbilities() == false &&
                gameManager.GrabIsDefendingPlayerActivatingWhenAttackedAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingWhenAttackingAbilities() == false &&
            (clickedObject.GetComponent<Card>().GrabIsEntity() || clickedObject.GetComponent<Card>().GrabIsLeader())
            && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsWeapon() && !uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabWeaponIsEquipped())
            {
                Debug.Log("we were trying to play a weapon card and we did indeed click on a card that was a entity or leader card");
                //making sure the selected card and the clicked on card are both player1 or player2s cards because we can't put weapons on the other players cards... at least not right now
                if ((clickedObject.GetComponent<Card>().GrabIsPlayer1Card() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card() ||
                    clickedObject.GetComponent<Card>().GrabIsPlayer1Card() == false && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card() == false) &&
                        (clickedObject.GetComponent<Card>().GrabIsInAlley() == true || clickedObject.GetComponent<Card>().GrabIsInGarden() == true) || clickedObject.GetComponent<Card>().GrabIsLeader() == true)
                {
                    //handle special cases where we only have one potential entity we can equip to for example
                    if((abilitiesManager.GrabIsEquippingOnlyToSpecialCard() && clickedObject.GetComponent<NetworkObject>().NetworkObjectId == abilitiesManager.GrabIdOfSpecialCardToEquipTo()) || abilitiesManager.GrabIsEquippingOnlyToSpecialCard() == false)
                    {
                        
                        Debug.Log("We confirmed we click on a card that is ours when trying to equip a weapon");
                        isPlayer1Side = clickedObject.GetComponent<Card>().GrabIsPlayer1Card() ? true : false;//set player 1 side appropriately for future verification
                        isEquippableEntityOrLeader = true;
                        targetFieldPosition = ReturnFieldPosition(clickedObject);
                        cardToEquipWeaponTo = clickedObject.gameObject;
                        //adjust downward on Z axis and lower on y axis for equip purposes
                        targetFieldPosition.y -= .36f;

                        targetFieldPosition.z -= isPlayer1Side ? 1f : -1f;//we subtract 1 if player1side otherwise we add 1 / subtract -1 to properly adjust the weapon cards position 
                    } 
                }
            }
            //handle if we have selected a spell and clicked on any card that is an entity or leader, it doesn't matter whose it is to me at least not rn
            else if (uiManager.GrabLastSelectedCard() != null && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsSpell() && clickedObject != null &&
                 clickedObject.gameObject == GameObject.Find("ActivationZone"))
            {
                Debug.Log("We at least know we're working with a spell card here");

                if (clickedObject.GetComponent<Card>())
                {
                    isPlayer1Side = clickedObject.GetComponent<Card>().GrabIsPlayer1Card() ? true : false;//set player 1 side appropriately for future verification
                }

                //handle spells that are main and respones spells
                if (gameManager.GrabIsDefendingPlayerSelectingBlocker() == false && gameManager.GrabIsAttackingPlayerActivatingAfterAttackingAbilities() == false &&
                    gameManager.GrabIsDefendingPlayerActivatingWhenAttackedAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingWhenAttackingAbilities() == false &&
                    uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabHasMainAbility() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabHasResponseAbility())
                { isPlayingAnyPhaseSpellCard = true; Debug.Log("We are playing a main/response phase spell " + isPlayingAnyPhaseSpellCard); } // we want to let the game know we are playing a spell card that can be activated during the main phase on the players turn


                else if (gameManager.GrabIsDefendingPlayerSelectingBlocker() == false && gameManager.GrabIsDefendingPlayerActivatingResponseCardsOrAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingAfterAttackingAbilities() == false &&
                        gameManager.GrabIsDefendingPlayerActivatingWhenAttackedAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingWhenAttackingAbilities() == false &&
                        uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabHasMainAbility())
                { isPlayingMainPhaseSpellCard = true; Debug.Log("We are playing a main phase spell " + isPlayingMainPhaseSpellCard); } // we want to let the game know we are playing a spell card that can be activated during the main phase on the players turn


                //to play a response spell we need to make sure it is not blockerselection phase, and it is defendingplayeractivatingresponsecardsorabilities phase and the card has response abilities
                else if (gameManager.GrabIsDefendingPlayerSelectingBlocker() == false && gameManager.GrabIsAttackingPlayerActivatingAfterAttackingAbilities() == false &&
                    gameManager.GrabIsDefendingPlayerActivatingWhenAttackedAbilities() == false && gameManager.GrabIsAttackingPlayerActivatingWhenAttackingAbilities() == false &&
                    gameManager.GrabIsDefendingPlayerActivatingResponseCardsOrAbilities() && uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabHasResponseAbility())
                { isPlayingResponseSpellCard = true; Debug.Log("We are playing a response spell " + isPlayingResponseSpellCard); } // we want to let the game know that this card is a response type so it is played on the opponents turn

                if (uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card())
                { targetFieldPosition = GameObject.Find("Player1DiscardArea").transform.position; }//use host check to determine if spell card will go to player 1 discard.. this is backwards i know but it works soo...

                else if (uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsPlayer1Card() == false)
                { targetFieldPosition = GameObject.Find("Player2DiscardArea").transform.position; }//use host check to determine if spell card will go to player 2 discard. this is backwards i know but it works soo...
                Debug.Log("target field position or discard location when playing spell will be " + targetFieldPosition);


            }
            else
            {
                //reset targetFieldPosition
                targetFieldPosition = new Vector3(0, 0, 0);
                //reset our playerxalley/gardenfield bools, weapon bool, and spell bools
                isPlayer1Alley = false; isPlayer1GardenField = false; isPlayer2Alley = false; isPlayer2GardenField = false;
                isEquippableEntityOrLeader = false; isPlayingMainPhaseSpellCard = false; isPlayingResponseSpellCard = false; isPlayingAnyPhaseSpellCard = false;
                Debug.Log("Clicked on an object without the specified tag, targetFieldPosition has been reset to " + targetFieldPosition);
            }

            //Handle Playing Cards when we meet requirements which we need to basically not be played already for this to happen
            if (uiManager.GrabLastSelectedCard() != null && (uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsInAlley() || uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsInGarden() || uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabWeaponIsEquipped() ||
                uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsInDeck() || uiManager.GrabLastSelectedCard().GetComponent<Card>().GrabIsInDiscard()))
            {
                //Do nothing or maybe handle exceptions        
            }
            else
            {
                CheckCanPlayAndRequestPlayCard(cardToEquipWeaponTo);
            }
        }
    }

    private void CheckCanAttackAndRequestAttack(GameObject AttackTargetCard, GameObject AttackingCard)
    {
        CardButtonHandler cbhScript = GameObject.Find("ActionButton").GetComponent<CardButtonHandler>();
        Player player = NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<Player>();
        if (cbhScript.GetSelectedCards(player.GrabIsPlayer1Bool()).Count == 0) { Debug.Log("we didn't have any cards selected when we ran the check"); return; }// don't continue further if we don't have a selected card
        //make sure we have a player and that the right player is trying to attack on their turn
        if (player && cbhScript.VerifyRightPlayerRightTurn())
        {
            cbhScript.RemoveOnEndTurnButtonClickedListener();//we dont want the attacker or curent players turn player to be able to end their turn until the attack phase ends
            gameManager.StartAttack(AttackTargetCard, AttackingCard);
            if (AttackTargetCard.GetComponent<Card>().GrabIsPlayer1Card()) { uiManager.ResetLastSelectedForDefendingPlayerServerRpc(true); }//reset for player 1 so they can't automatically accidentally select defender or otw
            else if(AttackTargetCard.GetComponent<Card>().GrabIsPlayer1Card() == false){ uiManager.ResetLastSelectedForDefendingPlayerServerRpc(false); }//reset for player 2 so they can't automatically accidentally select defender or otw
        }
    }


    
    private void CheckCanPlayAndRequestPlayCard(GameObject cardToEquipWeaponTo)
    {
        if (isPlayer1Alley == false && isPlayer1GardenField == false && isPlayer2Alley == false && isPlayer2GardenField == false &&
             isEquippableEntityOrLeader == false && isPlayingMainPhaseSpellCard == false && isPlayingResponseSpellCard == false && isPlayingAnyPhaseSpellCard == false) { return; }//we do not proceed if we didn't click on a field or equippable entity or leader, playing a spell etc
        CardButtonHandler cbhScript = GameObject.Find("ActionButton").GetComponent<CardButtonHandler>();
        Player player = NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<Player>();
        if (cbhScript.GetSelectedCards(player.GrabIsPlayer1Bool()).Count == 0) { Debug.Log("we didn't have any cards selected when we ran the check"); return; }// don't continue further if we don't have a selected card
        //make sure we have a player and that the right player is trying to play cards on their side of the field. otherwise we don't do anything further
        if (player && (cbhScript.VerifyRightPlayerRightSideRightTurn() && !isPlayingMainPhaseSpellCard && !isPlayingResponseSpellCard || isPlayingAnyPhaseSpellCard ||
            (isPlayingMainPhaseSpellCard && cbhScript.VerifyRightPlayerRightTurn()) || isPlayingResponseSpellCard && cbhScript.VerifyRightPlayerOpponentsTurn()))
        {
            Debug.Log("We got past all the checks so we either are on the right side, player and turn for playing entities and weapons, we're playing a main spell on right turn for right player or a response spell on opponents turn," +
                " and ofc we can play on our turn or can play on opponents turn");
            Vector3 newCardPosition = targetFieldPosition;
            Debug.Log("When we went to play the card the target location was " + newCardPosition);

            //make sure we have a target before we try to play a card and that we have selected a card to play
            if (newCardPosition != null && newCardPosition != new Vector3(0, 0, 0))
            {

                gameManager.PlayCard(newCardPosition, cbhScript.GetSelectedCards(player.GrabIsPlayer1Bool())[0], GrabIsPlayer1Alley(), GrabIsPlayer1GardenField(),
                    GrabIsPlayer2Alley(), GrabIsPlayer2GardenField(), cardToEquipWeaponTo, cardToDiscardWhenPlayingAndFieldSizeMax);
            }
            else
            {
                Debug.Log("No valid target, card will not be played");
            }
            cardToDiscardWhenPlayingAndFieldSizeMax = null; //just some cleanup
        }


    }



    public bool GrabIsPlayer1SideBool()
    {
        //Debug.Log("The current side when calling grabisplayer1sidebool() is player1s  " + isPlayer1Side);
        return isPlayer1Side;
    }

    public bool GrabIsPlayer1Alley()
    {
        return isPlayer1Alley;
    }
    public bool GrabIsPlayer2Alley()
    {
        return isPlayer2Alley;
    }
    public bool GrabIsPlayer1GardenField()
    {
        return isPlayer1GardenField;
    }
    public bool GrabIsPlayer2GardenField()
    {
        return isPlayer2GardenField;
    }

    public string GrabFieldTag(int i)
    {
        return fieldTagsList[i];
    }

    public Vector3 GrabSelectedLocalPlayerHandArea(bool isPlayer1, int index)
    {
        if (isPlayer1 ? index >= 0 && Player1HandAreasLocations.Count >= index : index >= 0 && Player2HandAreasLocations.Count >= index)
        {
            return isPlayer1 ? Player1HandAreasLocations[index] : Player2HandAreasLocations[index];
        }
        return Vector3.zero;//we were out of range or the index was negative
    }

    public Vector3 GrabTargetHandLocation(bool isPlayer1, int index)
    {
        Debug.Log("We have 10 hand areas so the highest index we can work with is 9 and the index in this case = " + index);
        return isPlayer1 ? Player1HandAreasLocations[index] : Player2HandAreasLocations[index];
    }
    //based on which player it is we see if the handarea at the specified index is occupied
    // public bool CheckOccupiedHandSpaces(bool isPlayer1, int index)
    // {
    //     Debug.Log(index + "is the index in our check occupiedHandSpaces and this is player1 sending this = " + isPlayer1);
    //     return isPlayer1 ? OccupiedPlayer1HandAreas[index] : OccupiedPlayer2HandAreas[index];
    // }

    // public List<bool> GrabOccupiedHandSpaces(bool isPlayer1)
    // {
    //     return isPlayer1 ? OccupiedPlayer1HandAreas : OccupiedPlayer2HandAreas;
    // }

    // //Based on player if we are adding a card to the hand we set to true otw to false at the specified index
    // public void UpdateOccupiedHandSpaces(bool isPlayer1, bool isAdding, int index, int timesToUpdate)
    // {
    //     if (isAdding)
    //     {
    //         for (int i = index; i < index + timesToUpdate; i++)
    //         {


    //             if (isPlayer1 && i < OccupiedPlayer1HandAreas.Count) //check for player1 and make sure we aren't past the bounds of our hand list
    //             {
    //                 OccupiedPlayer1HandAreas[i] = true;
    //                 Debug.Log("After adding to it, OccupiedPlayer1HandAreas[" + i + "] is :" + OccupiedPlayer1HandAreas[i]);
    //             }
    //             else if (!isPlayer1 && i < OccupiedPlayer2HandAreas.Count) //check for player2 and make sure we aren't past the bounds of our hand list
    //             {

    //                 OccupiedPlayer2HandAreas[i] = true;
    //                 Debug.Log("After adding to it, OccupiedPlayer2HandAreas["+i+"] is: " + OccupiedPlayer2HandAreas[i]);
    //             }
    //         }
    //     }
    //     else//removing cards and thus setting to false
    //     {
    //         for (int i = index; i < index + timesToUpdate; i++)
    //         {
    //             if (isPlayer1 && i < OccupiedPlayer1HandAreas.Count)
    //             {
    //                 OccupiedPlayer1HandAreas[i] = false;
    //                 Debug.Log("After removing from it, Player1HandAreas["+i+"] is: " + OccupiedPlayer1HandAreas[i]);
    //             }
    //             else if( !isPlayer1 && i < OccupiedPlayer2HandAreas.Count)
    //             {
    //                 OccupiedPlayer2HandAreas[i] = false;
    //                 Debug.Log("After removing from it, Player2HandAreas[" + i + "] is: " + OccupiedPlayer2HandAreas[i]);
    //             }
    //         }
    //     }
    // }

}
