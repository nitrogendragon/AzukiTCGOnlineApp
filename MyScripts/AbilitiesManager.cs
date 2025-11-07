using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using TMPro;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

using UnityEngine.UI;

public class AbilitiesManager : NetworkBehaviour
{
    CardButtonHandler cbh;

    Card attackerScript;
    ulong specialCardToEquipToId;//the id of the special card to equip to when we are using special card parameters
    private bool isCheckingForAbilityActivation; // we will update and pass this through to determine if we are deciding to activate an ability and when we have finished activating
    // private bool isPlayer1Activating; // we will update and pass this through to determine if we are deciding to activate an ability and when we have finished activating
    private bool isDiscardingCardsForAbility; // a bool to let us know we are discarding cards
    private int cardsDiscardedForAbilitySoFar; // an int to keep track of how many cards have been discarded
    private GameObject cardToApplyResponseAbilityTo; // a varaible reference to use for selecting cards and applying various effects to them from response abilities
    private GameObject cardToApplyMainAbilityTo; // a varaible reference to use for selecting cards and applying various effects to them from main abilities
    private GameObject cardToApplyOncePerTurnAbilityTo; // a variable reference to use for selecting cards and applying various effects to them from once per turn abilities
    private GameObject cardToApplyOnPlayAbilityTo; // a variable reference to use for selecting cards and applying various effects to them from on play abilities
    private GameObject cardToApplyAfterAttackingAbilityTo; // a variable reference to use for selecting cards and applying various effects to them from after attacking abilities
    private GameObject cardToApplyAbilityToHolder; //we will use as a general reference gameobject holder that we can then set one of the above cardtoApplyXTo gameobjects to
    private GameObject cardToRunEndTurnAbilityOf;// card to run end turn ability of gameobject reference holder
    private bool isEquippingOnlyToSpecialCard;//used in cases where we only want to equip to a single specifc card
    private bool isSelectingCardToApplyOnPlayAbilityTo; // bool reference for when wea re selecting cards to apply on play ability effects to
    private bool isSelectingCardToApplyOnPlayAbilityToInHand; // bool reference for when wea re selecting cards to apply on play ability effects to
    private bool isActivatingAbilityOption1; // we will update and pass this through to determine if we are activating an ability or not when the ability is up to the player to decide if they want to use it or not
    private bool isActivatingAbilityOption2; // we will update and pass this through to determine if we are activating an ability or not when the ability is up to the player to decide if they want to use it or not
    private bool isSelectingCardToApplyResponseAbilityTo; // bool to reference for when we are selecting cards to apply response ability effects to
    private bool isSelectingCardToApplyMainAbilityTo; // bool to reference for when we are selecting cards to apply response ability effects to
    private bool isSelectingCardToApplyOncePerTurnAbilityTo; // bool to reference for when we are selecting cards to apply once per turn ability effects to
    private bool isSelectingCardToApplyAfterAttackingAbilityTo; // bool to reference for when we are selecting cards to apply after attacking ability effects to
    private bool isSelectingEndOfTurnCardToActivate; // for end of turn ability activations
    private bool isCheckingForLeaderAbilityActivation; // bool to reference for when leaders are activating their abilities
    private bool isCheckingForWeaponNowEquipped; // bool that will reference whether our checked weapons from say discard, if any of them have become equipped
    private bool isNotAllowingCardInteractions; // bool that will be used to determine if card interactions are temporarily disabled
    private bool isDecidingAbilityOptionToUse; // true when deciding what to ability option to choose
    private GameObject Player1HandCover;
    private GameObject Player2HandCover;
    private GameObject Player1LeaderGateCover;
    private GameObject Player2LeaderGateCover;
    private GameObject Player1FieldCover;
    private GameObject Player2FieldCover;
    private GameObject ActivationZoneCover;
    GameManager gameManager;
    UIManager uiManager;
    void Start()
    {
        cbh = GameObject.Find("ActionButton").GetComponent<CardButtonHandler>();
        uiManager = GameObject.Find("UIManager").GetComponent<UIManager>();
        gameManager = GameManager.Instance;
        Player1HandCover = GameObject.Find("Player1HandCover");
        Player2HandCover = GameObject.Find("Player2HandCover");
        Player1LeaderGateCover = GameObject.Find("Player1LeaderGateCover");
        Player2LeaderGateCover = GameObject.Find("Player2LeaderGateCover");
        Player1FieldCover = GameObject.Find("Player1FieldCover");
        Player2FieldCover = GameObject.Find("Player2FieldCover");
        ActivationZoneCover = GameObject.Find("ActivationZoneCover");
        Player1HandCover.SetActive(false);
        Player2HandCover.SetActive(false);
        Player1LeaderGateCover.SetActive(false);
        Player2LeaderGateCover.SetActive(false);
        Player1FieldCover.SetActive(false);
        Player2FieldCover.SetActive(false);

    }
    public bool GrabIsDiscardingCardsInHandForAbility()
    {
        return isDiscardingCardsForAbility;
    }
    public bool GrabIsSelectingCardToActivateEndOfTurnAbility()
    {
        return isSelectingEndOfTurnCardToActivate;
    }
    public bool GrabIsNotAllowingCardInteractions()
    {
        return isNotAllowingCardInteractions;
    }
    public bool GrabIsCheckingForWeaponNowEquipped()
    {
        return isCheckingForWeaponNowEquipped;
    }
    // public bool GrabIsPlayer1Activating()
    // {
    //     return isPlayer1Activating;
    // }
    public bool GrabIsSelectingCardToApplyOnPlayAbilityTo()
    {
        return isSelectingCardToApplyOnPlayAbilityTo;
    }
    public bool GrabIsEquippingOnlyToSpecialCard()
    {
        return isEquippingOnlyToSpecialCard;
    }
    public ulong GrabIdOfSpecialCardToEquipTo()
    {
        return specialCardToEquipToId;
    }
    public bool GrabIsSelectingCardToApplyOnPlayAbilityToInHand()
    {
        return isSelectingCardToApplyOnPlayAbilityToInHand;
    }
    public bool GrabIsSelectingCardToApplyAfterAttackingAbilityTo()
    {
        return isSelectingCardToApplyAfterAttackingAbilityTo;
    }
    public bool GrabIsSelectingCardToApplyResponseAbilityTo()
    {
        return isSelectingCardToApplyResponseAbilityTo;
    }
    public bool GrabIsSelectingCardToApplyMainAbilityTo()
    {
        return isSelectingCardToApplyMainAbilityTo;
    }
    public bool GrabIsSelectingCardToApplyOncePerTurnAbilityTo()
    {
        return isSelectingCardToApplyOncePerTurnAbilityTo;
    }
    public void UpdateDiscardCountForAbility(int newVal)
    {
        cardsDiscardedForAbilitySoFar += newVal;
    }

    public void SetCardToApplyOnPlayAbilityTo(GameObject targetCard)
    {
        cardToApplyOnPlayAbilityTo = targetCard;
    }
    public void SetCardToRunEndTurnAbilityOf(GameObject targetCard)
    {
        cardToRunEndTurnAbilityOf = targetCard;
    }
    public void SetCardToApplyResponseAbilityTo(GameObject targetCard)
    {
        cardToApplyResponseAbilityTo = targetCard;
    }
    public void SetCardToApplyMainAbilityTo(GameObject targetCard)
    {
        cardToApplyMainAbilityTo = targetCard;
    }
    public void SetCardToApplyOncePerTurnAbilityTo(GameObject targetCard)
    {
        cardToApplyOncePerTurnAbilityTo = targetCard;
    }

    public void SetCardToApplyAfterAttackingAbilityTo(GameObject targetCard)
    {
        cardToApplyAfterAttackingAbilityTo = targetCard;
        Debug.Log("card to apply after attacking ability to name is" + cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabCardName());
    }

    public void SetIsActivatingAbilityOption1Value(bool newBool)
    {
        isActivatingAbilityOption1 = newBool;
        isCheckingForAbilityActivation = false;
    }
    public void SetIsActivatingAbilityOption2Value(bool newBool)
    {
        isActivatingAbilityOption2 = newBool;
        isCheckingForAbilityActivation = false;
    }
    [ServerRpc(RequireOwnership = false)]
    public void RequestSetCardCoversActiveStatusServerRpc(bool isHandCoverPlayer1Active, bool isLeaderGateCoverPlayer1Active, bool isFieldCoverPlayer1Active, bool isHandCoverPlayer2Active, bool isLeaderGateCoverPlayer2Active, bool isFieldCoverPlayer2Active)
    {
        SetFieldCoversActiveStatusClientRpc(isFieldCoverPlayer1Active, isFieldCoverPlayer2Active);
        SetHandCoversActiveStatusClientRpc(isHandCoverPlayer1Active, isHandCoverPlayer2Active);
        SetLeaderGateCoversActiveStatusClientRpc(isLeaderGateCoverPlayer1Active, isLeaderGateCoverPlayer2Active);
    }
    [ServerRpc(RequireOwnership = false)]
    public void RequestOverrideAndClearFieldCardCoversActiveStatusServerRpc()
    {
        SetFieldCoversActiveStatusClientRpc(false, false);
    }
    [ServerRpc(RequireOwnership = false)]
    public void RequestOverrideAndClearHandCardCoversActiveStatusServerRpc()
    {
        SetHandCoversActiveStatusClientRpc(false, false);
    }
    [ServerRpc(RequireOwnership = false)]
    public void RequestOverrideAndClearLeaderGateCardCoversActiveStatusServerRpc()
    {
        SetLeaderGateCoversActiveStatusClientRpc(false, false);
    }
    [ServerRpc(RequireOwnership = false)]
    public void RequestSetActivationZoneCoverActiveStatusServerRpc(bool showCover)
    {

        SetActivationZoneCoverActiveStatusClientRpc(showCover);
    }

    [ClientRpc]
    private void SetActivationZoneCoverActiveStatusClientRpc(bool showCover)
    {
        if (showCover) { ActivationZoneCover.SetActive(true); } else { ActivationZoneCover.SetActive(false); }
    }


    [ClientRpc]
    private void SetHandCoversActiveStatusClientRpc(bool isHandCoverPlayer1Active, bool isHandCoverPlayer2Active)
    {
        Player1HandCover.SetActive(isHandCoverPlayer1Active);
        Player2HandCover.SetActive(isHandCoverPlayer2Active);
    }

    [ClientRpc]
    private void SetLeaderGateCoversActiveStatusClientRpc(bool isLeaderGateCoverPlayer1Active, bool isLeaderGateCoverPlayer2Active)
    {
        Player1LeaderGateCover.SetActive(isLeaderGateCoverPlayer1Active);
        Player2LeaderGateCover.SetActive(isLeaderGateCoverPlayer2Active);
    }

    [ClientRpc]
    private void SetFieldCoversActiveStatusClientRpc(bool isFieldCoverPlayer1Active, bool isFieldCoverPlayer2Active)
    {
        Player1FieldCover.SetActive(isFieldCoverPlayer1Active);
        Player2FieldCover.SetActive(isFieldCoverPlayer2Active);
    }

    public bool GrabIsDecidingAbilityOptionToUse()
    {
        return isDecidingAbilityOptionToUse;
    }

    //enumerators for waiting while we do various actions for abilities and such

    private IEnumerator WaitWhileDecidingToActivateAbility(bool isAllowingCardInteractions)
    {
        isCheckingForAbilityActivation = true;
        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        if (!isAllowingCardInteractions)
        {
            isDecidingAbilityOptionToUse = true;
        }
        while (isCheckingForAbilityActivation)
        {
            //Debug.Log("We are still checking for ability activation");
            yield return new WaitForSeconds(.1f);
        }
        isDecidingAbilityOptionToUse = false;
        yield return new WaitForSeconds(.4f);

    }

    private IEnumerator WaitWhileFieldLocationIsUnavailable(bool isPlayer1Activating, bool checkingAlley, bool checkingGarden)
    {
        // int loopCounts = 0;
        while (gameManager.GetEmptyFieldLocation(isPlayer1Activating, checkingAlley, checkingGarden) == new Vector3(0, 0, 0))//the value returned when it doesn't find an open field position
        {
            // loopCounts += 1;
            // if (loopCounts > 400)
            // {
            //     // Debug.LogError("We got stuck waiting for field location to open up, something is very wrong, it's been 20 seconds");
            //     yield break;
            // }
            yield return new WaitForSeconds(.05f);
        }
    }

    private IEnumerator WaitWhileDiscardingCardsForAbility(int cardsToDiscard, bool isPlayer1Hand)
    {
        cardsDiscardedForAbilitySoFar = 0;//start at zero
        while (cardsDiscardedForAbilitySoFar < cardsToDiscard)
        {
            //Debug.Log("We are still discarding cards to meet the discard requirement " + cardsDiscardedForAbilitySoFar + " / " + cardsToDiscard);
            yield return new WaitForSeconds(.1f);
        }
        Debug.Log("The number of cards discarded for the ability were " + cardsDiscardedForAbilitySoFar);
        cardsDiscardedForAbilitySoFar = 0;// reset for the hell of it
        isDiscardingCardsForAbility = false;// set to false because we aren't doing this anymore
        yield return new WaitForSeconds(.15f);
    }


    //wait afterAttacking functions
    private IEnumerator WaitWhileSelectingCardToApplyAfterAttackingAbilityTo(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costMinimum, int costLimit, bool canApplyToAlleyCards, bool canApplyToGardenCards)
    {
        isSelectingCardToApplyAfterAttackingAbilityTo = true;//set to true to start
        cardToApplyAfterAttackingAbilityTo = null;//set to null to start
        while (cardToApplyAfterAttackingAbilityTo == null || cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabIkzCost() < costMinimum || cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabIsLeader() == false ||
        (canApplyToSelfUnits == false && cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabIsInAlley()) ||
            (canApplyToGardenCards == false && cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabIsInGarden())
        )
        {

            if (cardToApplyAfterAttackingAbilityTo && cardToApplyAfterAttackingAbilityTo.GetComponent<Card>())
            {
                // Debug.Log("The card selected to apply the after attacking ability to was invalid or null, please try selecting another one based on the abilities description. the card was " + cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabCardName());
            }
            cardToApplyAfterAttackingAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with after attacking ability which is " + cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyAfterAttackingAbilityTo = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }
    //wait onPlay functions
    private IEnumerator WaitWhileSelectingCardToApplyOnPlayAbilityTo(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costMinimum, int costLimit, bool canApplyToAlleyCards, bool canApplyToGardenCards)
    {
        isSelectingCardToApplyOnPlayAbilityTo = true;//set to true to start
        cardToApplyOnPlayAbilityTo = null;//set to null to start
        while (cardToApplyOnPlayAbilityTo == null || cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIkzCost() < costMinimum || cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsLeader() == false ||
        (canApplyToSelfUnits == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsInAlley()) ||
            (canApplyToGardenCards == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsInGarden())
        )
        {


            // Debug.Log("The card selected to apply the response ability to was invalid or null, please try selecting another one based on the abilities description");
            cardToApplyOnPlayAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with main ability which is " + cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyOnPlayAbilityTo = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }
    private IEnumerator WaitWhileSelectingCardToRunOrApplyToEndTurnAbilityOf(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costMinimum, int costLimit, bool canApplyToAlleyCards, bool canApplyToGardenCards)
    {
        isSelectingEndOfTurnCardToActivate = true;//set to true to start
        cardToRunEndTurnAbilityOf = null;//set to null to start
        while (cardToRunEndTurnAbilityOf == null || cardToRunEndTurnAbilityOf.GetComponent<Card>().GrabIkzCost() > costLimit || cardToRunEndTurnAbilityOf.GetComponent<Card>().GrabIkzCost() < costMinimum || cardToRunEndTurnAbilityOf.GetComponent<Card>().GrabIsEntity() == false && cardToRunEndTurnAbilityOf.GetComponent<Card>().GrabIsLeader() == false ||
        (canApplyToSelfUnits == false && cardToRunEndTurnAbilityOf.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToRunEndTurnAbilityOf.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToRunEndTurnAbilityOf.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToRunEndTurnAbilityOf.GetComponent<Card>().GrabIsInAlley()) ||
            (canApplyToGardenCards == false && cardToRunEndTurnAbilityOf.GetComponent<Card>().GrabIsInGarden())
        )
        {


            // Debug.Log("The card selected to apply the response ability to was invalid or null, please try selecting another one based on the abilities description");
            cardToRunEndTurnAbilityOf = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with main ability which is " + cardToRunEndTurnAbilityOf.GetComponent<Card>().GrabCardName());
        isSelectingEndOfTurnCardToActivate = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }
    private IEnumerator WaitWhileSelectingCardToApplyOnPlayAbilityToInHand(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costMinimum, int costLimit)
    {
        isSelectingCardToApplyOnPlayAbilityToInHand = true;//set to true to start
        cardToApplyOnPlayAbilityTo = null;//set to null to start
        while (cardToApplyOnPlayAbilityTo == null || cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIkzCost() < costMinimum || cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsLeader() == false ||
        (canApplyToSelfUnits == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsLeader()) || cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsInHand() == false)

        {
            // Debug.Log("The card selected to apply the response ability to was invalid or null, please try selecting another one based on the abilities description");
            cardToApplyOnPlayAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with main ability which is " + cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyOnPlayAbilityToInHand = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }

    private IEnumerator WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costLimit, bool canApplyToAlleyCards, bool canApplyToGardenCards, bool canApplyToEntityCards, bool canApplyToSpellCards, bool canApplyToWeaponCards, string specialCaseElement, string specialCaseType, string invalidCardName)
    {
        isSelectingCardToApplyOnPlayAbilityTo = true;//set to true to start
        cardToApplyOnPlayAbilityTo = null;//set to null to start
        while (cardToApplyOnPlayAbilityTo == null || cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsLeader() == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsBeingChecked() == false ||
        (canApplyToSelfUnits == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsInAlley()) || (canApplyToSpellCards == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsSpell()) ||
             (canApplyToEntityCards == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsEntity()) || (canApplyToWeaponCards == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsWeapon()) ||
            (canApplyToGardenCards == false && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsInGarden()) ||
            (specialCaseElement != "" && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabElement() != specialCaseElement) || (invalidCardName != "" && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabCardName() == invalidCardName) ||
            specialCaseType != "" && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabSubType1() != specialCaseType && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabSubType2() != specialCaseType && cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabSubType3() != specialCaseType
        )
        {


            // Debug.Log("The card selected to apply the on play ability to was invalid or null, please try selecting another one based on the abilities description");
            cardToApplyOnPlayAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with on play ability which is " + cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyOnPlayAbilityTo = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }





    //waitresponse functions

    private IEnumerator WaitWhileSelectingCardToApplyResponseAbilityTo(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costLimit, bool canApplyToAlleyCards, bool canApplyToGardenCards)
    {
        isSelectingCardToApplyResponseAbilityTo = true;//set to true to start
        cardToApplyResponseAbilityTo = null;//set to null to start
        while (cardToApplyResponseAbilityTo == null || cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsLeader() == false ||
        (canApplyToSelfUnits == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsInAlley()) ||
            (canApplyToGardenCards == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsInGarden())
        )
        {


            // Debug.Log("The card selected to apply the response ability to was invalid or null, please try selecting another one based on the abilities description");
            cardToApplyResponseAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with main ability which is " + cardToApplyResponseAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyResponseAbilityTo = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }

    private IEnumerator WaitWhileSelectingCardToApplyResponseAbilityToSpecialCase(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costLimit, bool canApplyToAlleyCards, bool canApplyToGardenCards, bool canApplyToSpellCards, string specialCaseElement, string specialCaseType)
    {
        isSelectingCardToApplyResponseAbilityTo = true;//set to true to start
        cardToApplyResponseAbilityTo = null;//set to null to start
        while (cardToApplyResponseAbilityTo == null || cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsLeader() == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsBeingChecked() == false ||
        (canApplyToSelfUnits == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsInAlley()) || (canApplyToSpellCards == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsSpell()) ||
            (canApplyToGardenCards == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsInGarden()) || specialCaseElement != "" && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabElement() != specialCaseElement ||
            specialCaseType != "" && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabSubType1() != specialCaseElement && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabSubType2() != specialCaseElement && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabSubType3() != specialCaseElement
        )
        {


            // Debug.Log("The card selected to apply the response ability to was invalid or null, please try selecting another one based on the abilities description");
            cardToApplyResponseAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with main ability which is " + cardToApplyResponseAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyResponseAbilityTo = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }


    private IEnumerator WaitWhileSelectingSecondCardToApplyResponseAbilityTo(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costLimit, bool canApplyToAlleyCards, bool canApplyToGardenCards, GameObject firstCardSelected)
    {
        isSelectingCardToApplyResponseAbilityTo = true;//set to true to start
        cardToApplyResponseAbilityTo = null;//set to null to start
        while (cardToApplyResponseAbilityTo == null || cardToApplyResponseAbilityTo == firstCardSelected || cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsLeader() == false ||
        (canApplyToSelfUnits == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsInAlley()) ||
            (canApplyToGardenCards == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsInGarden())
        )
        {


            // Debug.Log("The card selected to apply the response ability to was invalid or null, please try selecting another one based on the abilities description");
            cardToApplyResponseAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with main ability which is " + cardToApplyResponseAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyResponseAbilityTo = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }

    private IEnumerator WaitWhileSelectingThirdCardToApplyResponseAbilityTo(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costLimit, bool canApplyToAlleyCards, bool canApplyToGardenCards, GameObject firstCardSelected, GameObject secondCardSelected)
    {
        isSelectingCardToApplyResponseAbilityTo = true;//set to true to start
        cardToApplyResponseAbilityTo = null;//set to null to start
        while (cardToApplyResponseAbilityTo == null || cardToApplyResponseAbilityTo == firstCardSelected || cardToApplyResponseAbilityTo == secondCardSelected ||
        cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsLeader() == false ||
        (canApplyToSelfUnits == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsInAlley()) ||
            (canApplyToGardenCards == false && cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsInGarden())
        )
        {


            // Debug.Log("The card selected to apply the response ability to was invalid or null, please try selecting another one based on the abilities description");
            cardToApplyResponseAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with main ability which is " + cardToApplyResponseAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyResponseAbilityTo = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }




    //waitMain enumerator functions   //note that these act the same for on play abilties and will be used thusly to simplify things

    private IEnumerator WaitWhileSelectingCardToApplyMainAbilityTo(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costLimit, bool canApplyToAlleyCards, bool canApplyToGardenCards)//basically the same if not the same as responseability but we'll do this for whatevs
    {
        isSelectingCardToApplyMainAbilityTo = true;//set to true to start
        cardToApplyMainAbilityTo = null;//set to null to start
        while (cardToApplyMainAbilityTo == null || cardToApplyMainAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsLeader() == false ||
        (canApplyToSelfUnits == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsInAlley()) ||
            (canApplyToGardenCards == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsInGarden())
        )

        {


            //Debug.Log("The card selected to apply the response ability to was invalid or null, please try selecting another one based on the abilities description");
            cardToApplyMainAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with main ability which is " + cardToApplyMainAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyMainAbilityTo = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }

    private IEnumerator WaitWhileSelectingCardToApplyMainAbilityToSpecialCase(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costLimit, bool canApplyToAlleyCards, bool canApplyToGardenCards, bool canApplyToSpellCards, string specialCaseElement, string specialCaseType)//basically the same if not the same as responseability but we'll do this for whatevs
    {
        isSelectingCardToApplyMainAbilityTo = true;//set to true to start
        cardToApplyMainAbilityTo = null;//set to null to start
        while (cardToApplyMainAbilityTo == null || cardToApplyMainAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsLeader() == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsBeingChecked() == false ||
        (canApplyToSelfUnits == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsInAlley()) || (canApplyToSpellCards == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsSpell()) ||
            (canApplyToGardenCards == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsInGarden()) || specialCaseElement != "" && cardToApplyMainAbilityTo.GetComponent<Card>().GrabElement() != specialCaseElement ||
            specialCaseType != "" && cardToApplyMainAbilityTo.GetComponent<Card>().GrabSubType1() != specialCaseElement && cardToApplyMainAbilityTo.GetComponent<Card>().GrabSubType2() != specialCaseElement && cardToApplyMainAbilityTo.GetComponent<Card>().GrabSubType3() != specialCaseElement
        )

        {


            if (cardToApplyMainAbilityTo != null)
            {
                // Debug.Log("The card selected to apply the response ability to was invalid or null, please try selecting another one based on the abilities description");
            }
            cardToApplyMainAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1);//we don't want to accidentally be doing anything with the selected card
        Debug.Log("we got out of the loop and have our card to target with main ability which is " + cardToApplyMainAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyMainAbilityTo = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }

    private IEnumerator WaitWhileSelectingSecondCardToApplyMainAbilityTo(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costLimit, bool canApplyToAlleyCards, bool canApplyToGardenCards, GameObject firstCardSelected)//basically the same if not the same as responseability but we'll do this for whatevs
    {
        isSelectingCardToApplyMainAbilityTo = true;//set to true to start
        cardToApplyMainAbilityTo = null;//set to null to start
        while (cardToApplyMainAbilityTo == null || cardToApplyMainAbilityTo == firstCardSelected || cardToApplyMainAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsLeader() == false ||
        (canApplyToSelfUnits == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsInAlley()) ||
            (canApplyToGardenCards == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsInGarden())
        )

        {


            //Debug.Log("The card selected to apply the response ability to was invalid or null, please try selecting another one based on the abilities description");
            cardToApplyMainAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with main ability which is " + cardToApplyMainAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyMainAbilityTo = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }

    private IEnumerator WaitWhileSelectingThirdCardToApplyMainAbilityTo(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costLimit, bool canApplyToAlleyCards, bool canApplyToGardenCards, GameObject firstCardSelected, GameObject secondCardSelected)//basically the same if not the same as responseability but we'll do this for whatevs
    {
        isSelectingCardToApplyMainAbilityTo = true;//set to true to start
        cardToApplyMainAbilityTo = null;//set to null to start
        while (cardToApplyMainAbilityTo == null || cardToApplyMainAbilityTo == firstCardSelected || cardToApplyMainAbilityTo == secondCardSelected ||
            cardToApplyMainAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsLeader() == false ||
        (canApplyToSelfUnits == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsInAlley()) ||
            (canApplyToGardenCards == false && cardToApplyMainAbilityTo.GetComponent<Card>().GrabIsInGarden())
        )

        {


            //Debug.Log("The card selected to apply the response ability to was invalid or null, please try selecting another one based on the abilities description");
            cardToApplyMainAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with main ability which is " + cardToApplyMainAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyMainAbilityTo = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }
    private IEnumerator WaitWhileSelectingCardToApplyOncePerTurnAbilityTo(bool isPlayer1, bool canApplyToSelfUnits, bool canApplyToOpponentUnits, bool canApplyToLeaders, int costLimit, bool canApplyToAlleyCards,
        bool canApplyToGardenCards, GameObject firstCardSelected, GameObject secondCardSelected, bool isCheckingForEntityWithWeaponsEquipped, bool targetCardMustBeUntapped)//basically the same if not the same as responseability but we'll do this for whatevs
    {
        isSelectingCardToApplyOncePerTurnAbilityTo = true;//set to true to start
        cardToApplyOncePerTurnAbilityTo = null;//set to null to start
        while (cardToApplyOncePerTurnAbilityTo == null || cardToApplyOncePerTurnAbilityTo == firstCardSelected || cardToApplyOncePerTurnAbilityTo == secondCardSelected ||
            cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabIkzCost() > costLimit || cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabIsEntity() == false && cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabIsLeader() == false ||
        (canApplyToSelfUnits == false && cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1) || (canApplyToOpponentUnits == false && cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1) ||
        (canApplyToLeaders == false && cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabIsLeader()) || (canApplyToAlleyCards == false && cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabIsInAlley()) ||
            (canApplyToGardenCards == false && cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabIsInGarden()) ||
                (isCheckingForEntityWithWeaponsEquipped && gameManager.VerifyWeaponIsEquippedToThisEntityOrLeader(cardToApplyOncePerTurnAbilityTo) == false) || (targetCardMustBeUntapped && cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabIsUntapped() == false)
        )

        {


            //Debug.Log("The card selected to apply the once per turn ability to was invalid or null, please try selecting another one based on the abilities description");
            cardToApplyOncePerTurnAbilityTo = null;
            yield return new WaitForSeconds(.1f);

        }
        Debug.Log("we got out of the loop and have our card to target with once per turn ability which is " + cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabCardName());
        isSelectingCardToApplyOncePerTurnAbilityTo = false;//cleanup because we are no longer selecting card
        yield return new WaitForSeconds(.15f);
    }

    private IEnumerator WaitWhileSelectingWeaponToPlay(List<GameObject> weapons)
    {
        GameObject weaponToIgnore = null;
        while (isCheckingForWeaponNowEquipped == true)
        {
            foreach (GameObject weapon in weapons)
            {
                if (weapon.GetComponent<Card>().GrabWeaponIsEquipped())
                {
                    isCheckingForWeaponNowEquipped = false;
                    weaponToIgnore = weapon;
                    break;//we found the weapon that we equipped so we are good to go
                }
            }
            yield return new WaitForSeconds(.1f);
        }
        //set up location to move back to
        Vector3 discardPile = weaponToIgnore.GetComponent<Card>().GrabIsPlayer1Card() ? GameObject.Find("Player1DiscardArea").transform.position : GameObject.Find("Player2DiscardArea").transform.position;
        discardPile.y += .1f;
        foreach (GameObject weapon in weapons)
        {
            if (weapon != weaponToIgnore)
            {
                weapon.GetComponent<Card>().SetIsInDiscardServerRpc(true);
                weapon.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);
                weapon.GetComponent<Card>().RequestStartMovingServerRpc(discardPile, .5f);
            }
        }
        //handle ui
        if (weaponToIgnore.GetComponent<Card>().GrabHasWhenEquippingAbility())
        {
            yield return new WaitForSeconds(1f);//give the game time for the ability to pop up
            while (cbh.AbilityCheckBackgroundObj.activeInHierarchy)
            {
                yield return new WaitForSeconds(.3f);
            }
        }
        else
        {
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
        }
        yield return new WaitForSeconds(.15f);
        yield break;
    }







    //Handle Leader Abilities
    public IEnumerator WhenActivatableAbilityUsedChecks(GameObject cardActivatingAbility)
    {
        // isCheckingForLeaderAbilityActivation = true;
        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        isCheckingForAbilityActivation = false;
        if (cardActivatingAbility.GetComponent<Card>().GrabIsFrozen()) { yield break; }//no popint in continuing if this situation ever happens
        cbh.endTurnButtonObj.SetActive(false);
        Card cardScript = cardActivatingAbility.GetComponent<Card>();
        bool isPlayer1Activating = cardScript.GrabIsPlayer1Card();
        uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);//we need to do this so the function doesn't get ran again for no reason
        while(uiManager.GrabLastSelectedCard() != null){ yield return new WaitForSeconds(.05f); }
        string cardActivatingAbilityName = cardScript.GrabCardName();
        // Debug.Log("we are starting the leader ability used checks and the gameobject is" + cardActivatingAbility.GetComponent<Card>().GrabCardName() + "our ikz remaining is " + uiManager.GrabPlayerIKZUsable(isPlayer1Activating)
        //  + "the card is a leader = " + cardScript.GrabIsLeader());


        //Leaders and Gates in here
        if (cardActivatingAbilityName == "Raizan" && cardScript.GrabIsLeader() && uiManager.GrabPlayerIKZUsable(isPlayer1Activating) >= 1 && gameManager.VerifyThereIsAWeaponEquippedOnFieldToNotALeader() && cardScript.GrabUsedOncePerTurnAbility() == false &&
              uiManager.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "Play Card")//just to make sure
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            // cbh.endTurnButtonObj.SetActive(false);
            cbh.ShowAbilityDecisionUI(true, "Would you like to use Raizan's ability? It requires 1 IKZ to perform", "Yes", "No", "");
            yield return WaitWhileDecidingToActivateAbility(false);
            yield return new WaitForSeconds(.1f);
            isCheckingForAbilityActivation = false;
            if (isActivatingAbilityOption1)
            {
                RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);//uncover field area
                yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                cardScript.SetUsedOncePerTurnAbilityServerRpc(true);
                uiManager.SetPlayerIKZUsableServerRpc(isPlayer1Activating, -1);
                cbh.ShowAbilityDecisionUI(true, "Select unit equipped with weapon to give charge to", "", "", "");
                SetIsActivatingAbilityOption1Value(false);
                //handle running raizans ability
                yield return StartCoroutine(WaitWhileSelectingCardToApplyOncePerTurnAbilityTo(isPlayer1Activating, true, true, false, 20, true, true, null, null, true, false));
                Debug.Log("we got past this point in ability activation for raizan so the show ability is about to disappear");
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().SetHasChargeAbilityServerRpc(true);
                cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().SetHasSummoningSicknessServerRpc(false);//this is as good as giving it charge
            }
            StartCoroutine(gameManager.HandleHighlightingCardsInHandAndField(.5f));
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);//uncover everything
            StartCoroutine(WaitToReEnableEndTurnButton(isPlayer1Activating));
        }
        if (cardActivatingAbilityName == "Raimaru the Stolen" && uiManager.GrabPlayerIKZUsable(isPlayer1Activating) - 2 >= 0 && uiManager.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "End Response Phase")
        {
            Debug.Log("we started the process of activating Raimarus ability");
            uiManager.SetPlayerIKZUsableServerRpc(isPlayer1Activating, -2);
            yield return StartCoroutine(CheckFieldAreaForMaxFieldSizeAndPlayEntityOrReplaceCurrentEntityInAreaThenPlayEntity(isPlayer1Activating, false, true, true, true, cardActivatingAbility));
            cardToApplyOnPlayAbilityTo = null; //either get the right object or null as it should or shouldn't be
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            StartCoroutine(gameManager.HandleHighlightingCardsInHandAndField(.5f));
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingAbilityName == "Moonlit Crane" && cardScript.GrabUsedOncePerTurnAbility() == false && (cardScript.GrabIsInAlley() || cardScript.GrabIsInGarden()) && uiManager.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "End Response Phase"
             && gameManager.ReturnCardsCountInSpecifiedPlayersHand(isPlayer1Activating) != 0)
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);//we need to do this so the function doesn't get ran again for no reason
            cardsDiscardedForAbilitySoFar = 100;
            isDiscardingCardsForAbility = false;
            isCheckingForAbilityActivation = false;
            yield return new WaitForSeconds(.15f);
            cbh.ShowAbilityDecisionUI(true, "You May Discard 1 card: Select a entity or leader to reduce their attack by 1 until end of turn", "Discard", "", "Skip Activation");
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            if (isActivatingAbilityOption1)
            {
                cbh.ShowAbilityDecisionUI(true, "Discard 1 card", "", "", "");
                cardScript.SetUsedOncePerTurnAbilityServerRpc(true);
                isDiscardingCardsForAbility = true;
                Debug.Log(isPlayer1Activating + "is the value of whether this was player1 or not");
                RequestSetCardCoversActiveStatusServerRpc(false, isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating);
                yield return StartCoroutine(WaitWhileDiscardingCardsForAbility(1, cardScript.GrabIsPlayer1Card()));
                RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, false, false, !isPlayer1Activating, false, false);
                cbh.ShowAbilityDecisionUI(true, "Select a entity or leader to reduce their attack by 1 until end of turn", "", "", "");
                gameManager.AdjustCardsInHandsLocations(isPlayer1Activating);//make sure to update our hand card locations
                Debug.Log("We have discarded enough cards to move to selecting a card to apply the effect to");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyResponseAbilityTo(isPlayer1Activating, true, true, true, 20, true, true));
                int newAttackModifier = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabAttackModifier() - 1;
                int newTotalAttack = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabBaseAttack() + cardToApplyResponseAbilityTo.GetComponent<Card>().GrabConstantAttackModifier() + newAttackModifier;
                if (newTotalAttack < 0) { newTotalAttack = 0; }
                cardToApplyResponseAbilityTo.GetComponent<Card>().SetAttackModifierServerRpc(newAttackModifier);
                cardToApplyResponseAbilityTo.GetComponent<Card>().SetTotalAttackServerRpc(newTotalAttack);
            }
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingAbilityName == "Kira" && cardScript.GrabIsInAlley() && cardScript.GrabUsedOncePerTurnAbility() == false && uiManager.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "End Response Phase")
        {
            GameObject currentDefender = NetworkManager.Singleton.SpawnManager.SpawnedObjects[gameManager.GrabDefenderID()].gameObject;
            if (currentDefender.GetComponent<Card>().GrabIsLeader()) { yield break; }//we can't switch with leaders being attacked
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            cbh.ShowAbilityDecisionUI(true, "Would you like to have Kira swap with the entity being attacked?(She will take their place and become the new attack target and they will move to her spot in the alley)", "Swap", "", "Don't swap");
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            if (isActivatingAbilityOption1)
            {
                //set her as defender instead of whoever is being attacked and switch the two entities positions on the field
                Vector3 gardenPosition = currentDefender.transform.position;
                Vector3 alleyPosition = cardActivatingAbility.transform.position;
                gameManager.SwapDefenderServerRpc(cardActivatingAbility.GetComponent<NetworkObject>().NetworkObjectId);
                cardScript.SetIsInGardenServerRpc(true);
                currentDefender.GetComponent<Card>().SetIsInAlleyServerRpc(true);
                // cardScript.SetHasSummoningSicknessServerRpc(true);
                cardScript.GetComponent<Card>().HighLightCardWhenIsAttackTargetServerRpc(true);
                currentDefender.GetComponent<Card>().SetHasSummoningSicknessServerRpc(true);
                currentDefender.GetComponent<Card>().HighLightCardWhenIsAttackTargetServerRpc(false);
                cardScript.RequestStartMovingServerRpc(gardenPosition, .3f);
                currentDefender.GetComponent<Card>().RequestStartMovingServerRpc(alleyPosition, .3f);
            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);

        }
        if (cardActivatingAbilityName == "Shao" && cardScript.GrabIsLeader() && uiManager.GrabPlayerIKZUsable(isPlayer1Activating) >= 1 && cardScript.GrabUsedOncePerTurnAbility() == false && uiManager.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "End Response Phase")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            // cbh.endTurnButtonObj.SetActive(false);
            yield return new WaitForSeconds(.1f);
            cbh.ShowAbilityDecisionUI(true, "Would you like to use Shao's ability? It requires 1 IKZ to perform", "Yes", "No", "");
            yield return WaitWhileDecidingToActivateAbility(false);
            yield return new WaitForSeconds(.1f);
            isCheckingForAbilityActivation = false;
            if (isActivatingAbilityOption1)
            {
                yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                cardScript.SetUsedOncePerTurnAbilityServerRpc(true);
                int currentIKZ = uiManager.GrabPlayerIKZUsable(isPlayer1Activating);
                uiManager.SetPlayerIKZUsableServerRpc(isPlayer1Activating, -1);
                while(uiManager.GrabPlayerIKZUsable(isPlayer1Activating) != currentIKZ -1){ yield return new WaitForSeconds(.1f); }
                cbh.ShowAbilityDecisionUI(true, "Select entity or leader to reduce attack by 1 until end of turn", "", "", "");
                SetIsActivatingAbilityOption1Value(false);
                RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, false, false, !isPlayer1Activating, false, false);
                //handle running raizans ability
                yield return StartCoroutine(WaitWhileSelectingCardToApplyOncePerTurnAbilityTo(isPlayer1Activating, true, true, true, 20, true, true, null, null, false, false));
                Debug.Log("we got past this point in ability activation for Shao so the show ability is about to disappear");
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                int newAttackModifier = cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabAttackModifier() - 1;
                int newTotalAttack = cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabBaseAttack() + cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabConstantAttackModifier() + newAttackModifier;
                if (newTotalAttack < 0) { newTotalAttack = 0; }
                cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().SetAttackModifierServerRpc(newAttackModifier);
                cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().SetTotalAttackServerRpc(newTotalAttack);//this is as good as giving it charge
            }
            StartCoroutine(gameManager.HandleHighlightingCardsInHandAndField(.5f));
            StartCoroutine(WaitToReEnableEndTurnButton(isPlayer1Activating));
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }

        if (cardActivatingAbilityName == "Hydromancy Gate" && cardScript.GrabIsUntapped() == true && uiManager.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "Play Card" &&
                //make sure we have at least one entity in alley 
                gameManager.GetCountOfAllEntitiesInTargetArea(isPlayer1Activating, true, false, false, false, false) >= 1)
        // gameManager.GetCountOfAllEntitiesInTargetArea(isPlayer1Activating, false, true, false, false, false) <= 5 && gameManager.GetCountOfAllEntitiesInTargetArea(isPlayer1Activating, true, false, false, false, false) >= 1)
        {
            bool isUntappedTargetAvailable = false;
            foreach (GameObject entity in gameManager.FindAllEntitiesInTargetArea(isPlayer1Activating, true, false, false, false, false))
            {
                if (entity.GetComponent<Card>().GrabIsUntapped()) { isUntappedTargetAvailable = true; break; }

            }
            if (isUntappedTargetAvailable)
            {
                if (isPlayer1Activating) { RequestSetCardCoversActiveStatusServerRpc(true, true, false, false, false, false); }
                else { RequestSetCardCoversActiveStatusServerRpc(false, false, false, true, true, false); }
                // cbh.endTurnButtonObj.SetActive(false);
                cbh.ShowAbilityDecisionUI(true, "Would you like to use Hydromancy Gates ability? You must tap it and have an untapped Entity in your Alley", "Yes", "No", "");
                RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
                yield return WaitWhileDecidingToActivateAbility(false);
                yield return new WaitForSeconds(.1f);
                isCheckingForAbilityActivation = false;
                if (isActivatingAbilityOption1)
                {
                    isActivatingAbilityOption1 = false;
                    Debug.Log("We decided to use hydromancy gates ability");
                    yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                    cardScript.RequestStartRotatingServerRpc();
                    cardScript.SetIsUntappedServerRpc(false);//we have to tap to use it
                    cbh.ShowAbilityDecisionUI(true, "Select entity in alley to portal to the garden, then recover ikz equal to its gate power", "", "", "");
                    SetIsActivatingAbilityOption1Value(false);
                    RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
                    //handle running raizans ability
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyOncePerTurnAbilityTo(isPlayer1Activating, true, false, false, 20, true, false, null, null, false, true));
                    Debug.Log("we successfully selected card to apply ability to " + cardToApplyOncePerTurnAbilityTo);
                    yield return StartCoroutine(CheckFieldAreaForMaxFieldSizeAndPlayEntityOrReplaceCurrentEntityInAreaThenPlayEntity(isPlayer1Activating, false, true, false, false, cardToApplyOncePerTurnAbilityTo));
                    cardToApplyOncePerTurnAbilityTo = cardToApplyAbilityToHolder;
                    Debug.Log("we got past this point in ability activation for hydromancy gate so the show ability is about to disappear");

                    int gatePower = cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabGatePower();
                    uiManager.SetPlayerIKZUsableServerRpc(isPlayer1Activating, gatePower);
                    cbh.ShowAbilityDecisionUI(false, "", "", "", "");

                }
            }
            StartCoroutine(gameManager.HandleHighlightingCardsInHandAndField(.5f));//want to update because we might have some cards we can play now that we didn't before
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
            StartCoroutine(WaitToReEnableEndTurnButton(isPlayer1Activating));
        }
        if (cardActivatingAbilityName == "Surge Gate" && cardScript.GrabIsUntapped() == true && uiManager.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "Play Card" &&
            gameManager.GetCountOfAllEntitiesInTargetArea(isPlayer1Activating, true, false, false, false, false) >= 1)
        // gameManager.GetCountOfAllEntitiesInTargetArea(isPlayer1Activating, false, true, false, false, false) <= 4 && gameManager.GetCountOfAllEntitiesInTargetArea(isPlayer1Activating, true, false, false, false, false) >= 1)
        {
            bool isUntappedTargetAvailable = false;
            foreach (GameObject entity in gameManager.FindAllEntitiesInTargetArea(isPlayer1Activating, true, false, false, false, false))
            {
                if (entity.GetComponent<Card>().GrabIsUntapped()) { isUntappedTargetAvailable = true; break; }

            }
            if (isUntappedTargetAvailable)
            {
                if (isPlayer1Activating) { RequestSetCardCoversActiveStatusServerRpc(true, true, false, false, false, false); }
                else { RequestSetCardCoversActiveStatusServerRpc(false, false, false, true, true, false); }
                // cbh.endTurnButtonObj.SetActive(false);
                cbh.ShowAbilityDecisionUI(true, "Would you like to use Surge Gates ability? You must tap it and have an untapped Entity in your Alley", "Yes", "No", "");
                RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
                yield return WaitWhileDecidingToActivateAbility(false);
                yield return new WaitForSeconds(.1f);
                isCheckingForAbilityActivation = false;
                if (isActivatingAbilityOption1)
                {
                    yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                    cardScript.RequestStartRotatingServerRpc();
                    cardScript.SetIsUntappedServerRpc(false);//we have to tap to use it
                    cbh.ShowAbilityDecisionUI(true, "Select entity in alley to portal to the garden, then you may play a weapon card from your discard with IKZ cost less than or equal the portaled entity's gate power", "", "", "");
                    SetIsActivatingAbilityOption1Value(false);
                    RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
                    //handle running Surge Gates ability
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyOncePerTurnAbilityTo(isPlayer1Activating, true, false, false, 20, true, false, null, null, false, true));
                    yield return StartCoroutine(CheckFieldAreaForMaxFieldSizeAndPlayEntityOrReplaceCurrentEntityInAreaThenPlayEntity(isPlayer1Activating, false, true, false, false, cardToApplyOncePerTurnAbilityTo));
                    cardToApplyOncePerTurnAbilityTo = cardToApplyAbilityToHolder;
                    Debug.Log("we got past this point in ability activation for hydromancy gate so the show ability is about to disappear");

                    int gatePower = cardToApplyOncePerTurnAbilityTo.GetComponent<Card>().GrabGatePower();
                    GameObject[] discardCards = gameManager.FindAllWeaponsInDiscard(isPlayer1Activating);
                    bool shouldProceedToCheckingWeaponsToPlay = false;
                    //Handle checking and selecting weapon in discard pile to play
                    foreach (GameObject card in discardCards)
                    {
                        if (card.GetComponent<Card>().GrabIkzCost() <= gatePower)
                        {
                            shouldProceedToCheckingWeaponsToPlay = true;
                        }
                    }
                    if (shouldProceedToCheckingWeaponsToPlay)
                    {
                        isCheckingForWeaponNowEquipped = true;
                        List<GameObject> QualifiedWeapons = new List<GameObject>();
                        foreach (GameObject card in gameManager.FindAllWeaponsInDiscard(isPlayer1Activating))
                        {
                            if (card.GetComponent<Card>().GrabIkzCost() <= gatePower)
                            {
                                QualifiedWeapons.Add(card);
                            }
                        }

                        yield return new WaitForSeconds(.1f);
                        gameManager.RequestCheckWeaponsInDiscardCardsServerRpc(isPlayer1Activating, gatePower);

                        int currentIKZUsable = uiManager.GrabPlayerIKZUsable(isPlayer1Activating);//we will reset to this after the weapon is played
                        uiManager.SetPlayerIKZUsableToMaxServerRpc(isPlayer1Activating);//set to max so we can for sure use any weapon discarded thats below the gate power of the card being moved from the alley
                        yield return new WaitForSeconds(.1f);
                        cbh.ShowAbilityDecisionUI(true, "Select weapon to play and then card to equip to", "", "", "");
                        RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, false, false, !isPlayer1Activating, false, false);
                        yield return StartCoroutine(WaitWhileSelectingWeaponToPlay(QualifiedWeapons));
                        uiManager.SetPlayerIKZToValueServerRpc(isPlayer1Activating, currentIKZUsable);


                        isCheckingForWeaponNowEquipped = false;

                    }
                    else
                    {
                        isCheckingForWeaponNowEquipped = false;
                        StartCoroutine(gameManager.HandleHighlightingCardsInHandAndField(.5f));
                        cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                    }
                }
            }
            StartCoroutine(WaitToReEnableEndTurnButton(isPlayer1Activating));
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        //End Leaders and Gates//////////////////////////////////////////////////////////////






        //alley abilities start here ///////////////////////////////////////
        if (cardActivatingAbilityName == "Alpine Prowler" && cardScript.GrabIsInAlley() && uiManager.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "Play Card")
        {
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);//we need to do this so the function doesn't get ran again for no reason
                                                                                        // if (IsHost && isPlayer1Activating || !IsHost && !isPlayer1Activating)
                                                                                        // {
            Debug.Log("This got ran by the host or client and hopefully only the one. ishost = " + IsHost);
            int cardsInHand = gameManager.ReturnCardsCountInSpecifiedPlayersHand(isPlayer1Activating);
            cbh.ShowAbilityDecisionUI(true, "Do you want to activate Alpine Prowlers Ability? He will be sacrificed and then you will draw 3 and discard 2", "Activate", "", "Don't activate");
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            yield return new WaitForSeconds(.1f);//just a little delay before we draw
            if (isActivatingAbilityOption1)
            {
                yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                gameManager.DealEffectDamage(cardActivatingAbility, 9999, false, true);
                yield return new WaitForSeconds(.1f);//just a little delay before we draw
                if (gameManager.ReturnCardsCountInSpecifiedPlayersHand(isPlayer1Activating) == cardsInHand)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        cardsInHand += 1;

                        gameManager.RequestDrawCardsServerRpc(1, isPlayer1Activating ? true : false, isPlayer1Activating ? false : true, false);

                        yield return new WaitForSeconds(.2f);
                    }

                }
                yield return new WaitForSeconds(.1f);//just a little delay before we draw
                Debug.Log("Player 1 activated alpine prowlers draw 3");

                yield return new WaitForSeconds(.1f);//short delay
                cbh.ShowAbilityDecisionUI(true, "Discard 2 cards", "", "", "");
                isDiscardingCardsForAbility = true;
                RequestSetCardCoversActiveStatusServerRpc(false, isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating);
                yield return StartCoroutine(WaitWhileDiscardingCardsForAbility(2, cardScript.GrabIsPlayer1Card()));//gotta discard 2
                isDiscardingCardsForAbility = false;
                yield return new WaitForSeconds(.2f);
                gameManager.AdjustCardsInHandsLocations(isPlayer1Activating);

            }
            // }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);//we need to do this so the function doesn't get ran again for no reason
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");

        }
        //alley abilities end here /////////////////////////////////////////






        //Garden abilities start here ///////////////////////////////////////
        if (cardActivatingAbilityName == "Wu Cha" && cardScript.GrabIsInGarden() && uiManager.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "Play Card" && uiManager.GrabPlayerIKZUsable(isPlayer1Activating) >= 1)
        {
            int cardsInDiscardToStart = gameManager.FindAllCardsInPlayersDiscardCount(isPlayer1Activating);
            cbh.ShowAbilityDecisionUI(true, "Pay 1 IKZ: Select up to 2 weapons in discard with cost 2 or less to Equip to Wu Cha", "Start Equipping", "", "Don't Activate");
            yield return WaitWhileDecidingToActivateAbility(false);
            yield return new WaitForSeconds(.1f);
            isCheckingForAbilityActivation = false;
            if (isActivatingAbilityOption1)
            {
                isEquippingOnlyToSpecialCard = true;
                specialCardToEquipToId = cardActivatingAbility.GetComponent<NetworkObject>().NetworkObjectId;//
                yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                // cardScript.SetUsedOncePerTurnAbilityServerRpc(true);
                uiManager.SetPlayerIKZUsableServerRpc(isPlayer1Activating, -1);
                StartCoroutine(gameManager.HandleHighlightingCardsInHandAndField(.5f));
                bool willEquipWeapon = true;
                cbh.ShowAbilityDecisionUI(true, "Select Weapon to Equip", "", "", "");
                for (int i = 0; i < 2; i++)
                {

                    Debug.Log("the value of i in wu chas ability for loop is " + i);
                    if (i == 1)
                    {
                        cbh.ShowAbilityDecisionUI(true, "Do you want to equip a second weapon or end ability", "Continue equipping", "", "End ability");
                        yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
                        if (!isActivatingAbilityOption1) { willEquipWeapon = false; }
                        while (gameManager.FindAllCardsInPlayersDiscardCount(isPlayer1Activating) != cardsInDiscardToStart - 1)
                        {
                            yield return new WaitForSeconds(.1f);
                            Debug.Log("We are still waiting for all the cards to be returned to discard and updated");

                        }
                        // cbh.ShowAbilityDecisionUI(true, "Select Weapon to Equip", "", "", "");

                    }
                    if (willEquipWeapon == false) { break; }//break the for loop
                    GameObject[] discardCards = gameManager.FindAllWeaponsInDiscard(isPlayer1Activating);
                    bool shouldProceedToCheckingWeaponsToPlay = false;
                    //Handle checking and selecting weapon in discard pile to play
                    foreach (GameObject card in discardCards)
                    {
                        if (card && card.GetComponent<Card>().GrabIkzCost() <= 2)
                        {
                            shouldProceedToCheckingWeaponsToPlay = true;
                        }
                    }
                    if (shouldProceedToCheckingWeaponsToPlay)
                    {
                        isCheckingForWeaponNowEquipped = true;
                        List<GameObject> QualifiedWeapons = new List<GameObject>();
                        foreach (GameObject card in gameManager.FindAllWeaponsInDiscard(isPlayer1Activating))
                        {
                            if (card.GetComponent<Card>().GrabIkzCost() <= 2)
                            {
                                QualifiedWeapons.Add(card);
                            }
                        }

                        yield return new WaitForSeconds(.1f);
                        gameManager.RequestCheckWeaponsInDiscardCardsServerRpc(isPlayer1Activating, 2);

                        int currentIKZUsable = uiManager.GrabPlayerIKZUsable(isPlayer1Activating);//we will reset to this after the weapon is played
                        uiManager.SetPlayerIKZUsableToMaxServerRpc(isPlayer1Activating);//set to max so we can for sure use any weapon discarded thats below the gate power of the card being moved from the alley
                        yield return new WaitForSeconds(.1f);
                        cbh.ShowAbilityDecisionUI(true, "Select weapon to play and then card to equip to(Wu Cha)", "", "", "");
                        RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, false, false, !isPlayer1Activating, false, false);
                        yield return StartCoroutine(WaitWhileSelectingWeaponToPlay(QualifiedWeapons));
                        uiManager.SetPlayerIKZToValueServerRpc(isPlayer1Activating, currentIKZUsable);

                        uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
                        isCheckingForWeaponNowEquipped = false;

                    }
                    else
                    {
                        uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
                        isCheckingForWeaponNowEquipped = false;
                        cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                    }
                }
            }
            isEquippingOnlyToSpecialCard = false;
            Debug.Log(isEquippingOnlyToSpecialCard + "is the value of the isequippingtospecialcard bool");
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingAbilityName == "Bubblemancer" && cardScript.GrabIsInGarden() && uiManager.actionButton.GetComponentInChildren<TextMeshProUGUI>().text == "Play Card")
        {
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);//we need to do this so the function doesn't get ran again for no reason

            Debug.Log("This got ran by the host or client and hopefully only the one. ishost = " + IsHost);
            cbh.ShowAbilityDecisionUI(true, "Do you want to activate BubbleMancers Ability? He will be sacrificed and then you can give Card Effect Dmg Nullification to an Entity in your Garden", "Activate", "", "Don't activate");
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            if (isActivatingAbilityOption1)
            {
                yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                gameManager.DealEffectDamage(cardActivatingAbility, 9999, false, true);
                yield return new WaitForSeconds(.1f);//just a little delay before we draw
                isSelectingCardToApplyMainAbilityTo = true;//we can use this here since this ability can only be run during main phase anyways
                if (gameManager.FindAllEntitiesInTargetArea(isPlayer1Activating, false, true, false, false, false).Length > 0) // we have a card in our garden
                {
                    cbh.ShowAbilityDecisionUI(true, "Select Entity in your Garden to give Card Effect Dmg Nullification until the start of your next turn", "", "", "");
                    RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityTo(isPlayer1Activating, true, false, false, 20, false, true));
                    cardToApplyMainAbilityTo.GetComponent<Card>().SetHasTempCardEffectDmgNullifierAbilityServerRpc(true);
                    Debug.Log("we gave temp ability dmg nullification to " + cardToApplyMainAbilityTo.GetComponent<Card>().GrabCardName());
                }

            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);//we need to do this so the function doesn't get ran again for no reason
            isSelectingCardToApplyMainAbilityTo = false;
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        //Garden abilities end here ///////////////////////////////////////

        RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        // isCheckingForLeaderAbilityActivation = false;
        StartCoroutine(WaitToReEnableEndTurnButton(isPlayer1Activating));
        
        yield break;

    }
    




    private IEnumerator WaitToReEnableEndTurnButton(bool isPlayer1Activating)
    {
        yield return new WaitForSeconds(1f);
        if(isPlayer1Activating == gameManager.GrabIsPlayer1TurnBool())
        {
            cbh.endTurnButtonObj.SetActive(true);
        }
    }














    public IEnumerator DuringEntityHasWeaponEquippedAbilityUsedChecks(GameObject cardActivatingAbility)
    {
        isCheckingForAbilityActivation = true;
        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        Card cardActivatingAbilityScript = cardActivatingAbility.GetComponent<Card>();
        bool isPlayer1Activating = cardActivatingAbilityScript.GrabIsPlayer1Card();
        string cardActivatingAbilityName = cardActivatingAbilityScript.GrabCardName();
        if (cardActivatingAbilityName == "Black Jade Crewleader")
        {
            yield return new WaitForSeconds(.5f);//delay to make sure things have caught up
            // RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            // if (gameManager.FindAllWeaponsEquippedToTargetCardCount(cardActivatingAbility) == 1 && (isPlayer1Activating && IsHost || !isPlayer1Activating && !IsHost))//we only want to activate it for the first weapon equipped
            if (gameManager.FindAllWeaponsEquippedToTargetCardCount(cardActivatingAbility) >= 1 && cardActivatingAbility.GetComponent<Card>().GrabIsFrozen() == false && cardActivatingAbility.GetComponent<Card>().GrabIsConstantAbilityApplied() == false
                 && (isPlayer1Activating && IsHost || !isPlayer1Activating && !IsHost))//we only want to activate it once
            {
                cardActivatingAbilityScript.SetIsConstantAbilityAppliedServerRpc(true);
                yield return new WaitForSeconds(.5f);
                while (cbh.AbilityCheckBackgroundObj.activeInHierarchy) { yield return new WaitForSeconds(.5f); }
                yield return StartCoroutine(cardActivatingAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                cbh.ShowAbilityDecisionUI(true, "Equipped weapon. Increasing attack by 1", "", "", "");
                yield return new WaitForSeconds(1f);
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                int newAttackModifier = cardActivatingAbilityScript.GrabAttackModifier() + 1;
                int newTotalAttack = cardActivatingAbilityScript.GrabBaseAttack() + newAttackModifier + cardActivatingAbilityScript.GrabConstantAttackModifier() > 0 ? cardActivatingAbilityScript.GrabBaseAttack() + newAttackModifier + cardActivatingAbilityScript.GrabConstantAttackModifier() : 0;
                cardActivatingAbilityScript.SetAttackModifierServerRpc(newAttackModifier);
                cardActivatingAbilityScript.SetTotalAttackServerRpc(newTotalAttack);

            }
            else if (((gameManager.FindAllWeaponsEquippedToTargetCardCount(cardActivatingAbility) == 0 && cardActivatingAbilityScript.GrabIsPlayer1Card() == gameManager.GrabIsPlayer1TurnBool()) || cardActivatingAbility.GetComponent<Card>().GrabIsFrozen()) && cardActivatingAbility.GetComponent<Card>().GrabIsConstantAbilityApplied() == true
                 && (isPlayer1Activating && IsHost || !isPlayer1Activating && !IsHost))//we will only use this disable
            {
                cardActivatingAbilityScript.SetIsConstantAbilityAppliedServerRpc(false);
                yield return StartCoroutine(cardActivatingAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                yield return new WaitForSeconds(1f);
                int newAttackModifier = cardActivatingAbilityScript.GrabAttackModifier() - 1;
                int newTotalAttack = cardActivatingAbilityScript.GrabBaseAttack() + newAttackModifier + cardActivatingAbilityScript.GrabConstantAttackModifier() > 0 ? cardActivatingAbilityScript.GrabBaseAttack() + newAttackModifier + cardActivatingAbilityScript.GrabConstantAttackModifier() : 0;
                cardActivatingAbilityScript.SetAttackModifierServerRpc(newAttackModifier);
                cardActivatingAbilityScript.SetTotalAttackServerRpc(newTotalAttack);
            }
            else if(gameManager.FindAllWeaponsEquippedToTargetCardCount(cardActivatingAbility) == 0)//basically just for end of turn when all stats get reset anyways
            {
                cardActivatingAbilityScript.SetIsConstantAbilityAppliedServerRpc(false);
            }
            // RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if(cardActivatingAbilityName == "Piko")
        {
            Debug.Log("Piko has charge = " + cardActivatingAbilityScript.GrabHasChargeAbility() + " and has summoning sickness = " + cardActivatingAbilityScript.GrabHasSummoningSickness());
            if (gameManager.FindAllWeaponsEquippedToTargetCardCount(cardActivatingAbility) >= 1 && cardActivatingAbility.GetComponent<Card>().GrabIsFrozen() == false && cardActivatingAbility.GetComponent<Card>().GrabIsConstantAbilityApplied() == false 
                && (isPlayer1Activating && IsHost || !isPlayer1Activating && !IsHost))//we only want to activate it for the first weapon equipped
            {
                cardActivatingAbilityScript.SetIsConstantAbilityAppliedServerRpc(true);
                yield return new WaitForSeconds(.5f);
                while (cbh.AbilityCheckBackgroundObj.activeInHierarchy){ yield return new WaitForSeconds(.5f); }
                yield return StartCoroutine(cardActivatingAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                cbh.ShowAbilityDecisionUI(true, "Gained charge(ignores summoning sickness)", "", "", "");
                yield return new WaitForSeconds(1f);
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                cardActivatingAbilityScript.SetHasChargeAbilityServerRpc(true);//
                cardActivatingAbilityScript.SetHasSummoningSicknessServerRpc(false);//
            }
        }
    }














    public IEnumerator WhenEndOfYourTurnAbilityChecks(bool turnEnderWasPlayer1)
    {
        int cardsWithEndTurnAbility = 0;
        int cardAbilitiesUsed = 0;
        if((turnEnderWasPlayer1 && IsHost) || (!turnEnderWasPlayer1 && !IsHost))
        {
            //Handle automatic activations first?
            foreach (GameObject entity in gameManager.FindAllEntitiesInTargetArea(IsHost, true, true, false, false, false))
            {
                Card entityScript = entity.GetComponent<Card>();
                Debug.Log(entityScript.GrabHasEndOfYourTurnAbility() + "is the value of the cards end of turn ability bool and the card name is " + entityScript.GrabCardName());
                string cardName = entityScript.GrabCardName();
                if(cardName == "Rooftop Hunter" && entityScript.GrabIsInGarden() && entityScript.GrabIsFrozen() == false && entityScript.GrabIsUntapped())
                    {
                        entityScript.PopUpCardActivatingAbility();
                        cbh.ShowAbilityDecisionUI(true, "Rooftop Hunter was in the Garden and untapped at the end of your turn so she will be sacrificed now.", "", "", "");
                        yield return new WaitForSeconds(1f);
                        cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                        gameManager.DealEffectDamage(entity, 9999, false, false);

                    }
                if (entityScript.GrabIsFrozen() == false && entityScript.GrabHasEndOfYourTurnAbility() && entityScript.GrabUsedOncePerTurnAbility() == false)
                {
                    
                    if (cardName == "Maho" && entityScript.GrabIsInGarden() && gameManager.ReturnCardsCountInSpecifiedPlayersHand(IsHost) <= 2)//experimenting with doing check here
                    {
                        cardsWithEndTurnAbility += 1;
                        entityScript.SetIsBeingCheckedServerRpc(true);//we'll use this for our purposes
                        entityScript.HighLightCardWhenAbilityActivatingServerRpc(true);
                    }
                }
            }
            if(cardsWithEndTurnAbility > 0)
            {
                Debug.Log("We have some cards on our field with end turn abilities");
                uiManager.ResetLastSelectedForDefendingPlayerServerRpc(IsHost);
                while (cardAbilitiesUsed < cardsWithEndTurnAbility)
                {
                    cbh.ShowAbilityDecisionUI(true, "Would you like to use an End Turn Ability? You may have " + (cardsWithEndTurnAbility - cardAbilitiesUsed) + " cards left that can be activated(Assuming their specific activation conditions have been met)", "Use an ability", "", "End Activation Phase(Click here if you don't have any usable abilities");
                    RequestSetCardCoversActiveStatusServerRpc(IsHost, IsHost, !IsHost, !IsHost, !IsHost, IsHost);
                    yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
                    if (isActivatingAbilityOption1)
                    {
                        isSelectingEndOfTurnCardToActivate = true;
                        yield return StartCoroutine(WaitWhileSelectingCardToRunOrApplyToEndTurnAbilityOf(IsHost, true, false, false, 0, 20, true, true));
                        //handle various different card abilities here I guess
                        Card cardScript = cardToRunEndTurnAbilityOf.GetComponent<Card>();
                        string cardName = cardScript.GrabCardName();
                        bool isPlayer1Card = cardScript.GrabIsPlayer1Card();
                        bool isPlayer1Activating = isPlayer1Card;
                        uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Card);
                        cardScript.PopUpCardActivatingAbility();
                        // checking 
                        if (cardName == "Maho" && cardScript.GrabIsInGarden() && gameManager.ReturnCardsCountInSpecifiedPlayersHand(isPlayer1Activating) <= 2)
                        {
                            RequestSetCardCoversActiveStatusServerRpc(IsHost, IsHost, IsHost, !IsHost, !IsHost, !IsHost);
                            cbh.ShowAbilityDecisionUI(true, "We had no more than 2 cards in hand, so we are drawing 1", "", "", "");
                            yield return new WaitForSeconds(1f);
                            Debug.Log("Maho is letting us draw 1 because we had 2 or less cards in hand");

                            gameManager.RequestDrawCardsServerRpc(1, isPlayer1Activating, !isPlayer1Activating, false);
                        }

                        //end turn post ability cleanup and loop count updates 
                        cardScript.HighLightCardWhenAbilityActivatingServerRpc(false);//remove highlight
                        cardScript.SetIsBeingCheckedServerRpc(false);
                        cardScript.SetActiveStatusOfCardBackServerRpc(false, false);
                        cardAbilitiesUsed += 1;
                        Debug.Log("We finished using a end of turn ability");
                    }
                    else
                    {
                        cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                        cardAbilitiesUsed = 1000;//this will break the loop just fine;
                        Debug.Log("we chose not to use any more end of turn abilities");
                    }
                }
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                RequestSetCardCoversActiveStatusServerRpc(false,false,false,false,false,false);
                foreach(GameObject entity in gameManager.FindAllCardObjectsBeingChecked())//end of checks cleanup
                {
                    entity.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);
                    entity.GetComponent<Card>().SetActiveStatusOfCardBackServerRpc(false, false);
                    entity.GetComponent<Card>().HighLightCardWhenAbilityActivatingServerRpc(false);
                }
            }
        }
    }















    public IEnumerator WhenConstantAbilityUpdatedChecks()
    {

        // Debug.Log("our whenconstantcheck was ran");
        //yield return new WaitForSeconds(2f);// we'll start with checking this every 2 seconds
        if (IsHost)//we don't need both players doing this tbh
        {
            GameObject[] cards = gameManager.FindAllCardObjects();
            foreach (GameObject card in cards)
            {
                Card cardScript = card.GetComponent<Card>();
                if (card.GetComponent<Card>().GrabIsWeapon() ||
                    card.GetComponent<Card>().GrabIsEntity() //check entities (that will be somewhere on the field most likely), otw weapon (that is equipped most likely)
                )
                {
                    if((cardScript.GrabCardName() == "Black Jade Crewleader" || cardScript.GrabCardName() == "Piko"))
                    {
                        if (cardScript.GrabIsInGarden() || cardScript.GrabIsInAlley())
                        {
                            yield return StartCoroutine(DuringEntityHasWeaponEquippedAbilityUsedChecks(card));
                        }
                    }
                    if (cardScript.GrabCardName() == "Jay")
                    {
                        if (cardScript.GrabIsConstantAbilityApplied() == false && (cardScript.GrabIsInGarden() || cardScript.GrabIsInAlley()) && cardScript.GrabIsFrozen() == false)
                        {
                            
                            bool shouldApplyAbility = true;//pass by default
                            foreach (GameObject entity in gameManager.FindAllEntitiesInTargetArea(cardScript.GrabIsPlayer1Card(), false, true, false, false, false))
                            {
                                if (entity.GetComponent<Card>().GrabElement() != "Neutral") { shouldApplyAbility = false; break; }//do not pass if element is wrong and then break out of loop because no need to continue
                            }
                            if (shouldApplyAbility)//if we only had neutral elements in the garden
                            {
                                yield return StartCoroutine(cardScript.PopUpCardActivatingAbility());
                                cardScript.SetIsConstantAbilityAppliedServerRpc(true);
                                int newConstantHealthModifier = cardScript.GrabConstantHealthModifier() + 2;
                                cardScript.SetConstantHealthModifierServerRpc(newConstantHealthModifier);
                                cardScript.SetRemainingHealthServerRpc(cardScript.GrabRemainingHealth() + 2);// not certain on this one but for now this is how we'll do it
                                yield return new WaitForSeconds(.15f);
                            }
                        }
                        else if (cardScript.GrabIsConstantAbilityApplied())
                        {
                            bool shouldUnApplyAbility = false;//fail by default
                            foreach (GameObject entity in gameManager.FindAllEntitiesInTargetArea(cardScript.GrabIsPlayer1Card(), false, true, false, false, false))
                            {
                                if (entity.GetComponent<Card>().GrabElement() != "Neutral")
                                {
                                    shouldUnApplyAbility = true;
                                    break;
                                }//reset bonus if element is wrong and then break out of loop because no need to continue
                            }
                            if (cardScript.GrabIsFrozen() == true || shouldUnApplyAbility || (cardScript.GrabIsInGarden() == false && cardScript.GrabIsInAlley() == false))
                            {
                                if (cardScript.GrabIsInGarden() || cardScript.GrabIsInAlley()) { yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); }//do the popup on ability lost only if still on the field
                                cardScript.SetIsConstantAbilityAppliedServerRpc(false);
                                int newConstantHealthModifier = cardScript.GrabConstantHealthModifier() - 2;
                                cardScript.SetConstantHealthModifierServerRpc(newConstantHealthModifier);
                                if (cardScript.GrabRemainingHealth() - 2 <= 0) { gameManager.DealEffectDamage(card, 9999, true, false); }//destroy if we drop below 1 health when the bonus is removed
                                else if (cardScript.GrabIsInGarden() || cardScript.GrabIsInAlley()) { cardScript.SetRemainingHealthServerRpc(cardScript.GrabRemainingHealth() - 2); }//only run if card is still on field, otw this stuff gets taken care of elsewhere
                                yield return new WaitForSeconds(.15f);
                            }
                        }
                    }
                    if (cardScript.GrabCardName() == "JD")
                    {
                        if (cardScript.GrabIsConstantAbilityApplied() == false && (cardScript.GrabIsInGarden() || cardScript.GrabIsInAlley()) && cardScript.GrabIsFrozen() == false)
                        {
                            
                            bool shouldApplyAbility = true;//pass by default
                            foreach (GameObject entity in gameManager.FindAllEntitiesInTargetArea(cardScript.GrabIsPlayer1Card(), false, true, false, false, false))
                            {
                                if (entity.GetComponent<Card>().GrabElement() != "Neutral") { shouldApplyAbility = false; break; }//do not pass if element is wrong and then break out of loop because no need to continue
                            }
                            if (shouldApplyAbility)//if we only had neutral elements in the garden
                            {
                                yield return StartCoroutine(cardScript.PopUpCardActivatingAbility());
                                cardScript.SetIsConstantAbilityAppliedServerRpc(true);
                                int newConstantAttack = cardScript.GrabConstantAttackModifier() + 2;
                                cardScript.SetConstantAttackModifierServerRpc(cardScript.GrabConstantAttackModifier() + 2);
                                cardScript.SetTotalAttackServerRpc(cardScript.GrabBaseAttack() + cardScript.GrabAttackModifier() + newConstantAttack);
                                yield return new WaitForSeconds(.15f);
                            }
                        }
                        else if (cardScript.GrabIsConstantAbilityApplied())
                        {
                            bool shouldUnApplyAbility = false;//fail by default
                            foreach (GameObject entity in gameManager.FindAllEntitiesInTargetArea(cardScript.GrabIsPlayer1Card(), false, true, false, false, false))
                            {
                                if (entity.GetComponent<Card>().GrabElement() != "Neutral")
                                {
                                    shouldUnApplyAbility = true;
                                    break;
                                }//reset bonus if element is wrong and then break out of loop because no need to continue
                            }
                            if (cardScript.GrabIsFrozen() == true || shouldUnApplyAbility || (cardScript.GrabIsInGarden() == false && cardScript.GrabIsInAlley() == false))
                            {
                                if (cardScript.GrabIsInGarden() || cardScript.GrabIsInAlley()) { yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); }//do the popup on ability lost only if still on the field
                                cardScript.SetIsConstantAbilityAppliedServerRpc(false);
                                int newConstantAttack = cardScript.GrabConstantAttackModifier() - 2;
                                cardScript.SetConstantAttackModifierServerRpc(cardScript.GrabConstantAttackModifier() - 2);
                                cardScript.SetTotalAttackServerRpc(cardScript.GrabBaseAttack() + cardScript.GrabAttackModifier() + newConstantAttack);
                                yield return new WaitForSeconds(.15f);
                            }
                        }
                    }
                    // Debug.Log("We foudn a card that meets the conditions and it is " + cardScript.GrabCardName());
                    if (cardScript.GrabCardName() == "Mastersmith Yamada")
                    {
                        if ((card.GetComponent<Card>().GrabIsInGarden() || card.GetComponent<Card>().GrabIsInAlley()) && gameManager.FindAllWeaponsInDiscard(cardScript.GrabIsPlayer1Card()).Length >= 6 && cardScript.GrabIsFrozen() == false && cardScript.GrabIsConstantAbilityApplied() == false)
                        {
                            yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                            cardScript.SetIsConstantAbilityAppliedServerRpc(true);
                            int newConstantAttack = cardScript.GrabConstantAttackModifier() + 2;
                            cardScript.SetConstantAttackModifierServerRpc(cardScript.GrabConstantAttackModifier() + 2);
                            cardScript.SetTotalAttackServerRpc(cardScript.GrabBaseAttack() + cardScript.GrabAttackModifier() + newConstantAttack);
                            yield return new WaitForSeconds(.15f);
                            //Debug.Log("We are updating Mastersmith Yamada to increase his constant attack by 2 and we had " + gameManager.FindAllWeaponsInDiscard(cardScript.GrabIsPlayer1Card()).Length + " weapons in discard and our constant attack is now " + cardScript.GrabConstantAttackModifier());
                        }
                        else if ((gameManager.FindAllWeaponsInDiscard(cardScript.GrabIsPlayer1Card()).Length < 6 && cardScript.GrabIsConstantAbilityApplied() == true && (card.GetComponent<Card>().GrabIsInGarden() || card.GetComponent<Card>().GrabIsInAlley())) || cardScript.GrabIsFrozen() == true)
                        {
                            yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was deactivated
                            cardScript.SetIsConstantAbilityAppliedServerRpc(false);
                            int newConstantAttack = cardScript.GrabConstantAttackModifier() - 2;
                            cardScript.SetConstantAttackModifierServerRpc(cardScript.GrabConstantAttackModifier() - 2);
                            cardScript.SetTotalAttackServerRpc(cardScript.GrabBaseAttack() + cardScript.GrabAttackModifier() + newConstantAttack);
                            yield return new WaitForSeconds(.15f);
                            //Debug.Log("We are updating Mastersmith Yamada to decrease his constant attack by 2 and we had " + gameManager.FindAllWeaponsInDiscard(cardScript.GrabIsPlayer1Card()).Length + " weapons in discard and our constant attack is now " + cardScript.GrabConstantAttackModifier());
                        }
                    }
                    if (cardScript.GrabCardName() == "Tenraku")
                    {
                        if (gameManager.FindAllCardsInPlayersDiscardCount(cardScript.GrabIsPlayer1Card()) >= 15 && cardScript.GrabIsConstantAbilityApplied() == false && card.GetComponent<Card>().GrabWeaponIsEquipped() && card.GetComponent<Card>().GrabIsInDiscard() == false)
                        {
                            Debug.Log("We had enough cards in the discard to activate the ability of tenraku and will add 1 to the attack modifier");
                            yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                            cardScript.SetIsConstantAbilityAppliedServerRpc(true);
                            cardScript.SetWeaponAttackBonusServerRpc(1);
                            GameObject cardEquippedTo = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardScript.GrabIdOfCardEquippedTo()].gameObject;
                            cardEquippedTo.GetComponent<Card>().SetAttackModifierServerRpc(cardEquippedTo.GetComponent<Card>().GrabAttackModifier() + 1);
                            cardEquippedTo.GetComponent<Card>().SetTotalAttackServerRpc(cardEquippedTo.GetComponent<Card>().GrabTotalAttack() + 1);
                        }
                        else if (gameManager.FindAllCardsInPlayersDiscardCount(cardScript.GrabIsPlayer1Card()) < 15 && cardScript.GrabIsConstantAbilityApplied() == true && card.GetComponent<Card>().GrabWeaponIsEquipped() == true)
                        // cardScript.GrabIsConstantAbilityApplied() == true && cardScript.GrabIsInDiscard() && cardScript.gra || cardScript.GrabIsInHand() || cardScript.GrabIsInDeck()) 
                        {
                            Debug.Log("We no longer have enough cards in the discard to activate the ability of tenraku and will reset weaponattackbonus to zero and remove 1 from the constantattackModifier of the cardequippedto");
                            yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                            cardScript.SetIsConstantAbilityAppliedServerRpc(false);
                            if (cardScript.GrabWeaponAttackBonus() > 0)
                            {
                                cardScript.SetWeaponAttackBonusServerRpc(0);
                                GameObject cardEquippedTo = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardScript.GrabIdOfCardEquippedTo()].gameObject;
                                cardEquippedTo.GetComponent<Card>().SetAttackModifierServerRpc(cardEquippedTo.GetComponent<Card>().GrabAttackModifier() - 1);
                                cardEquippedTo.GetComponent<Card>().SetTotalAttackServerRpc(cardEquippedTo.GetComponent<Card>().GrabTotalAttack() - 1);
                            }
                        }
                    }
                    if (cardScript.GrabCardName() == "Raizan")
                    {
                        List<GameObject> raizansOnOurField = new List<GameObject>();
                        foreach (GameObject potentialRaizan in cards)
                        {
                            if (potentialRaizan.GetComponent<Card>().GrabCardName() == "Raizan" && potentialRaizan.GetComponent<Card>().GrabIsEntity() && potentialRaizan.GetComponent<Card>().GrabIsConstantAbilityApplied() == true &&
                                potentialRaizan.GetComponent<Card>().GrabIsPlayer1Card() == cardScript.GrabIsPlayer1Card())
                            {
                                //it's one of our raizans thats activated its ability
                                raizansOnOurField.Add(potentialRaizan);
                            }
                        }
                        bool raizanisPlayer1Card = cardScript.GrabIsPlayer1Card();
                        //if we are not frozen and ability is not applied and we are somewhere on the field we will apply the ability
                        if (cardScript.GrabIsFrozen() == false && cardScript.GrabIsConstantAbilityApplied() == false && (card.GetComponent<Card>().GrabIsInGarden() || card.GetComponent<Card>().GrabIsInAlley()))
                        {
                            cardScript.SetIsConstantAbilityAppliedServerRpc(true);
                            foreach (GameObject targetCard in gameManager.FindAllCardObjects())
                            {
                                if (targetCard.GetComponent<Card>().GrabCardName() == "Ikazuchi" && targetCard.GetComponent<Card>().GrabIsPlayer1Card() == raizanisPlayer1Card && targetCard.GetComponent<Card>().GrabWeaponAttack() == 4)
                                {
                                    yield return new WaitForSeconds(.1f);
                                    targetCard.GetComponent<Card>().SetWeaponAttackServerRpc(5);
                                    yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                                    if (targetCard.GetComponent<Card>().GrabWeaponIsEquipped())//make sure equipped and weapon attack is 4 which is base stat
                                    {
                                        GameObject entityEquippedTo = NetworkManager.Singleton.SpawnManager.SpawnedObjects[targetCard.GetComponent<Card>().GrabIdOfCardEquippedTo()].gameObject;
                                        entityEquippedTo.GetComponent<Card>().SetAttackModifierServerRpc(entityEquippedTo.GetComponent<Card>().GrabAttackModifier() + 1);
                                        entityEquippedTo.GetComponent<Card>().SetTotalAttackServerRpc(entityEquippedTo.GetComponent<Card>().GrabTotalAttack() + 1);
                                    }
                                }
                            }
                        }
                        //if ability is applied and we are not on field or we are frozen then we will unapply it
                        else if ((cardScript.GrabIsConstantAbilityApplied() == true && cardScript.GrabIsInGarden() == false && cardScript.GrabIsInAlley() == false) || (cardScript.GrabIsFrozen() == true && cardScript.GrabIsConstantAbilityApplied() == true))
                        {
                            cardScript.SetIsConstantAbilityAppliedServerRpc(false);//we will set this false because this raizan is no longer on the field or is frozen

                            if (raizansOnOurField.Count == 0 || raizansOnOurField[0] == card && raizansOnOurField.Count == 1)//catch incase we haven't updated the last raizan leaving the field yet for whatever reason
                            {
                                Debug.Log("we are in the phase of reducing ikazuchis weapon attack because we no longer have a raizan on the field or is frozen");
                                foreach (GameObject targetCard in gameManager.FindAllCardObjects())
                                {
                                    if (targetCard.GetComponent<Card>().GrabCardName() == "Ikazuchi" && targetCard.GetComponent<Card>().GrabIsPlayer1Card() == raizanisPlayer1Card && targetCard.GetComponent<Card>().GrabWeaponAttack() == 5)
                                    {
                                        Debug.Log("When reducing we found a ikazuchi that was the players so we should be reducing its attack");
                                        // yield return new WaitForSeconds(.1f);
                                        targetCard.GetComponent<Card>().SetWeaponAttackServerRpc(4);
                                        if (targetCard.GetComponent<Card>().GrabWeaponIsEquipped())//make sure equipped and weapon attack is 4 which is base stat
                                        {

                                            GameObject entityEquippedTo = NetworkManager.Singleton.SpawnManager.SpawnedObjects[targetCard.GetComponent<Card>().GrabIdOfCardEquippedTo()].gameObject;
                                            entityEquippedTo.GetComponent<Card>().SetAttackModifierServerRpc(entityEquippedTo.GetComponent<Card>().GrabAttackModifier() - 1);
                                            entityEquippedTo.GetComponent<Card>().SetTotalAttackServerRpc(entityEquippedTo.GetComponent<Card>().GrabTotalAttack() - 1);

                                        }
                                    }
                                }
                            }

                        }
                    }

                    if (cardScript.GrabCardName() == "Young Shao")
                    {
                        if (cardScript.GrabIsFrozen() == false && cardScript.GrabIsConstantAbilityApplied() == false && (card.GetComponent<Card>().GrabIsInGarden() || card.GetComponent<Card>().GrabIsInAlley()))
                        {
                            bool isPlayer1Activating = cardScript.GrabIsPlayer1Card();
                            int entitiesInOurGarden = gameManager.FindAllEntitiesInTargetArea(isPlayer1Activating, false, true, false, false, false).Length;
                            int entitiesInOpponentsGarden = gameManager.FindAllEntitiesInTargetArea(!isPlayer1Activating, false, true, false, false, false).Length;
                            if (entitiesInOurGarden - entitiesInOpponentsGarden >= 2)//if we have 2 or more entities in our garden than the opponent we can run the effect
                            {
                                yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                                cardScript.SetIsConstantAbilityAppliedServerRpc(true);
                                int newConstantAttack = cardScript.GrabConstantAttackModifier() + 1;
                                cardScript.SetConstantAttackModifierServerRpc(newConstantAttack);
                                cardScript.SetTotalAttackServerRpc(cardScript.GrabBaseAttack() + cardScript.GrabAttackModifier() + newConstantAttack);
                                int newConstantHealthModifier = cardScript.GrabConstantHealthModifier() + 1;
                                cardScript.SetConstantHealthModifierServerRpc(newConstantHealthModifier);
                                cardScript.SetRemainingHealthServerRpc(cardScript.GrabRemainingHealth() + 1);// not certain on this one but for now this is how we'll do it
                                yield return new WaitForSeconds(.15f);
                            }
                        }
                        else if (cardScript.GrabIsConstantAbilityApplied() == true)//if frozen or ability active and no longer on the field
                        {
                            bool isPlayer1Activating = cardScript.GrabIsPlayer1Card();
                            int entitiesInOurGarden = gameManager.FindAllEntitiesInTargetArea(isPlayer1Activating, false, true, false, false, false).Length;
                            int entitiesInOpponentsGarden = gameManager.FindAllEntitiesInTargetArea(!isPlayer1Activating, false, true, false, false, false).Length;
                            if (cardScript.GrabIsFrozen() == true || entitiesInOurGarden - entitiesInOpponentsGarden < 2 || (cardScript.GrabIsInGarden() == false && cardScript.GrabIsInAlley() == false))
                            {
                                if (cardScript.GrabIsInGarden() || cardScript.GrabIsInAlley()) { yield return StartCoroutine(cardScript.PopUpCardActivatingAbility()); }//do the popup on ability lost only if still on the field
                                cardScript.SetIsConstantAbilityAppliedServerRpc(false);
                                int newConstantAttack = cardScript.GrabConstantAttackModifier() - 1;
                                cardScript.SetConstantAttackModifierServerRpc(newConstantAttack);
                                cardScript.SetTotalAttackServerRpc(cardScript.GrabBaseAttack() + cardScript.GrabAttackModifier() + newConstantAttack);
                                int newConstantHealthModifier = cardScript.GrabConstantHealthModifier() - 1;
                                cardScript.SetConstantHealthModifierServerRpc(newConstantHealthModifier);
                                if (cardScript.GrabRemainingHealth() - 1 <= 0) { gameManager.DealEffectDamage(card, 9999, true, false); }//destroy if we drop below 1 health when the bonus is removed
                                else if (cardScript.GrabIsInGarden() || cardScript.GrabIsInAlley()) { cardScript.SetRemainingHealthServerRpc(cardScript.GrabRemainingHealth() - 1); }//only run if card is still on field, otw this stuff gets taken care of elsewhere
                                yield return new WaitForSeconds(.15f);
                            }
                        }
                    }






                }
            }
        }
        yield break;
    }







    public IEnumerator WhenCardReturnedToHandCheck(bool entityReturnedToHand, bool isplayer1ActivatingEffect)
    {

        RequestSetCardCoversActiveStatusServerRpc(true, true, true, true, true, true);//i don't want anyone doing anything while this is up
        yield return new WaitForSeconds(.2f);//just in case

        foreach (GameObject card in gameManager.FindAllCardObjects())
        {
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(true);//just resetting for both i guess
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(false);//just resetting for both i guess

            if (entityReturnedToHand && card.GetComponent<Card>().GrabHasSummoningSickness() == false && card.GetComponent<Card>().GrabIsFrozen() == false && card.GetComponent<Card>().GrabCardName() == "Selis of the Shore" && card.GetComponent<Card>().GrabIsInGarden() && card.GetComponent<Card>().GrabIsUntapped())
            {
                yield return StartCoroutine(card.GetComponent<Card>().PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                ulong cardId = card.GetComponent<NetworkObject>().NetworkObjectId;
                gameManager.SetPlayerToRunFunctionServerRpc(card.GetComponent<Card>().GrabIsPlayer1Card());
                yield return StartCoroutine(WaitWhileAtLeastOnePlayerIsRunningOrBothAreNotRunningFunction(false));//until the serverrpc updates the player network bool for who to run we will wait
                RequestTellPlayerToRunAbilityServerRpc(cardId, card.GetComponent<Card>().GrabIsPlayer1Card(), 0);
                yield return StartCoroutine(WaitWhileAtLeastOnePlayerIsRunningOrBothAreNotRunningFunction(true));//now until neither player is running the function we will wait here before proceeding to the next check

            }
        }
        RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);//i don't want anyone doing anything while this is up
    }




    private IEnumerator WaitWhileAtLeastOnePlayerIsRunningOrBothAreNotRunningFunction(bool waitWhenRunningInsteadOfNotRunning)
    {
        if (waitWhenRunningInsteadOfNotRunning)
        {
            Debug.Log("we were told to wait while one player is running the function that stops any other gameplay actions");
            while (gameManager.GrabIsEitherPlayerRunningFunctionThatStopsPlayersFromDoingAnything())//we are waiting while at least one player is running the function
            {
                yield return new WaitForSeconds(.1f);
            }
        }
        else if (waitWhenRunningInsteadOfNotRunning == false)
        {
            Debug.Log("we were told to wait while neither player is running the function that stops any other gameplay actions");
            while (gameManager.GrabIsEitherPlayerRunningFunctionThatStopsPlayersFromDoingAnything() == false)//we are waiting while both players are not running the function
            {
                yield return new WaitForSeconds(.1f);
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void RequestTellPlayerToRunAbilityServerRpc(ulong cardId, bool tellingPlayer1, int functionToRunIndex)
    {
        TellPlayerToRunAbilityClientRpc(cardId, tellingPlayer1, functionToRunIndex);
    }
    [ClientRpc]
    private void TellPlayerToRunAbilityClientRpc(ulong cardId, bool tellingPlayer1, int functionToRunIndex)
    {
        GameObject cardRunningAbility = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardId].gameObject;
        if (functionToRunIndex == 0)
        {
            if (IsHost && tellingPlayer1)
            {
                StartCoroutine(SelisAbility(true, cardRunningAbility));
            }
            if (!IsHost && !tellingPlayer1)
            {
                StartCoroutine(SelisAbility(false, cardRunningAbility));
            }
        }
    }

    public IEnumerator SelisAbility(bool isPlayer1ActivatingEffect, GameObject card)
    {

        //handle drawing cards or not
        RequestSetCardCoversActiveStatusServerRpc(isPlayer1ActivatingEffect, isPlayer1ActivatingEffect, isPlayer1ActivatingEffect, !isPlayer1ActivatingEffect, !isPlayer1ActivatingEffect, !isPlayer1ActivatingEffect);
        cbh.ShowAbilityDecisionUI(true, "You may tap Selis (because an entity was returned  to owners hand) and draw 1 card", "Tap and draw", "", "Don't tap");
        yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
        if (isActivatingAbilityOption1)
        {
            card.GetComponent<Card>().RequestStartRotatingServerRpc();
            card.GetComponent<Card>().SetIsUntappedServerRpc(false);
            gameManager.RequestDrawCardsServerRpc(1, isPlayer1ActivatingEffect, !isPlayer1ActivatingEffect, false);//have the correct player draw one
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
        }
        else
        {
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
        }
        gameManager.ResetPlayersToRunFunctionserverRpc();//reset so we can go to the check for the next selis
        RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
    }








    [ServerRpc(RequireOwnership = false)]
    public void SwitchPlayerEngagingWithAbilityAndRunOnTheirsServerRpc(ulong cardActivatingAbilityId, bool player1InitiatedAbility)
    {
        SwitchPlayerEngagingWithAbilityAndRunOnTheirsClientRpc(cardActivatingAbilityId, player1InitiatedAbility);
    }
    [ClientRpc]
    private void SwitchPlayerEngagingWithAbilityAndRunOnTheirsClientRpc(ulong cardActivatingAbilityId, bool player1InitiatedAbility)
    {
        if ((player1InitiatedAbility && !IsHost) || (!player1InitiatedAbility && IsHost))
        {
            GameObject cardUsingAbility = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardActivatingAbilityId].gameObject;
            StartCoroutine(HandleRunningAbilityOnOtherPlayersGame(cardUsingAbility, player1InitiatedAbility));
        }
        else
        {
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(player1InitiatedAbility);
        }
    }

    private IEnumerator HandleRunningAbilityOnOtherPlayersGame(GameObject cardUsingAbility, bool player1InitiatedAbility)
    {
        if (cardUsingAbility.GetComponent<Card>().GrabCardName() == "Gou the Iron Judge")
        {
            yield return WhenOnPlayAbilityUsedChecks(cardUsingAbility);//we will go in and run the ability again but as the other player now and so the actual ability should get ran
        }
        yield break;
    }



    public IEnumerator WhenOnPlayAbilityUsedChecks(GameObject cardActivatingOnPlayAbility)
    {
        cbh.endTurnButtonObj.SetActive(false);
        cardToApplyOnPlayAbilityTo = null;
        // isCheckingForAbilityActivation = true;
        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        Card cardActivatingOnPlayAbilityScript = cardActivatingOnPlayAbility.GetComponent<Card>();
        bool isPlayer1Activating = cardActivatingOnPlayAbilityScript.GrabIsPlayer1Card();//sets the player activating the card based on who the card belongs to
        Debug.Log("Card activating on play ability is " + cardActivatingOnPlayAbilityScript.GrabCardName() + " and it is owned by player 1 = " + cardActivatingOnPlayAbilityScript.GrabIsPlayer1Card() + " and it is currently player 1's turn = " + gameManager.GrabIsPlayer1TurnBool());
        string cardActivatingOnPlayAbilityName = cardActivatingOnPlayAbilityScript.GrabCardName();
        uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
        if(cardActivatingOnPlayAbilityName == "Mo")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            if(gameManager.FindAndGrabLeaderCards(isPlayer1Activating).GetComponent<Card>().GrabElement() == "Water")
            {
                cbh.ShowAbilityDecisionUI(true, "Recovering 1 IKZ because your leader is Water Element", "", "", "");
                yield return new WaitForSeconds(1.2f);
                uiManager.SetPlayerIKZUsableServerRpc(isPlayer1Activating, 1);
                StartCoroutine(gameManager.HandleHighlightingCardsInHandAndField(.5f));//want to update because we might have some cards we can play now that we didn't before
            }
            if(gameManager.FindAndGrabLeaderCards(isPlayer1Activating).GetComponent<Card>().GrabElement() == "Fire")
            {
                cbh.ShowAbilityDecisionUI(true, "Your Leader is Fire element: Deal 2 Damage to target leader", "Damage Opponents Leader", "Damage Your Leader", "");
                 yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
                Debug.Log("We got past the ability activation check");
                if (isActivatingAbilityOption1 || isActivatingAbilityOption2)//we will deal damage to opponents leader
                {
                    GameObject leaderCard = null;
                    if (IsHost && isActivatingAbilityOption1)//basically if we are player 1
                    {
                        leaderCard = gameManager.FindAndGrabLeaderCards(false);//we want to find our opponents leader card in this case beacuse wea re damaging theirs
                    }
                    else if (!IsHost && isActivatingAbilityOption1)
                    {
                        leaderCard = gameManager.FindAndGrabLeaderCards(true);//we want to find our opponents leader card in this case because we are damaging theirs
                    }
                    if (IsHost && isActivatingAbilityOption2)//basically if we are player 1
                    {
                        leaderCard = gameManager.FindAndGrabLeaderCards(true);//we want to find our leader card in this case beacuse we are damaging ourselves
                    }
                    else if (!IsHost && isActivatingAbilityOption2)
                    {
                        leaderCard = gameManager.FindAndGrabLeaderCards(false);//we want to find our  leader card in this case because we are damaging ourselves
                    }
                    // gameManager.DamageLeaderCard(1, leaderCard);
                    gameManager.DealEffectDamage(gameManager.FindAndGrabLeaderCards(leaderCard.GetComponent<Card>().GrabIsPlayer1Card()), 2, false, false);//find the leader of whoever is attacking and damage it

                    Debug.Log("we got this far for now and we chose to activate the ability1 = " + isActivatingAbilityOption1 + " or ability2 = " + isActivatingAbilityOption2);

                }
                
            }
            if(gameManager.FindAndGrabLeaderCards(isPlayer1Activating).GetComponent<Card>().GrabElement() == "Lightning")
            {
                cbh.ShowAbilityDecisionUI(true, "Your Leader is Lightning element: Giving Mo charge", "", "", "");
                yield return new WaitForSeconds(1.2f);
                cardActivatingOnPlayAbility.GetComponent<Card>().SetHasChargeAbilityServerRpc(true);
                cardActivatingOnPlayAbility.GetComponent<Card>().SetHasSummoningSicknessServerRpc(false);
            }
            if (gameManager.FindAndGrabLeaderCards(isPlayer1Activating).GetComponent<Card>().GrabElement() == "Earth")
            {
                cbh.ShowAbilityDecisionUI(true, "Your Leader is Earth element: Healing Leader for 2", "", "", "");
                yield return new WaitForSeconds(1.2f);
                gameManager.HealLeaderCard(2, gameManager.FindAndGrabLeaderCards(isPlayer1Activating));//we are dealing negative dmg because we are healing instead
            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if(cardActivatingOnPlayAbilityName == "Soryu no Rin")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility();
            cbh.ShowAbilityDecisionUI(true, "Activating Soryu no Rin's ability. Your hand will be discarded and then all entities in each players garden will be returned to hand.", "", "", "");
            yield return new WaitForSeconds(1.5f);
            List<GameObject> cardsInHand = new List<GameObject>();
            List<GameObject> cardsToReturnToHand = new List<GameObject>();//this list will hold cards for both players
            //handle discarding hand and then returning all cards in garden to hand
            foreach (GameObject card in gameManager.FindAllCardObjects())//hnalde finding all cards that are in our hand and adding them to a list
            {
                if (card.GetComponent<Card>().GrabIsInHand() && card.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1Activating)
                {
                    cardsInHand.Add(card);
                    Debug.Log("The card added to temp hand was " + card.GetComponent<Card>().GrabCardName() + "and it is owned by player1 = " + card.GetComponent<Card>().GrabIsPlayer1Card());
                }
            }
            //handle discarding all the cards
            foreach (GameObject card in cardsInHand)
            {
                Debug.Log("The card clicked was a card in the players hand");
                Vector3 targetPosition = card.GetComponent<Card>().GrabIsPlayer1Card() ? GameObject.Find("Player1DiscardArea").transform.position : GameObject.Find("Player2DiscardArea").transform.position;
                card.GetComponent<Card>().SetIsInDiscardServerRpc(true);
                ulong clickObjectNetworkId = card.GetComponent<NetworkObject>().NetworkObjectId;
                gameManager.RemoveSpecifiedPlayersCardFromHandListServerRpc(card.GetComponent<Card>().GrabIsPlayer1Card(), clickObjectNetworkId);//we can't be forgetting to remove the card from our hand now
                // gameManager.AdjustCardsInHandsLocations(clickedObject.GetComponent<Card>().GrabIsPlayer1Card());//make sure to update our hand card locations
                card.GetComponent<Card>().RequestStartMovingServerRpc(targetPosition, .5f);
                UpdateDiscardCountForAbility(1);
            }
            cbh.ShowAbilityDecisionUI(true, "returning all entites in each players Garden to hand", "", "", "");
            foreach (GameObject entityInGarden in gameManager.FindAllEntitiesInTargetArea(true, false, true, false, false, false))
            {
                cardsToReturnToHand.Add(entityInGarden);//add player 1 entity cards
            }
            foreach (GameObject entityInGarden in gameManager.FindAllEntitiesInTargetArea(false, false, true, false, false, false))
            {
                cardsToReturnToHand.Add(entityInGarden);//add player 2 entity cards
            }
            yield return new WaitForSeconds(1f);
            //handle returning all cards on field to hand of each player
            foreach (GameObject entityInGarden in cardsToReturnToHand)
            {
                entityInGarden.GetComponent<Card>().SetIsInGardenServerRpc(false);
                entityInGarden.GetComponent<Card>().SetIsInHandServerRpc(true);


                if (entityInGarden.GetComponent<Card>().GrabIsUntapped() == false) { entityInGarden.GetComponent<Card>().RequestStartRotatingServerRpc(); }//gotta make sure it goes back to hand orientated right
                gameManager.ResetEntityStatsAndUntap(entityInGarden);
                //potentially do something about the weapons equipped to the card as well
                ulong cardId = entityInGarden.GetComponent<NetworkObject>().NetworkObjectId;
                bool isPlayer1Card = entityInGarden.GetComponent<Card>().GrabIsPlayer1Card();
                gameManager.SendEquippedWeaponsToDiscardServerRpc(cardId, isPlayer1Card);//this should send all equipped weapons to the discard pile
                gameManager.RequestPutCardInHandServerRpc(isPlayer1Card, cardId);//this should put the card back into the players hand
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            }
            //Handle check for any cards that respond to entities being returned to hand
            yield return WhenCardReturnedToHandCheck(true, isPlayer1Activating);
            yield return new WaitForSeconds(.15f);//short delay to prep for next step


            
            //handle ability cleanup
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
            Debug.Log("We succesfully made it to the end of Soryu no Rin ability");
        }
        if(cardActivatingOnPlayAbilityName == "Rainy Day Assassin")
        {
             uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);//we need to do this so the function doesn't get ran again for no reason
                                                                                        // if (IsHost && isPlayer1Activating || !IsHost && !isPlayer1Activating)
                                                                                        // {
            Debug.Log("This got ran by the host or client and hopefully only the one. ishost = " + IsHost);
            int cardsInHand = gameManager.ReturnCardsCountInSpecifiedPlayersHand(isPlayer1Activating);
            cbh.ShowAbilityDecisionUI(true, "Do you want to activate Rainy Day Assassin's Ability? She will be sacrificed and then you can destroy an entity in your opponent's Garden with a cost of 3 or less", "Activate", "", "Don't activate");
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            yield return new WaitForSeconds(.1f);//just a little delay before we draw
            if (isActivatingAbilityOption1)
            {
                yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                gameManager.DealEffectDamage(cardActivatingOnPlayAbility, 9999, false, true);
                yield return new WaitForSeconds(.1f);//just a little delay before we draw
                bool shouldProceed = false;
                foreach (GameObject entity in gameManager.FindAllEntitiesInTargetArea(!isPlayer1Activating, false, true, false, false, false))
                {
                    if (entity.GetComponent<Card>().GrabIkzCost() <= 3) { shouldProceed = true; Debug.Log("Entity Name is " + entity.GetComponent<Card>().GrabCardName() + "and is owned by player1 = " + entity.GetComponent<Card>().GrabIsPlayer1Card()); }
                }
                if (shouldProceed)
                {
                    Debug.Log("We proceeded");
                    cbh.ShowAbilityDecisionUI(true, "Select entity in opponent's Garden with cost 3 or less to destroy", "", "", "");
                    RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityTo(isPlayer1Activating, false, true, false, 0, 3, false, true));
                    gameManager.DealEffectDamage(cardToApplyOnPlayAbilityTo, 9999, false, false);
                }

            }
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
            cbh.ShowAbilityDecisionUI(false, "", "", "", "'");
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
        }
        if (cardActivatingOnPlayAbilityName == "Kaiya Mizumi" && gameManager.ReturnCardsCountInSpecifiedPlayersHand(isPlayer1Activating) > 0)
        {
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);//we need to do this so the function doesn't get ran again for no reason
            int cardsDiscarded = 0;
            bool continuingLoop = true;
            int startingHandCount = gameManager.ReturnCardsCountInSpecifiedPlayersHand(isPlayer1Activating);
            Debug.Log("This got ran by the host or client and hopefully only the one. ishost = " + IsHost);
            while (continuingLoop)
            {
                int cardsInHand = gameManager.ReturnCardsCountInSpecifiedPlayersHand(isPlayer1Activating);
                cbh.ShowAbilityDecisionUI(true, "Do you want to activate/continue Kaiya Mizumis Ability? You can discard up to 4 cards and then draw that many. Current count is " + cardsDiscarded, "Discard", "", "Don't activate");
                RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
                yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
                yield return new WaitForSeconds(.1f);//just a little delay before we draw
                if (isActivatingAbilityOption1 && cardsDiscarded != startingHandCount -1 && cardsDiscarded != 4)
                {
                    cbh.ShowAbilityDecisionUI(true, "Discard card", "", "", "");
                    isDiscardingCardsForAbility = true;
                    RequestSetCardCoversActiveStatusServerRpc(false, isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating);
                    yield return StartCoroutine(WaitWhileDiscardingCardsForAbility(1, cardActivatingOnPlayAbilityScript.GrabIsPlayer1Card()));//gotta discard 2
                    isDiscardingCardsForAbility = false;
                    yield return new WaitForSeconds(.2f);
                    gameManager.AdjustCardsInHandsLocations(isPlayer1Activating);
                    cardsDiscarded += 1;
                }
                else
                {
                    continuingLoop = false;
                    yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                    yield return new WaitForSeconds(.1f);//just a little delay before we draw
                    if (gameManager.ReturnCardsCountInSpecifiedPlayersHand(isPlayer1Activating) == cardsInHand)
                    {
                        for (int i = 0; i < cardsDiscarded; i++)
                        {
                            cardsInHand += 1;

                            gameManager.RequestDrawCardsServerRpc(1, isPlayer1Activating ? true : false, isPlayer1Activating ? false : true, false);

                            yield return new WaitForSeconds(.2f);
                        }

                    }
                    yield return new WaitForSeconds(.1f);//just a little delay before we draw}
                }
            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);//we need to do this so the function doesn't get ran again for no reason
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
            // int cardsDiscarded = 0;
            // bool finishedDiscarding = false;
            // for (int i = 0; i < gameManager.ReturnCardsCountInSpecifiedPlayersHand(isPlayer1Activating); i++)
            // {
            //     cbh.ShowAbilityDecisionUI(true, "Would you like to discard a card? You have discarded " + cardsDiscarded + " cards and will draw that many if you don't discard", "Discard a card", "", "Stop/Don't discard and draw");
            //     yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            //     if (isActivatingAbilityOption1)
            //     {
            //         Debug.Log("we clicked on the first option and should be trying to discard");

            //         yield return StartCoroutine(WaitWhileDiscardingCardsForAbility(1, isPlayer1Activating));
            //         cardsDiscarded += 1;
            //     }
            // }
            // Debug.Log("we broke out of the for loop");
            // gameManager.RequestDrawCardsServerRpc(cardsDiscarded, isPlayer1Activating, !isPlayer1Activating, false);
            // RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
            // cbh.ShowAbilityDecisionUI(false, "", "", "", "");


        }
        if (cardActivatingOnPlayAbilityName == "Johnny")
        {
            yield return new WaitForSeconds(.1f);
            if (gameManager.FindAllEntitiesInTargetArea(isPlayer1Activating, false, true, false, false, false).Length >= 1)
            {
                RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, isPlayer1Activating);
                cbh.ShowAbilityDecisionUI(true, "Select an entity in your garden to boost its attack by 1 until the end of turn", "", "", "");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityTo(isPlayer1Activating, true, false, false, 0, 20, false, true));
                int newAttackModifier = cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabAttackModifier() + 1;
                int totalAttack = cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabTotalAttack();
                cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetTotalAttackServerRpc(totalAttack + 1);
                cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetAttackModifierServerRpc(newAttackModifier);


            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
        }
        if (cardActivatingOnPlayAbilityName == "Gou the Iron Judge" && ((IsHost && isPlayer1Activating) || (!IsHost && !isPlayer1Activating)))
        {
            cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility();
            ulong cardId = cardActivatingOnPlayAbility.GetComponent<NetworkObject>().NetworkObjectId;
            SwitchPlayerEngagingWithAbilityAndRunOnTheirsServerRpc(cardId, isPlayer1Activating);
            Debug.Log("We got past the stage of handing control of Gous ability over to the other player");
        }
        else if (cardActivatingOnPlayAbilityName == "Gou the Iron Judge" && ((IsHost && !isPlayer1Activating) || (!IsHost && isPlayer1Activating)))//this will be for the second run through on player that is choosing the effect but isn't the owner of the card
        {
            RequestSetCardCoversActiveStatusServerRpc(true, true, true, true, true, true);
            int cardsInHand = gameManager.ReturnCardsCountInSpecifiedPlayersHand(IsHost);
            bool hasEntityInGarden = gameManager.FindAllEntitiesInTargetArea(IsHost, false, true, false, false, false).Length >= 1 ? true : false;
            cbh.ShowAbilityDecisionUI(true, "Select one or the Other: Sacrifice an entity in your Garden. Discard 2 cards", "Sacrifice Entity?", "Discard 2 cards?", "");
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            Debug.Log("The player made a choice on sacrificing or discarding");
            if (isActivatingAbilityOption1 && hasEntityInGarden)//if we chose to sacrifice and we have a card that can be sacrificed
            {
                if (IsHost) { RequestSetCardCoversActiveStatusServerRpc(true, true, false, true, true, true); }
                if (!IsHost) { RequestSetCardCoversActiveStatusServerRpc(true, true, true, true, true, false); }
                cbh.ShowAbilityDecisionUI(true, "Select entity in Garden to sacrifice", "", "", "");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityTo(IsHost, true, false, false, 0, 20, false, true));
                gameManager.DealEffectDamage(cardToApplyOnPlayAbilityTo, 9999, false, true);
            }
            if (isActivatingAbilityOption2 && cardsInHand >= 1)// if we chose to discard 2 and have at least 1 card to discard
            {
                if (IsHost) { RequestSetCardCoversActiveStatusServerRpc(false, true, true, true, true, true); }
                if (!IsHost) { RequestSetCardCoversActiveStatusServerRpc(true, true, true, false, true, true); }
                cbh.ShowAbilityDecisionUI(true, "Select 2 cards to Discard (If you have 1 you will discard 1) (They will be immediately discarded upon each selection)", "", "", "");
                isDiscardingCardsForAbility = true;
                if (cardsInHand >= 2)
                {
                    yield return StartCoroutine(WaitWhileDiscardingCardsForAbility(2, IsHost));
                }
                else if (cardsInHand == 1)
                {
                    yield return StartCoroutine(WaitWhileDiscardingCardsForAbility(1, IsHost));
                }
                gameManager.AdjustCardsInHandsLocations(IsHost);

            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(IsHost);
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);

        }
        if (cardActivatingOnPlayAbilityName == "Fumiko")
        {
            Debug.Log("fumiko was played and we are going to see if we can activate her ability");
            yield return new WaitForSeconds(.52f);
            if (gameManager.FindAllEntitiesInTargetArea(isPlayer1Activating, false, true, false, false, false).Length >= 1)
            {
                Debug.Log("We had enough cards in garden for fumiko to use her ability");

                RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
                cbh.ShowAbilityDecisionUI(true, "Would you like to return an entity from your garden to your hand? If so you may play a entity with a cost of 2 or less", "Yes", "", "No");
                yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
                if (isActivatingAbilityOption1)
                {
                    cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility();
                    RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
                    cbh.ShowAbilityDecisionUI(true, "Select entity in garden to return to hand", "", "", "");
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityTo(isPlayer1Activating, true, false, false, 0, 20, false, true));
                    cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                    if (cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsUntapped() == false) { cardToApplyOnPlayAbilityTo.GetComponent<Card>().RequestStartRotatingServerRpc(); }//gotta make sure it goes back to hand orientated right
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsInGardenServerRpc(false);
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsInHandServerRpc(true);


                    gameManager.ResetEntityStatsAndUntap(cardToApplyOnPlayAbilityTo);
                    //potentially do something about the weapons equipped to the card as well
                    ulong cardId = cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                    bool isPlayer1Card = cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsPlayer1Card();
                    gameManager.SendEquippedWeaponsToDiscardServerRpc(cardId, isPlayer1Card);//this should send all equipped weapons to the discard pile
                    gameManager.RequestPutCardInHandServerRpc(isPlayer1Card, cardId);//this should put the card back into the players hand
                    cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                    //Handle check for any cards that respond to entities being returned to hand
                    yield return WhenCardReturnedToHandCheck(true, isPlayer1Activating);
                    yield return new WaitForSeconds(.5f);//short delay to prep for next step
                                                         //select card in hand with cost 2 or less to play now
                    if (gameManager.FindAllEntitiesInTargetArea(isPlayer1Activating, false, false, false, true, false).Length >= 1)
                    {
                        bool hasCardMeetingRequirements = false;
                        foreach (GameObject entity in gameManager.FindAllEntitiesInTargetArea(isPlayer1Activating, false, false, false, true, false))
                        {
                            if (entity.GetComponent<Card>().GrabIkzCost() <= 2) { hasCardMeetingRequirements = true; break; }
                        }
                        if (hasCardMeetingRequirements)
                        {

                            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(true);
                            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(false);
                            cbh.ShowAbilityDecisionUI(true, "Select entity in hand with cost 2 or less to play", "", "", "");
                            RequestSetCardCoversActiveStatusServerRpc(false, isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating);
                            yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToInHand(isPlayer1Activating, true, false, false, 0, 2));
                            GameObject cardToPotentiallyPlay = cardToApplyOnPlayAbilityTo;
                            cardToApplyOnPlayAbilityTo = null;
                            // cardToApplyOnPlayAbilityTo = null;
                            isActivatingAbilityOption1 = false; isActivatingAbilityOption2 = false;
                            yield return new WaitForSeconds(.5f);
                            // RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
                            cbh.ShowAbilityDecisionUI(true, "Do you want to play in the Alley or the Garden?", "Play in Alley", "Play in Garden", "");
                            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
                            if (isActivatingAbilityOption1)
                            {
                                isActivatingAbilityOption1 = false;
                                yield return new WaitForSeconds(.5f);
                                yield return StartCoroutine(CheckFieldAreaForMaxFieldSizeAndPlayEntityOrReplaceCurrentEntityInAreaThenPlayEntity(isPlayer1Activating, true, false, true, true, cardToPotentiallyPlay));
                                // cardToPotentiallyPlay.GetComponent<Card>().SetIsInAlleyServerRpc(true);

                            }
                            else if (isActivatingAbilityOption2)
                            {
                                isActivatingAbilityOption2 = false;
                                yield return new WaitForSeconds(.5f);
                                yield return StartCoroutine(CheckFieldAreaForMaxFieldSizeAndPlayEntityOrReplaceCurrentEntityInAreaThenPlayEntity(isPlayer1Activating, false, true, true, true, cardToPotentiallyPlay));
                                // cardToPotentiallyPlay.GetComponent<Card>().SetIsInGardenServerRpc(true);
                            }
                            cardToApplyOnPlayAbilityTo = null;
                        }
                    }

                }
            }
            cardToApplyOnPlayAbilityTo = null;
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);

        }
        if (cardActivatingOnPlayAbilityName == "Caravan Guard")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            cbh.ShowAbilityDecisionUI(true, "Would you like to deal 1 damage to an entity in your opponents Garden", "Yes", "", "No");
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            if (isActivatingAbilityOption1 && gameManager.FindAllEntitiesInTargetArea(!isPlayer1Activating, false, true, false, false, false).Length >= 1)
            {
                yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility());
                Debug.Log("we activated caravan guards ability and there was at least one valid target in the opponets garden");
                cbh.ShowAbilityDecisionUI(true, "Deal 1 damage to an entity in your opponents Garden", "", "", "");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityTo(isPlayer1Activating, false, true, false, 0, 20, false, true));
                gameManager.DealEffectDamage(cardToApplyOnPlayAbilityTo, 1, false, false);
            }
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);

        }
        if (cardActivatingOnPlayAbilityName == "Mirage Frog")
        {
            RequestSetCardCoversActiveStatusServerRpc(!isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            cardsDiscardedForAbilitySoFar = 100;
            isDiscardingCardsForAbility = false;
            isCheckingForAbilityActivation = false;
            yield return new WaitForSeconds(.15f);
            Debug.Log("The card was Mirage Frog and we are activating their ability");
            cbh.ShowAbilityDecisionUI(true, "You May Discard 1: Return an entity with a cost of 2 or less in any Garden to the owners hand", "Discard", "", "Don't Discard");
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            if (isActivatingAbilityOption1)
            {
                yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                Debug.Log("We are activating mirage frogs ability");
                cbh.ShowAbilityDecisionUI(true, "Select card to discard", "", "", "");
                isDiscardingCardsForAbility = true;
                RequestSetCardCoversActiveStatusServerRpc(!isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
                yield return StartCoroutine(WaitWhileDiscardingCardsForAbility(1, cardActivatingOnPlayAbilityScript.GrabIsPlayer1Card()));
                isDiscardingCardsForAbility = false;
                yield return new WaitForSeconds(.1f);//just a little delay before we select entity to return to hand
                bool shouldProceed = false;
                if (gameManager.FindAllEntitiesInTargetArea(true, false, true, false, false, false).Length > 0) { shouldProceed = true; }
                if (gameManager.FindAllEntitiesInTargetArea(false, false, true, false, false, false).Length > 0) { shouldProceed = true; }
                if (shouldProceed)
                {

                    cbh.ShowAbilityDecisionUI(true, "Return an entity with a cost of 2 or less in any Garden to hand.", "", "", "");
                    uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
                    RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityTo(isPlayer1Activating, true, true, false, 0, 2, false, true));
                    cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsInGardenServerRpc(false);
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsInHandServerRpc(true);

                    //Handle check for any cards that respond to entities being returned to hand
                    yield return WhenCardReturnedToHandCheck(true, isPlayer1Activating);

                    if (cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsUntapped() == false) { cardToApplyOnPlayAbilityTo.GetComponent<Card>().RequestStartRotatingServerRpc(); }//gotta make sure it goes back to hand orientated right
                    gameManager.ResetEntityStatsAndUntap(cardToApplyOnPlayAbilityTo);
                    //potentially do something about the weapons equipped to the card as well
                    ulong cardId = cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                    bool isPlayer1Card = cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsPlayer1Card();
                    gameManager.SendEquippedWeaponsToDiscardServerRpc(cardId, isPlayer1Card);//this should send all equipped weapons to the discard pile
                    gameManager.RequestPutCardInHandServerRpc(isPlayer1Card, cardId);//this should put the card back into the players hand
                    cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                    yield return new WaitForSeconds(.15f);//short delay to prep for next step
                }
            }
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
        }
        if(cardActivatingOnPlayAbilityName == "Mizuto")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
            gameManager.RequestCheckDeckCardsServerRpc(5, isPlayer1Activating);
            yield return new WaitForSeconds(1f);
            GameObject[] cardsBeingChecked = gameManager.FindAllCardObjectsBeingChecked();
            Debug.Log(cardsBeingChecked.Length + " is the amount of cards we are checking rn");
            int validTargets = 0;
            int cardsToCheck = cardsBeingChecked.Length;
            foreach (GameObject card in cardsBeingChecked)
            {
                if (card.GetComponent<Card>().GrabSubType1() == "Driftward" || card.GetComponent<Card>().GrabSubType2() == "Driftward" || card.GetComponent<Card>().GrabSubType3() == "Driftward")
                {
                    Debug.Log("we found a valid target and its name was: " + card.GetComponent<Card>().GrabCardName());
                    validTargets += 1;
                }
                Debug.Log("The subtypes of the cards were as follows: " + card.GetComponent<Card>().GrabSubType1() + " " + card.GetComponent<Card>().GrabSubType2() + " " + card.GetComponent<Card>().GrabSubType3() + " card name is: " + card.GetComponent<Card>().GrabCardName());
            }
            if (validTargets > 0)
            {
                cbh.ShowAbilityDecisionUI(true, "Look at the top 5 cards of your deck, reveal up to 1 Driftward card and add it to your hand, then bottom deck the rest in any order.", "", "", "");
                Debug.Log("we had at least one Driftward card so we are deciding to put it in hand or not");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, true, true, true, "", "Driftward", "Elder Hoshin"));
                Debug.Log("we successfully selected a Driftward card when we had one in the cards being checked");
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                yield return StartCoroutine(cardToApplyOnPlayAbilityTo.GetComponent<Card>().RevealCardForTimePeriod(2f));//before we move the card we will show it for a few seconds
                ulong cardId = cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                gameManager.RequestPutCardInHandServerRpc(isPlayer1Activating, cardId);
                cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);//gotta remove it from cards being checked
                cardsToCheck -= 1;//gotta take one out now

            }
            if (cardsToCheck > 0)//if we had two or more cards we will go through and bottom deck the remaining cards
            {

                cbh.ShowAbilityDecisionUI(true, "Select Card to Bottom Deck", "", "", "");
                for (int i = 0; i < cardsToCheck; i++)
                {
                    Debug.Log("we are now going through the remaining cards and bottom decking them. this is the runthrough number: " + i);
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, true, true, true, "", "", ""));
                    Debug.Log(cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabCardName() + "is the card we should be bottom decking in a moment");
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);
                    gameManager.RequestAddCardToSpecfiedPlayersDeckBottomOrTopServerRpc(isPlayer1Activating, cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId, false);
                    yield return new WaitForSeconds(.1f);//just slowing things down a bit
                }
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");

            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingOnPlayAbilityName == "Alley Guy")
        {
            RequestSetCardCoversActiveStatusServerRpc(false, isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating);
            cardsDiscardedForAbilitySoFar = 100;
            isDiscardingCardsForAbility = false;
            isCheckingForAbilityActivation = false;
            yield return new WaitForSeconds(.3f);
            Debug.Log("The card was alley guy and we are activating his ability");
            cbh.ShowAbilityDecisionUI(true, "You May Discard 1: Draw 1 card", "Discard", "", "Don't Discard");
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            if (isActivatingAbilityOption1)
            {
                yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                Debug.Log("We are activating the alley guys ability for real");
                cbh.ShowAbilityDecisionUI(true, "Select card to discard", "", "", "");
                isDiscardingCardsForAbility = true;
                yield return StartCoroutine(WaitWhileDiscardingCardsForAbility(1, cardActivatingOnPlayAbilityScript.GrabIsPlayer1Card()));
                yield return new WaitForSeconds(.1f);//just a little delay before we draw
                if (isPlayer1Activating)
                {
                    gameManager.RequestDrawCardsServerRpc(1, true, false, false);
                }
                else
                {
                    gameManager.RequestDrawCardsServerRpc(1, false, true, false);
                }
                // gameManager.AdjustCardsInHandsLocations(isPlayer1Activating);//make sure to update our hand card locations
            }
            // SetIsActivatingAbilityOption1Value(false);
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingOnPlayAbilityName == "Aya")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            while (cardActivatingOnPlayAbility.GetComponent<Card>().GrabIsInHand() && (cardActivatingOnPlayAbility.GetComponent<Card>().GrabIsInAlley() != true || cardActivatingOnPlayAbility.GetComponent<Card>().GrabIsInGarden())) { yield return new WaitForSeconds(.1f); }
            if(gameManager.EntityWithXCostOrMoreOrLessExists(2, false, true, isPlayer1Activating, false, true, false, false, false))
            {
                cbh.ShowAbilityDecisionUI(true, "Would you like to return a entity in your garden of cost 2 or more to return a entity in your opponents garden with cost 2 or less?", "Yes", "", "No");
                yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
                if (isActivatingAbilityOption1)//we decided to activate the ability
                {
                    yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                    isActivatingAbilityOption1 = false;
                    cbh.ShowAbilityDecisionUI(true, "Return an entity with a cost of 2 or more in your Garden to hand.", "", "", "");
                    RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityTo(isPlayer1Activating, true, false, false, 2, 20, false, true));
                    cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsInGardenServerRpc(false);
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsInHandServerRpc(true);

                    //Handle check for any cards that respond to entities being returned to hand
                    yield return StartCoroutine(WhenCardReturnedToHandCheck(true, isPlayer1Activating));

                    if (cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsUntapped() == false) { cardToApplyOnPlayAbilityTo.GetComponent<Card>().RequestStartRotatingServerRpc(); }//gotta make sure it goes back to hand orientated right
                    gameManager.ResetEntityStatsAndUntap(cardToApplyOnPlayAbilityTo);
                    //potentially do something about the weapons equipped to the card as well
                    ulong cardId = cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                    bool isPlayer1Card = cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsPlayer1Card();
                    gameManager.SendEquippedWeaponsToDiscardServerRpc(cardId, isPlayer1Card);//this should send all equipped weapons to the discard pile
                    gameManager.RequestPutCardInHandServerRpc(isPlayer1Card, cardId);//this should put the card back into the players hand
                    cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                    yield return new WaitForSeconds(.15f);//short delay to prep for next step
                                                        //select entity in opponents garden now
                    if (gameManager.EntityWithXCostOrMoreOrLessExists(2, true, false, !isPlayer1Activating, false, true, false, false, false))
                    {
                        cbh.ShowAbilityDecisionUI(true, "Return an entity in opponents Garden with cost two or less", "", "", "");
                        yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityTo(isPlayer1Activating, false, true, false, 0, 2, false, true));
                        cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                        cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsInGardenServerRpc(false);
                        cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsInHandServerRpc(true);
                        if (cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsUntapped() == false) { cardToApplyOnPlayAbilityTo.GetComponent<Card>().RequestStartRotatingServerRpc(); }//gotta make sure it goes back to hand orientated right
                        gameManager.ResetEntityStatsAndUntap(cardToApplyOnPlayAbilityTo);
                        //potentially do something about the weapons equipped to the card as well
                        cardId = cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                        isPlayer1Card = cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsPlayer1Card();
                        gameManager.SendEquippedWeaponsToDiscardServerRpc(cardId, isPlayer1Card);//this should send all equipped weapons to the discard pile
                        gameManager.RequestPutCardInHandServerRpc(isPlayer1Card, cardId);//this should put the card back into the players hand

                        //Handle check for any cards that respond to entities being returned to hand
                        yield return WhenCardReturnedToHandCheck(true, isPlayer1Activating);
                    }
                    yield return new WaitForSeconds(.15f);//short delay to prep for next step

                }
            }
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingOnPlayAbilityName == "Benzai the Merchant")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            yield return new WaitForSeconds(.5f);
            yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            yield return new WaitForSeconds(.5f);
            gameManager.RequestDrawCardsServerRpc(1, isPlayer1Activating, !isPlayer1Activating, false);
            yield return new WaitForSeconds(.15f);
            isCheckingForAbilityActivation = false;
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingOnPlayAbilityName == "Black Jade Courier")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
            gameManager.RequestCheckDeckCardsServerRpc(5, isPlayer1Activating);
            yield return new WaitForSeconds(1f);
            GameObject[] cardsBeingChecked = gameManager.FindAllCardObjectsBeingChecked();
            Debug.Log(cardsBeingChecked.Length + " is the amount of cards we are checking rn");
            int validTargets = 0;
            int cardsToCheck = cardsBeingChecked.Length;
            foreach (GameObject card in cardsBeingChecked)
            {
                if ((card.GetComponent<Card>().GrabSubType1() == "Black Jade" || card.GetComponent<Card>().GrabSubType2() == "Black Jade" || card.GetComponent<Card>().GrabSubType3() == "Black Jade") && card.GetComponent<Card>().GrabCardName() != "Black Jade Courier")
                {
                    validTargets += 1;
                }
            }
            if (validTargets > 0)
            {
                cbh.ShowAbilityDecisionUI(true, "Look at the top 5 cards of your deck, reveal up to 1 Black Jade card other than Black Jade Courier and add it to your hand, then bottom deck the rest in any order.", "", "", "");
                Debug.Log("we had at least one Black Jade card so we are deciding to put it in hand or not");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, true, true, true, "", "Black Jade", "Black Jade Courier"));
                Debug.Log("we successfully selected a black jade card when we had one in the cards being checked that wasn't black jade courier");
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                yield return StartCoroutine(cardToApplyOnPlayAbilityTo.GetComponent<Card>().RevealCardForTimePeriod(2f));//before we move the card we will show it for a few seconds
                ulong cardId = cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                gameManager.RequestPutCardInHandServerRpc(isPlayer1Activating, cardId);
                cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);//gotta remove it from cards being checked
                cardsToCheck -= 1;//gotta take one out now

            }
            if (cardsToCheck > 0)//if we had two or more cards we will go through and bottom deck the remaining cards
            {

                cbh.ShowAbilityDecisionUI(true, "Select Card to Bottom Deck", "", "", "");
                for (int i = 0; i < cardsToCheck; i++)
                {
                    Debug.Log("we are now going through the remaining cards and bottom decking them. this is the runthrough number: " + i);
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, true, true, true, "", "", ""));
                    Debug.Log(cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabCardName() + "is the card we should be bottom decking in a moment");
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);
                    gameManager.RequestAddCardToSpecfiedPlayersDeckBottomOrTopServerRpc(isPlayer1Activating, cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId, false);
                    yield return new WaitForSeconds(.1f);//just slowing things down a bit
                }
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");

            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingOnPlayAbilityName == "Elder Hoshin")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
            gameManager.RequestCheckDeckCardsServerRpc(5, isPlayer1Activating);
            yield return new WaitForSeconds(1f);
            GameObject[] cardsBeingChecked = gameManager.FindAllCardObjectsBeingChecked();
            Debug.Log(cardsBeingChecked.Length + " is the amount of cards we are checking rn");
            int validTargets = 0;
            int cardsToCheck = cardsBeingChecked.Length;
            foreach (GameObject card in cardsBeingChecked)
            {
                if (card.GetComponent<Card>().GrabSubType1() == "Steelborn" || card.GetComponent<Card>().GrabSubType2() == "Steelborn" || card.GetComponent<Card>().GrabSubType3() == "Steelborn")
                {
                    Debug.Log("we found a valid target and its name was: " + card.GetComponent<Card>().GrabCardName());
                    validTargets += 1;
                }
                Debug.Log("The subtypes of the cards were as follows: " + card.GetComponent<Card>().GrabSubType1() + " " + card.GetComponent<Card>().GrabSubType2() + " " + card.GetComponent<Card>().GrabSubType3() + " card name is: " + card.GetComponent<Card>().GrabCardName());
            }
            if (validTargets > 0)
            {
                cbh.ShowAbilityDecisionUI(true, "Look at the top 5 cards of your deck, reveal up to 1 Steelborn card and add it to your hand, then bottom deck the rest in any order.", "", "", "");
                Debug.Log("we had at least one Black Jade card so we are deciding to put it in hand or not");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, true, true, true, "", "Steelborn", "Elder Hoshin"));
                Debug.Log("we successfully selected a steelborn card when we had one in the cards being checked");
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                yield return StartCoroutine(cardToApplyOnPlayAbilityTo.GetComponent<Card>().RevealCardForTimePeriod(2f));//before we move the card we will show it for a few seconds
                ulong cardId = cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                gameManager.RequestPutCardInHandServerRpc(isPlayer1Activating, cardId);
                cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);//gotta remove it from cards being checked
                cardsToCheck -= 1;//gotta take one out now

            }
            if (cardsToCheck > 0)//if we had two or more cards we will go through and bottom deck the remaining cards
            {

                cbh.ShowAbilityDecisionUI(true, "Select Card to Bottom Deck", "", "", "");
                for (int i = 0; i < cardsToCheck; i++)
                {
                    Debug.Log("we are now going through the remaining cards and bottom decking them. this is the runthrough number: " + i);
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, true, true, true, "", "", ""));
                    Debug.Log(cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabCardName() + "is the card we should be bottom decking in a moment");
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);
                    gameManager.RequestAddCardToSpecfiedPlayersDeckBottomOrTopServerRpc(isPlayer1Activating, cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId, false);
                    yield return new WaitForSeconds(.1f);//just slowing things down a bit
                }
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");

            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingOnPlayAbilityName == "Black Jade Recruit" && gameManager.VerifyWeaponCardsInSpecifiedPlayersHand(isPlayer1Activating))//make sure we also have a weapon card in hand
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            // RequestSetActivationZoneCoverActiveStatusServerRpc(true);
            cbh.ShowAbilityDecisionUI(true, "You may Discard a weapon card: Look at top 5 cards in your deck and reveal a weapon card if applicable and add it to your hand, then bottom deck the rest of the cards", "discard", "", "don't discard");
            isCheckingForAbilityActivation = true;
            RequestSetCardCoversActiveStatusServerRpc(false, isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating);
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            if (isActivatingAbilityOption1)
            {
                yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                cbh.ShowAbilityDecisionUI(true, "Discard a weapon card", "", "", "");
                Debug.Log("We decided to active the ability");
                isActivatingAbilityOption1 = false;
                gameManager.SetCardsInHandAsBeingChecked(isPlayer1Activating, true);
                yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, false, false, true, "", "", ""));
                gameManager.SetCardsInHandAsBeingChecked(isPlayer1Activating, false);
                yield return new WaitForSeconds(.2f);
                Vector3 targetPosition = isPlayer1Activating ? GameObject.Find("Player1DiscardArea").transform.position : GameObject.Find("Player2DiscardArea").transform.position;
                cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsInDiscardServerRpc(true);
                ulong clickObjectNetworkId = cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                gameManager.RemoveSpecifiedPlayersCardFromHandListServerRpc(isPlayer1Activating, clickObjectNetworkId);//we can't be forgetting to remove the card from our hand now
                // gameManager.AdjustCardsInHandsLocations(clickedObject.GetComponent<Card>().GrabIsPlayer1Card());//make sure to update our hand card locations
                cardToApplyOnPlayAbilityTo.GetComponent<Card>().RequestStartMovingServerRpc(targetPosition, .5f);
                //check the cards
                gameManager.RequestCheckDeckCardsServerRpc(5, isPlayer1Activating);
                yield return new WaitForSeconds(.52f);
                GameObject[] cardsBeingChecked = gameManager.FindAllCardObjectsBeingChecked();
                Debug.Log(cardsBeingChecked.Length + " is the amount of cards we are checking rn");
                int validTargets = 0;
                int cardsToCheck = cardsBeingChecked.Length;
                foreach (GameObject card in cardsBeingChecked)
                {
                    if (card.GetComponent<Card>().GrabIsWeapon())
                    {
                        validTargets += 1;
                    }
                }
                if (validTargets > 0)
                {
                    cbh.ShowAbilityDecisionUI(true, "Select a weapon card to reveal and draw", "", "", "");
                    Debug.Log("we had at least one weapon card so we are deciding to put it in hand or not");
                    RequestSetActivationZoneCoverActiveStatusServerRpc(false);
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, false, false, true, "", "", ""));
                    Debug.Log("we successfully selected a weapon card when we had one in the cards being checked that wasn't black jade courier");
                    cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                    yield return StartCoroutine(cardToApplyOnPlayAbilityTo.GetComponent<Card>().RevealCardForTimePeriod(2f));//before we move the card we will show it for a few seconds
                    ulong cardId = cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                    gameManager.RequestPutCardInHandServerRpc(isPlayer1Activating, cardId);
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);//gotta remove it from cards being checked
                    cardsToCheck -= 1;//gotta take one out now

                }
                if (cardsToCheck > 0)//if we had two or more cards we will go through and bottom deck the remaining cards
                {

                    cbh.ShowAbilityDecisionUI(true, "Select Card to Bottom Deck", "", "", "");
                    for (int i = 0; i < cardsToCheck; i++)
                    {
                        Debug.Log("we are now going through the remaining cards and bottom decking them. this is the runthrough number: " + i);
                        yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, true, true, true, "", "", ""));
                        Debug.Log(cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabCardName() + "is the card we should be bottom decking in a moment");
                        cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);
                        gameManager.RequestAddCardToSpecfiedPlayersDeckBottomOrTopServerRpc(isPlayer1Activating, cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId, false);
                        yield return new WaitForSeconds(.1f);//just slowing things down a bit
                    }
                    cbh.ShowAbilityDecisionUI(false, "", "", "", "");

                }
            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
            RequestSetActivationZoneCoverActiveStatusServerRpc(false);
        }
        if (cardActivatingOnPlayAbilityName == "Crate Rate Kurobo")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
            if (gameManager.FindAllWeaponsInDiscard(isPlayer1Activating).Length == 0)
            {
                cbh.ShowAbilityDecisionUI(true, "Discarding 5 cards (you did not have a weapon in discard)", "", "", "");
                yield return StartCoroutine(gameManager.DiscardDeckCards(isPlayer1Activating, 5));
            }
            else
            {
                cbh.ShowAbilityDecisionUI(true, "Discarding 3 cards (you have a weapon in discard)", "", "", "");
                yield return StartCoroutine(gameManager.DiscardDeckCards(isPlayer1Activating, 3));
            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }

        if (cardActivatingOnPlayAbilityName == "Hayabusa Itto")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            yield return new WaitForSeconds(.5f);
            yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            yield return new WaitForSeconds(.5f);
            gameManager.RequestCheckDeckCardsServerRpc(5, isPlayer1Activating);
            yield return new WaitForSeconds(.52f);
            GameObject[] cardsBeingChecked = gameManager.FindAllCardObjectsBeingChecked();
            // Debug.Log(cardsBeingChecked.Length + " is the amount of cards we are checking rn");
            int validTargets = 0;
            int cardsToCheck = cardsBeingChecked.Length;
            foreach (GameObject card in cardsBeingChecked)
            {
                if (card.GetComponent<Card>().GrabSubType1() == "Watercrafting" || card.GetComponent<Card>().GrabSubType2() == "Watercrafting" || card.GetComponent<Card>().GrabSubType3() == "Watercrafting")
                {
                    validTargets += 1;
                }
            }
            if (validTargets > 0)
            {
                cbh.ShowAbilityDecisionUI(true, "Look at the top 5 cards of your deck, reveal up to 1 WaterCrafting(subtype) card and add it to your hand, then bottom deck the rest in any order.", "", "", "");
                Debug.Log("we had at least one WaterCrafting card so we are deciding to put it in hand or not");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, true, true, true, "", "Watercrafting", ""));
                Debug.Log("we successfully selected a watercrafting card when we had one in the cards being checked");
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                yield return StartCoroutine(cardToApplyOnPlayAbilityTo.GetComponent<Card>().RevealCardForTimePeriod(2f));//before we move the card we will show it for a few seconds
                ulong cardId = cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                gameManager.RequestPutCardInHandServerRpc(isPlayer1Activating, cardId);
                cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);//gotta remove it from cards being checked
                cardsToCheck -= 1;//gotta take one out now

            }
            if (cardsToCheck > 0)//if we had two or more cards we will go through and bottom deck the remaining cards
            {

                cbh.ShowAbilityDecisionUI(true, "Select Card to Bottom Deck", "", "", "");
                for (int i = 0; i < cardsToCheck; i++)
                {
                    Debug.Log("we are now going through the remaining cards and bottom decking them. this is the runthrough number: " + i);
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, true, true, true, "", "", ""));
                    Debug.Log(cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabCardName() + "is the card we should be bottom decking in a moment");
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);
                    gameManager.RequestAddCardToSpecfiedPlayersDeckBottomOrTopServerRpc(isPlayer1Activating, cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId, false);
                    yield return new WaitForSeconds(.1f);//just slowing things down a bit
                }
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");

            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingOnPlayAbilityName == "Hayabusa Saburo")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            int cardsPlayedThisTurn = 0;
            foreach (GameObject entity in gameManager.FindAllEntitiesInTargetArea(isPlayer1Activating, true, true, false, false, false))
            {
                if (entity.GetComponent<Card>().GrabWasPlayedThisTurn() && entity != cardActivatingOnPlayAbility) { cardsPlayedThisTurn += 1; }
            }
            if (cardsPlayedThisTurn >= 2 || (isPlayer1Activating && gameManager.GrabEntitiesPlayedThisTurn(true) >= 2) || (!isPlayer1Activating && gameManager.GrabEntitiesPlayedThisTurn(false) >= 2))//we can activate the ability if we have already played 2 entities this turn
            {
                yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                cbh.ShowAbilityDecisionUI(true, "Drawing 1 card because you played 2 or more entities already this turn", "", "", "");
                isNotAllowingCardInteractions = true;
                yield return new WaitForSeconds(1f);
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                gameManager.RequestDrawCardsServerRpc(1, isPlayer1Activating ? true : false, isPlayer1Activating ? false : true, false);
                isNotAllowingCardInteractions = false;
            }
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingOnPlayAbilityName == "Mizuki")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            yield return StartCoroutine(cardActivatingOnPlayAbilityScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
            // if (isPlayer1Activating) { RequestSetCardCoversActiveStatusServerRpc(true, true, true, false, false, false); }
            // else { RequestSetCardCoversActiveStatusServerRpc(false, false, false, true, true, true); }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            gameManager.RequestCheckDeckCardsServerRpc(3, isPlayer1Activating);
            yield return new WaitForSeconds(.52f);
            GameObject[] cardsBeingChecked = gameManager.FindAllCardObjectsBeingChecked();
            Debug.Log(cardsBeingChecked.Length + " is the amount of cards we are checking rn");
            int validTargets = 0;
            int cardsToCheck = cardsBeingChecked.Length;
            foreach (GameObject card in cardsBeingChecked)
            {
                if (card.GetComponent<Card>().GrabElement() == "Water" && card.GetComponent<Card>().GrabIkzCost() <= 2)
                {
                    validTargets += 1;
                }
            }
            bool willPlayCard = false;
            GameObject cardToPotentiallyPlay = null;
            if (validTargets > 0)
            {
                cbh.ShowAbilityDecisionUI(true, "Look at the top 3 cards of your deck, reveal up to 1 Water Element card with a cost of 2 or less and add it to your hand, if it is an entity with cost 2 or less you may play it in your alley, then bottom deck the rest in any order.", "", "", "");
                Debug.Log("we had at least one WaterCrafting card so we are deciding to put it in hand or not");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 2, false, false, true, true, true, "Water", "", ""));
                Debug.Log("we successfully selected a water card with cost 2 or less when we had one in the cards being checked");
                if (cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabIsEntity())
                {
                    cbh.ShowAbilityDecisionUI(true, "Do you want to play this card in the alley?(It will still be revealed and go to your hand temporarily)", "Play", "", "Don't play");
                    yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
                    if (isActivatingAbilityOption1)
                    {
                        cardToPotentiallyPlay = cardToApplyOnPlayAbilityTo;//need to set this reference for when we play the card later
                        cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);//we don't want it considered checkable anymore
                        willPlayCard = true; //we will be playing this card after we clean some other things up

                        // if (gameManager.GetCountOfAllEntitiesInTargetArea(isPlayer1Activating, true, false, false, false, false) <= 4)//play the card in the alley if we have 4 or less entities there already
                        // {
                        //     //we don't need to do anything here yet
                        // }
                        // else if (gameManager.GetCountOfAllEntitiesInTargetArea(isPlayer1Activating, true, false, false, false, false) == 5) // we already know it's an entity that can be played and we have 5 entities on the field and activating ability 1
                        // {
                        //     ulong cardToPlayLaterId = cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                        //     //handle replacing a card on the field
                        //     cbh.ShowAbilityDecisionUI(true, "Select entity in alley to replace with this new entity(the former will be sent to the discard and is not considered destroyed)", "", "", "");
                        //     if (isPlayer1Activating) { RequestSetCardCoversActiveStatusServerRpc(true, true, false, false, false, false); }
                        //     else { RequestSetCardCoversActiveStatusServerRpc(false, false, false, true, true, false); }
                        //     yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityTo(isPlayer1Activating, true, false, false, 0, 20, true, false));
                        //     gameManager.DealEffectDamage(cardToApplyOnPlayAbilityTo, 9999, false, true);
                        //     yield return WaitWhileFieldLocationIsUnavailable(isPlayer1Activating, true, false);//once we get past this everything should run as normal
                        //                                                                                        //reset cardtoapplyonplayabilityto to the card we stored earlier
                        //     cardToApplyOnPlayAbilityTo = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardToPlayLaterId].gameObject;
                        // }
                        // cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                        // //put the card onto the field now
                        // Vector3 newCardLocation = gameManager.GetEmptyFieldLocation(isPlayer1Activating, true, false);
                        // newCardLocation.y += .2f;
                        // if (cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabHasChargeAbility() == false)
                        // {
                        //     cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetHasSummoningSicknessServerRpc(true);
                        // }
                        // cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsInAlleyServerRpc(true);
                        // cardToApplyOnPlayAbilityTo.GetComponent<Card>().RequestStartMovingServerRpc(newCardLocation, .5f);
                        // cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);//gotta remove it from cards being checked
                        // yield return new WaitForSeconds(.2f);
                        // cardToApplyOnPlayAbilityTo = null;
                    }
                }
                if (willPlayCard || !willPlayCard)//testing, may end up removing this if condition
                {
                    cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                    ulong cardId = cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);//gotta remove it from cards being checked
                    yield return StartCoroutine(cardToApplyOnPlayAbilityTo.GetComponent<Card>().RevealCardForTimePeriod(2f));//before we move the card we will show it for a few seconds
                    cardToApplyOnPlayAbilityTo = null;
                    gameManager.RequestPutCardInHandServerRpc(cardActivatingOnPlayAbility.GetComponent<Card>().GrabIsPlayer1Card(), cardId);
                }
                cardsToCheck -= 1;//gotta take one out now

            }
            if (cardsToCheck > 0)//if we had two or more cards we will go through and bottom deck the remaining cards
            {
                Debug.Log("We still had cards to check");
                RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
                cbh.ShowAbilityDecisionUI(true, "Select Card to Bottom Deck", "", "", "");
                for (int i = 0; i < cardsToCheck; i++)
                {
                    Debug.Log("we are now going through the remaining cards and bottom decking them. this is the runthrough number: " + i);
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, true, true, true, "", "", ""));
                    Debug.Log(cardToApplyOnPlayAbilityTo.GetComponent<Card>().GrabCardName() + "is the card we should be bottom decking in a moment");
                    cardToApplyOnPlayAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);
                    gameManager.RequestAddCardToSpecfiedPlayersDeckBottomOrTopServerRpc(isPlayer1Activating, cardToApplyOnPlayAbilityTo.GetComponent<NetworkObject>().NetworkObjectId, false);
                    yield return new WaitForSeconds(.1f);//just slowing things down a bit
                }
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
            }
            if (willPlayCard == true && cardToPotentiallyPlay != null)
            {
                cardToApplyOnPlayAbilityTo = null; //either get the right object or null as it should or shouldn't be
                yield return StartCoroutine(CheckFieldAreaForMaxFieldSizeAndPlayEntityOrReplaceCurrentEntityInAreaThenPlayEntity(isPlayer1Activating, true, false, true, true, cardToPotentiallyPlay));
            }
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
            // uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
        }



        uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
        isSelectingCardToApplyOnPlayAbilityTo = false;
        // cardToApplyOnPlayAbilityTo = null;
        StartCoroutine(WaitToReEnableEndTurnButton(isPlayer1Activating));
        Debug.Log("The WhenActivatingOnPlayCheck coroutine has ended");
        yield break;
    }
















    //Handle Main Abilities
    public IEnumerator WhenMainAbilityUsedChecks(GameObject cardActivatingMainAbility)
    {

        isCheckingForAbilityActivation = true;
        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        bool isPlayer1Activating = cardActivatingMainAbility.GetComponent<Card>().GrabIsPlayer1Card();
        string cardActivatingMainAbilityName = cardActivatingMainAbility.GetComponent<Card>().GrabCardName();
        if (cardActivatingMainAbility.GetComponent<Card>().GrabIsFrozen()) { yield break; }


        if (cardActivatingMainAbilityName == "Chilling Water")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            int validTargetsCount = 0;//we dont have valid targets until we check
            foreach (GameObject card in gameManager.FindAllCardObjects())//make sure there is a valid card on the opponents side of the field
            {
                if (card.GetComponent<Card>().GrabIsEntity() && card.GetComponent<Card>().GrabIsInGarden() && card.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1Activating && card.GetComponent<Card>().GrabIkzCost() <= 2)
                {
                    validTargetsCount += 1;
                }
            }
            Debug.Log("Validtargets count is: " + validTargetsCount);
            if (validTargetsCount >= 1)
            {
                cbh.ShowAbilityDecisionUI(true, "Select entity in opponents Garden that has cost 2 or less and make it frozen until the start of your next turn", "", "", "");
                RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
                yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityTo(isPlayer1Activating, false, true, false, 2, false, true));
                Debug.Log("We found a valid card to freeze");
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                cardToApplyMainAbilityTo.GetComponent<Card>().SetIsFrozenServerRpc(true);
            }
            //otw we do nothing
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingMainAbilityName == "Fire Orb")
        {
            cbh.ShowAbilityDecisionUI(true, "(Usable during your main phase) Deal up to 5 damage to a leader or an entity in any Garden.", "", "", "");
            yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityTo(isPlayer1Activating, true, true, true, 20, false, true));
            Debug.Log("We found a valid card to deal 5 dmg to");
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            gameManager.DealEffectDamage(cardToApplyMainAbilityTo, 5, false, false);
        }
        if (cardActivatingMainAbilityName == "Fire Storm")
        {
            foreach (GameObject card in gameManager.FindAllCardObjects())
            {
                cbh.ShowAbilityDecisionUI(true, "FireStorm was Played, all entities and leaders will take 2 damage", "", "", "");
                yield return new WaitForSeconds(1f);
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                if (card.GetComponent<Card>().GrabIsEntity() && card.GetComponent<Card>().GrabIsInGarden() || card.GetComponent<Card>().GrabIsLeader())
                {
                    gameManager.DealEffectDamage(card, 2, false, false);
                }
            }
        }
        if (cardActivatingMainAbilityName == "Healing Flutter")
        {
            gameManager.HealLeaderCard(2, gameManager.FindAndGrabLeaderCards(isPlayer1Activating));//we are dealing negative dmg because we are healing instead
        }
        if (cardActivatingMainAbilityName == "Hook Sword Strike")
        {
            cbh.ShowAbilityDecisionUI(true, "Deal 1 damage to an entity in any garden and 1 damage to a leader(click on target entity to deal damage)", "", "", "");
            int validTargetsCount = 0;
            foreach (GameObject card in gameManager.FindAllCardObjects())//make sure there is a valid card in one or the others garden
            {
                if (card.GetComponent<Card>().GrabIsEntity() && card.GetComponent<Card>().GrabIsInGarden())
                {
                    Debug.Log("We found a card in a players garden");
                    validTargetsCount += 1;
                }
            }
            if (validTargetsCount >= 1)
            {

                yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityTo(isPlayer1Activating, true, true, false, 20, false, true));//find entity to dmg
                gameManager.DealEffectDamage(cardToApplyMainAbilityTo, 1, false, false);

            }
            else { }//do nothing, just proceed to selectign leader to damage
            cbh.ShowAbilityDecisionUI(true, "Deal 1 damage to a leader(Click on target leader to deal damage)", "", "", "");
            yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityTo(isPlayer1Activating, true, true, true, 20, false, false));//find leader to dmg
            gameManager.DealEffectDamage(cardToApplyMainAbilityTo, 1, false, false);
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");

        }
        if (cardActivatingMainAbilityName == "Power of Friendship")
        {
            int validTargetsCount = 0;
            foreach (GameObject card in gameManager.FindAllCardObjects())//make sure there is a valid card in one or the others garden
            {
                if (card.GetComponent<Card>().GrabIsEntity() && card.GetComponent<Card>().GrabIsInGarden() && card.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1Activating)
                {
                    Debug.Log("We found a card that has less than or equal to 3 ikz cost in a players garden");
                    validTargetsCount += 1;
                }
            }
            if (validTargetsCount >= 1)
            {
                cbh.ShowAbilityDecisionUI(true, "Boost 2 of your entities in the gardens attack by 1 until the end of the turn (Select first entity)", "", "", "");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityTo(isPlayer1Activating, true, false, false, 20, false, true));
                GameObject cardToAvoid = cardToApplyMainAbilityTo;
                int attackModifier = cardToApplyMainAbilityTo.GetComponent<Card>().GrabAttackModifier();
                int totalAttack = cardToApplyMainAbilityTo.GetComponent<Card>().GrabTotalAttack();
                cardToApplyMainAbilityTo.GetComponent<Card>().SetTotalAttackServerRpc(totalAttack + 1);
                cardToApplyMainAbilityTo.GetComponent<Card>().SetAttackModifierServerRpc(attackModifier + 1);
                if (validTargetsCount >= 2)//see if we can go for the second one or not
                {
                    cbh.ShowAbilityDecisionUI(true, "Boost another entity in the gardens attack by 1 until the end of the turn", "", "", "");
                    yield return StartCoroutine(WaitWhileSelectingSecondCardToApplyMainAbilityTo(isPlayer1Activating, true, false, false, 20, false, true, cardToAvoid));
                    attackModifier = cardToApplyMainAbilityTo.GetComponent<Card>().GrabAttackModifier();
                    totalAttack = cardToApplyMainAbilityTo.GetComponent<Card>().GrabTotalAttack();
                    cardToApplyMainAbilityTo.GetComponent<Card>().SetTotalAttackServerRpc(totalAttack + 1);
                    cardToApplyMainAbilityTo.GetComponent<Card>().SetAttackModifierServerRpc(attackModifier + 1);
                }
            }
            else { }//do nothing
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
        }
        if (cardActivatingMainAbilityName == "Rippling Recall")
        {
            int validTargetsCount = 0;
            foreach (GameObject card in gameManager.FindAllCardObjects())//make sure there is a valid card in our garden with cost 2 or less
            {
                if (card.GetComponent<Card>().GrabIsEntity() && card.GetComponent<Card>().GrabIsInGarden() && card.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1Activating && card.GetComponent<Card>().GrabIkzCost() <= 2)
                {
                    Debug.Log("We found a card that has less than or equal to 2 ikz cost in our garden");
                    validTargetsCount += 1;
                }
            }
            if (validTargetsCount >= 1)
            {
                cbh.ShowAbilityDecisionUI(true, "(Usable during your main phase) Return an entity with a cost of 2 or less in your Garden to your hand: Return up to 1 entity with a cost of 4 or less in your opponent's Garden to its owner's hand. (Select card in your Garden to return)", "", "", "");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityTo(isPlayer1Activating, true, false, false, 2, false, true));
                ulong cardId = cardToApplyMainAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                gameManager.RequestPutCardInHandServerRpc(isPlayer1Activating, cardId);
                cardToApplyMainAbilityTo.GetComponent<Card>().SetIsInGardenServerRpc(false);//it's no longer in the garden
                gameManager.SendEquippedWeaponsToDiscardServerRpc(cardId, isPlayer1Activating);//this should send all equipped weapons to the discard pile
                validTargetsCount = 0; //reset to zero
                foreach (GameObject card in gameManager.FindAllCardObjects())//make sure there is a valid card in our opponents garden with cost 4 or less
                {
                    if (card.GetComponent<Card>().GrabIsEntity() && card.GetComponent<Card>().GrabIsInGarden() && card.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1Activating && card.GetComponent<Card>().GrabIkzCost() <= 4)
                    {
                        Debug.Log("We found a card that has less than or equal to 4 ikz cost in our garden");
                        validTargetsCount += 1;
                    }
                }
                if (validTargetsCount >= 1)
                {
                    cbh.ShowAbilityDecisionUI(true, "Return up to 1 entity with a cost of 4 or less in your opponent's Garden to its owner's hand.", "", "", "");
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityTo(isPlayer1Activating, false, true, false, 4, false, true));
                    cardId = cardToApplyMainAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                    gameManager.RequestPutCardInHandServerRpc(!isPlayer1Activating, cardId);
                    cardToApplyMainAbilityTo.GetComponent<Card>().SetIsInGardenServerRpc(false);//it's no longer in the garden
                    gameManager.SendEquippedWeaponsToDiscardServerRpc(cardId, !isPlayer1Activating);//this should send all equipped weapons to the discard pile

                    //Handle check for any cards that respond to entities being returned to hand
                    yield return WhenCardReturnedToHandCheck(true, isPlayer1Activating);

                }
            }
            else { }//do nothing
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");

        }
        if (cardActivatingMainAbilityName == "Shao's Perseverance" && gameManager.FindAndGrabLeaderCards(isPlayer1Activating).GetComponent<Card>().GrabCardName() == "Shao")//make sure our leader is Shao
        {
            bool cardWasReturnedToHand = false;
            // cbh.ShowAbilityDecisionUI(true, "Return all entities in opponents Garden with cost 4 or less to their hand", "", "", "");
            // yield return new WaitForSeconds(1.5f);
            foreach (GameObject entityCard in gameManager.FindAllEntitiesInTargetArea(!isPlayer1Activating, false, true, false, false, false))//find all entity cards in opposing players garden
            {
                if (entityCard.GetComponent<Card>().GrabIkzCost() <= 4)//if they are 4 or less ikz cost then proceed
                {
                    Debug.Log("we ran this because there was a card that had 4 or less cost and it was " + entityCard.GetComponent<Card>().GrabCardName() + " and it was in garden = " + entityCard.GetComponent<Card>().GrabIsInGarden());
                    cardWasReturnedToHand = true;
                    ulong cardId = entityCard.GetComponent<NetworkObject>().NetworkObjectId;
                    gameManager.RequestPutCardInHandServerRpc(!isPlayer1Activating, cardId);//put it back in the opposing players hand
                    // if (cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsUntapped() == false) { cardToApplyResponseAbilityTo.GetComponent<Card>().RequestStartRotatingServerRpc(); }//gotta make sure it goes back to hand orientated right
                    if (entityCard.GetComponent<Card>().GrabIsUntapped() == false) { entityCard.GetComponent<Card>().RequestStartRotatingServerRpc(); }//gotta make sure it goes back to hand orientated right
                    entityCard.GetComponent<Card>().SetIsInGardenServerRpc(false);//it's no longer in the garden
                    gameManager.ResetEntityStatsAndUntap(entityCard);
                    // gameManager.ResetEntityStatsAndUntap(cardToApplyResponseAbilityTo);
                    gameManager.SendEquippedWeaponsToDiscardServerRpc(cardId, !isPlayer1Activating);//discard equipped weapons
                }
            }
            yield return StartCoroutine(WhenCardReturnedToHandCheck(cardWasReturnedToHand, cardActivatingMainAbility.GetComponent<Card>().GrabIsPlayer1Card()));


            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
        }
        if (cardActivatingMainAbilityName == "Sleight of Hand")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);//we need to do this so the function doesn't get ran again for no reason
            cardsDiscardedForAbilitySoFar = 100;
            isDiscardingCardsForAbility = false;
            isCheckingForAbilityActivation = false;
            yield return new WaitForSeconds(.15f);
            cbh.ShowAbilityDecisionUI(true, "Draw 2 then discard 2", "", "", "");
            if (isPlayer1Activating)
            {
                gameManager.RequestDrawCardsServerRpc(2, true, false, false);
            }
            else if (!isPlayer1Activating) { gameManager.RequestDrawCardsServerRpc(2, false, true, false); }
            isDiscardingCardsForAbility = true;
            RequestSetCardCoversActiveStatusServerRpc(false, isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating);
            yield return StartCoroutine(WaitWhileDiscardingCardsForAbility(2, cardActivatingMainAbility.GetComponent<Card>().GrabIsPlayer1Card()));
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (cardActivatingMainAbilityName == "The Red Bean")
        {
            Debug.Log("We are running the red bean");
            int Validtargets = 0;
            foreach (GameObject entity in gameManager.FindAllCardObjects())
            {
                if (entity.GetComponent<Card>().GrabIsInAlley() || entity.GetComponent<Card>().GrabIsInGarden())
                {
                    Validtargets += 1;
                }
            }
            if (Validtargets > 0)
            {
                Debug.Log("We have a valid target somewhere");
                cbh.ShowAbilityDecisionUI(true, "Give an entity with cost 4 or less Charge(it can attack the same turn it enters the Garden)", "", "", "");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityTo(isPlayer1Activating, true, true, false, 4, true, true));
                Debug.Log("we clicked on a valid target and it was" + cardToApplyMainAbilityTo.GetComponent<Card>().GrabCardName());
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                cardToApplyMainAbilityTo.GetComponent<Card>().SetHasChargeAbilityServerRpc(true);
                cardToApplyMainAbilityTo.GetComponent<Card>().SetHasSummoningSicknessServerRpc(false);//this is in case they are in garden already since we only check for charge when we enter garden
            }
        }
        if (cardActivatingMainAbilityName == "Thunderclap")
        {
            int validTargets = 0;
            foreach (GameObject entity in gameManager.FindAllEntitiesInTargetArea(!isPlayer1Activating, false, true, false, false, false))
            {
                validTargets += 1;
            }
            if (validTargets > 0)
            {
                cbh.ShowAbilityDecisionUI(true, " deal 3 dmg to one entity, then 2 dmg to a different entity, and then deal 1 dmg to another different entity in your opponents garden(if applicable)", "", "", "");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityTo(isPlayer1Activating, false, true, false, 20, false, true));
                gameManager.DealEffectDamage(cardToApplyMainAbilityTo, 3, false, false);
                GameObject cardToAvoid1 = cardToApplyMainAbilityTo;
                if (validTargets > 1)
                {
                    cbh.ShowAbilityDecisionUI(true, " deal 2 dmg to another different entity", "", "", "");
                    yield return StartCoroutine(WaitWhileSelectingSecondCardToApplyMainAbilityTo(isPlayer1Activating, false, true, false, 20, false, true, cardToAvoid1));
                    gameManager.DealEffectDamage(cardToApplyMainAbilityTo, 2, false, false);
                    GameObject cardToAvoid2 = cardToApplyMainAbilityTo;
                    if (validTargets > 2)
                    {
                        cbh.ShowAbilityDecisionUI(true, " deal 1 dmg to another different entity", "", "", "");
                        yield return StartCoroutine(WaitWhileSelectingThirdCardToApplyMainAbilityTo(isPlayer1Activating, false, true, false, 20, false, true, cardToAvoid1, cardToAvoid2));
                        gameManager.DealEffectDamage(cardToApplyMainAbilityTo, 1, false, false);
                    }
                }
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            }

        }
        if (cardActivatingMainAbilityName == "Tidal Insight")
        {
            //potentially need to check for total cards later
            gameManager.RequestCheckDeckCardsServerRpc(3, isPlayer1Activating);
            yield return new WaitForSeconds(1f);
            cbh.ShowAbilityDecisionUI(true, "Look at the top 3 cards of your deck, reveal up to 1 WaterElementIcon card and add it to your hand, then put the rest on the top or bottom of your deck in any order", "", "", "");
            Debug.Log("We finished waiting for one second");
            GameObject[] cardsBeingChecked = gameManager.FindAllCardObjectsBeingChecked();
            Debug.Log(cardsBeingChecked.Length + " is the amount of cards we are checking rn");
            int validTargets = 0;
            int cardsToCheck = cardsBeingChecked.Length;
            foreach (GameObject card in cardsBeingChecked)
            {
                if (card.GetComponent<Card>().GrabElement() == "Water")
                {
                    validTargets += 1;
                }
            }
            if (validTargets > 0)
            {
                Debug.Log("we had at least one water card so we are deciding to put it in hand or not");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, true, "Water", ""));
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                yield return StartCoroutine(cardToApplyMainAbilityTo.GetComponent<Card>().RevealCardForTimePeriod(2f));//before we move the card we will show it for a few seconds
                ulong cardId = cardToApplyMainAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                gameManager.RequestPutCardInHandServerRpc(isPlayer1Activating, cardId);
                cardToApplyMainAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);//gotta remove it from cards being checked
                cardsToCheck -= 1;//gotta take one out now

            }
            if (cardsToCheck > 0)//if we had two or more cards we will go through and top or bottom deck the remaining cards
            {
                bool topDeckedFirstCard = false;
                bool bottomdDeckedFirstCard = false;
                for (int i = 0; i < cardsToCheck; i++)
                {
                    if (topDeckedFirstCard == false && bottomdDeckedFirstCard == false)
                    {
                        cbh.ShowAbilityDecisionUI(true, "Select Card and choose if you want to top or bottom deck it(this choice will persist for the remaining cards)", "", "", "");
                    }
                    else if (topDeckedFirstCard) { cbh.ShowAbilityDecisionUI(true, "Select Card to Top Deck", "", "", ""); }
                    else if (bottomdDeckedFirstCard) { cbh.ShowAbilityDecisionUI(true, "Select Card to Bottom Deck", "", "", ""); }

                    isCheckingForAbilityActivation = true;
                    Debug.Log("we are now going through the remaining cards and top or bottom decking them. this is the runthrough number: " + i);
                    yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityToSpecialCase(isPlayer1Activating, true, false, false, 20, false, false, true, "", ""));
                    Debug.Log(cardToApplyMainAbilityTo.GetComponent<Card>().GrabCardName() + "is the card we should be bototm or top decking in a moment");
                    cardToApplyMainAbilityTo.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);
                    if (topDeckedFirstCard == false && bottomdDeckedFirstCard == false)
                    {
                        cbh.ShowAbilityDecisionUI(true, "Select Card and top or bottom deck it", "Top Deck", "Bottom Deck", "");
                        yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
                    }

                    if (isActivatingAbilityOption1 || topDeckedFirstCard)//ifw we click on the top deck button
                    {
                        topDeckedFirstCard = true;
                        Debug.Log("we are top decking " + cardToApplyMainAbilityTo.GetComponent<Card>().GrabCardName());
                        isActivatingAbilityOption1 = false;
                        gameManager.RequestAddCardToSpecfiedPlayersDeckBottomOrTopServerRpc(isPlayer1Activating, cardToApplyMainAbilityTo.GetComponent<NetworkObject>().NetworkObjectId, true);///very temporary will update so we can choose before this is called
                    }
                    if (isActivatingAbilityOption2 || bottomdDeckedFirstCard)// if we click on the bottom deck button
                    {
                        bottomdDeckedFirstCard = true;
                        Debug.Log("we are bottom decking " + cardToApplyMainAbilityTo.GetComponent<Card>().GrabCardName());
                        isActivatingAbilityOption2 = false;
                        gameManager.RequestAddCardToSpecfiedPlayersDeckBottomOrTopServerRpc(isPlayer1Activating, cardToApplyMainAbilityTo.GetComponent<NetworkObject>().NetworkObjectId, false);///very temporary will update so we can choose before this is called
                    }
                }
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");

            }

        }

        //general cleanup at end in case it's needed
        isSelectingCardToApplyMainAbilityTo = false;
        cardToApplyMainAbilityTo = null;
        isCheckingForAbilityActivation = false;
        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        Debug.Log("The WhenActivatingMainCheck coroutine has ended");
        yield break;
    }




























    //Handle Response Abilities
    public IEnumerator WhenResponseAbilityUsedChecks(GameObject cardActivatingResponseAbility)
    {

        if (cardActivatingResponseAbility.GetComponent<Card>().GrabIsEntity() && cardActivatingResponseAbility.GetComponent<Card>().GrabIsFrozen()) { yield break; }//no need to continue
        Debug.Log("We are running the whenresponseabilityusedchecks");
        Card responseCardScript = cardActivatingResponseAbility.GetComponent<Card>();
        bool isPlayer1Activating = cardActivatingResponseAbility.GetComponent<Card>().GrabIsPlayer1Card();
        isCheckingForAbilityActivation = true;
        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        string responseCardName = responseCardScript.GrabCardName();
        Debug.Log("the name of the response card is:" + responseCardName + ":");
        
        if (responseCardName == "Water Orb" && gameManager.ReturnCardsCountInSpecifiedPlayersHand(isPlayer1Activating) >= 2)
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);//we need to do this so the function doesn't get ran again for no reason
            cardsDiscardedForAbilitySoFar = 100;
            isDiscardingCardsForAbility = false;
            isCheckingForAbilityActivation = false;
            yield return new WaitForSeconds(.15f);
            cbh.ShowAbilityDecisionUI(true, "Discard 1 card: Select a entity or leader to reduce their attack by 2 until end of turn", "", "", "");
            isDiscardingCardsForAbility = true;
            Debug.Log(isPlayer1Activating + "is the value of whether this was player1 or not");
            RequestSetCardCoversActiveStatusServerRpc(false, isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating);
            yield return StartCoroutine(WaitWhileDiscardingCardsForAbility(1, responseCardScript.GrabIsPlayer1Card()));
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, false, false, !isPlayer1Activating, false, false);
            cbh.ShowAbilityDecisionUI(true, "Select a entity or leader to reduce their attack by 2 until end of turn", "", "", "");
            gameManager.AdjustCardsInHandsLocations(isPlayer1Activating);//make sure to update our hand card locations
            Debug.Log("We have discarded enough cards to move to selecting a card to apply the effect to");
            yield return StartCoroutine(WaitWhileSelectingCardToApplyResponseAbilityTo(isPlayer1Activating, true, true, true, 20, true, true));
            int newAttackModifier = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabAttackModifier() - 2;
            int newTotalAttack = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabBaseAttack() + cardToApplyResponseAbilityTo.GetComponent<Card>().GrabConstantAttackModifier() + newAttackModifier;
            if (newTotalAttack < 0) { newTotalAttack = 0; }
            cardToApplyResponseAbilityTo.GetComponent<Card>().SetAttackModifierServerRpc(newAttackModifier);
            cardToApplyResponseAbilityTo.GetComponent<Card>().SetTotalAttackServerRpc(newTotalAttack);
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }

        if (responseCardName == "Aquatic Veil" && gameManager.ReturnCardsCountInSpecifiedPlayersHand(isPlayer1Activating) >= 3)//we will only run the effects if we have enough cards in hand and this includes the card being played btw
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);//we need to do this so the function doesn't get ran again for no reason
            cardsDiscardedForAbilitySoFar = 100;
            isDiscardingCardsForAbility = false;
            isCheckingForAbilityActivation = false;
            yield return new WaitForSeconds(.15f);
            cbh.ShowAbilityDecisionUI(true, "Discard 2 cards and then select a entity or leader to reduce their attack by 3 until end of turn", "", "", "");
            isCheckingForAbilityActivation = true;
            isDiscardingCardsForAbility = true;
            RequestSetCardCoversActiveStatusServerRpc(false, isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating);
            yield return StartCoroutine(WaitWhileDiscardingCardsForAbility(2, responseCardScript.GrabIsPlayer1Card()));
            cbh.ShowAbilityDecisionUI(true, "Select a entity or leader to reduce their attack by 3 until end of turn", "", "", "");
            gameManager.AdjustCardsInHandsLocations(isPlayer1Activating);//make sure to update our hand card locations
            Debug.Log("We have discarded enough cards to move to to selecting a card to apply the effect to");
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, false, false, !isPlayer1Activating, false, false);
            yield return StartCoroutine(WaitWhileSelectingCardToApplyResponseAbilityTo(isPlayer1Activating, true, true, true, 20, true, true));
            //now that we have our card selected we can apply the effect to it
            //reduce attack by 3 for the turn
            int newAttackModifier = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabAttackModifier() - 3;
            int newTotalAttack = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabBaseAttack() + cardToApplyResponseAbilityTo.GetComponent<Card>().GrabConstantAttackModifier() + newAttackModifier;
            //make sure attack isn't negative now
            if (newTotalAttack < 0) { newTotalAttack = 0; }
            cardToApplyResponseAbilityTo.GetComponent<Card>().SetAttackModifierServerRpc(newAttackModifier);
            cardToApplyResponseAbilityTo.GetComponent<Card>().SetTotalAttackServerRpc(newTotalAttack);
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (responseCardName == "Commune with Water")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            Debug.Log("running commune with water");
            int validTargetsCount = 0;//we dont have valid targets until we check
            foreach (GameObject card in gameManager.FindAllCardObjects())//make sure there is a valid card in one or the others garden
            {
                if (card.GetComponent<Card>().GrabIsEntity() && card.GetComponent<Card>().GrabIsInGarden() && card.GetComponent<Card>().GrabIkzCost() <= 3)
                {
                    Debug.Log("We found a card that has less than or equal to 3 ikz cost in a players garden");
                    validTargetsCount += 1;
                }
            }
            if (validTargetsCount >= 1)
            {

                cbh.ShowAbilityDecisionUI(true, "(Can be activated in response to opponent attack at beginning of defending players response step) Return an entity with a cost of 3 or less in any Garden to its owner's hand.", "", "", "");
                RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
                yield return StartCoroutine(WaitWhileSelectingCardToApplyResponseAbilityTo(isPlayer1Activating, true, true, false, 3, false, true));
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                cardToApplyResponseAbilityTo.GetComponent<Card>().SetIsInGardenServerRpc(false);
                cardToApplyResponseAbilityTo.GetComponent<Card>().SetIsInHandServerRpc(true);
                if (cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsUntapped() == false) { cardToApplyResponseAbilityTo.GetComponent<Card>().RequestStartRotatingServerRpc(); }//gotta make sure it goes back to hand orientated right
                gameManager.ResetEntityStatsAndUntap(cardToApplyResponseAbilityTo);
                //potentially do something about the weapons equipped to the card as well
                ulong cardId = cardToApplyResponseAbilityTo.GetComponent<NetworkObject>().NetworkObjectId;
                bool isPlayer1Card = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabIsPlayer1Card();
                gameManager.SendEquippedWeaponsToDiscardServerRpc(cardId, isPlayer1Card);//this should send all equipped weapons to the discard pile
                gameManager.RequestPutCardInHandServerRpc(isPlayer1Card, cardId);//this should put the card back into the players hand

                //Handle check for any cards that respond to entities being returned to hand
                yield return WhenCardReturnedToHandCheck(true, isPlayer1Activating);
            }
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);

        }
        if (responseCardName == "Earth Orb")
        {
            cbh.ShowAbilityDecisionUI(true, "Deal up to 1 damage to an opponents leader or entity card in garden and then reduce their attack power by 1 until the end of the turn", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, false, false, !isPlayer1Activating, false, false);
            yield return StartCoroutine(WaitWhileSelectingCardToApplyResponseAbilityTo(isPlayer1Activating, false, true, true, 20, false, true));
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            gameManager.DealEffectDamage(cardToApplyResponseAbilityTo, 1, false, false);
            int newAttackModifier = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabAttackModifier() - 1;
            cardToApplyResponseAbilityTo.GetComponent<Card>().SetAttackModifierServerRpc(newAttackModifier);
            int newTotalAttack = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabTotalAttack() - 1;
            if (newTotalAttack < 0) { newTotalAttack = 0; }
            cardToApplyResponseAbilityTo.GetComponent<Card>().SetTotalAttackServerRpc(newTotalAttack);
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (responseCardName == "Lightning Orb")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
            cbh.ShowAbilityDecisionUI(true, "(Can be activated in response to opponent attack at beginning of defending players response step) Deal up to 1 damage to an entity in your opponent's Garden and up to 1 damage to another entity in your opponent's Garden.", "", "", "");
            int validTargetsCount = 0;
            foreach (GameObject card in gameManager.FindAllCardObjects())//make sure there is a valid card in one or the others garden
            {
                if (card.GetComponent<Card>().GrabIsEntity() && card.GetComponent<Card>().GrabIsInGarden() && card.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1Activating)
                {
                    Debug.Log("We found a card in a players garden");
                    validTargetsCount += 1;
                }
            }
            if (validTargetsCount >= 1)
            {
                Debug.Log("We had a valid target when using lightning orb");

                yield return StartCoroutine(WaitWhileSelectingCardToApplyResponseAbilityTo(isPlayer1Activating, false, true, false, 20, false, true));//target opponents entity card
                gameManager.DealEffectDamage(cardToApplyResponseAbilityTo, 1, false, false);
                GameObject cardToAvoid = cardToApplyResponseAbilityTo;//the card we can't select for the second go around
                cardToApplyResponseAbilityTo = null;
                uiManager.ResetLastSelectedForDefendingPlayerServerRpc(false);
                uiManager.ResetLastSelectedForDefendingPlayerServerRpc(true);

                validTargetsCount = 0;
                foreach (GameObject card in gameManager.FindAllCardObjects())//make sure there is a valid card in one or the others garden
                {
                    if (card.GetComponent<Card>().GrabIsEntity() && card.GetComponent<Card>().GrabIsInGarden() && card.GetComponent<Card>().GrabIsPlayer1Card() != isPlayer1Activating && card != cardToAvoid)
                    {
                        Debug.Log("We found a second in a players garden");
                        validTargetsCount += 1;
                    }
                }
                if (validTargetsCount >= 1)
                {
                    cbh.ShowAbilityDecisionUI(true, "Select the second entity in the garden to dmg", "", "", "");
                    yield return StartCoroutine(WaitWhileSelectingSecondCardToApplyResponseAbilityTo(isPlayer1Activating, false, true, false, 20, false, true, cardToAvoid));//target opponents entity card again
                    gameManager.DealEffectDamage(cardToApplyResponseAbilityTo, 1, false, false);
                }
                else { Debug.Log("There wasn't a second valid target for lightning orb to damage"); }//do nothing
            }
            else { Debug.Log("there were no valid targets for lightning orb to hit to begin with"); }
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);

        }
        if (responseCardName == "Lotus of Paradise")
        {
            
            yield return new WaitForSeconds(.1f);
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            
            int ikzRemaining = isPlayer1Activating ? uiManager.player1IKZUsable.Value : uiManager.player2IKZUsable.Value;
            int ikzLimit = isPlayer1Activating ? uiManager.player1IKZLimit.Value : uiManager.player2IKZLimit.Value;
            if (ikzRemaining + 2 > ikzLimit) { uiManager.SetPlayerIKZUsableToMaxServerRpc(isPlayer1Activating); }
            else { uiManager.SetPlayerIKZUsableServerRpc(isPlayer1Activating, 2); }
            StartCoroutine(gameManager.HandleHighlightingCardsInHandAndField(.5f));
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        if (responseCardName == "Power of Friendship")
        {
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
            int validTargetsCount = 0;
            foreach (GameObject card in gameManager.FindAllCardObjects())//make sure there is a valid card in one or the others garden
            {
                if (card.GetComponent<Card>().GrabIsEntity() && card.GetComponent<Card>().GrabIsInGarden() && card.GetComponent<Card>().GrabIsPlayer1Card() == isPlayer1Activating)
                {
                    Debug.Log("We found a card that has less than or equal to 3 ikz cost in a players garden");
                    validTargetsCount += 1;
                }
            }
            if (validTargetsCount >= 1)
            {
                cbh.ShowAbilityDecisionUI(true, "Boost 2 of your entities in the gardens health by 1 until the end of the turn", "", "", "");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyResponseAbilityTo(isPlayer1Activating, true, false, false, 20, false, true));
                GameObject cardToAvoid = cardToApplyResponseAbilityTo;
                int healthModifier = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabHealthModifier();
                int remainingHealth = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabRemainingHealth();
                cardToApplyResponseAbilityTo.GetComponent<Card>().SetHealthModifierServerRpc(healthModifier + 1);
                cardToApplyResponseAbilityTo.GetComponent<Card>().SetRemainingHealthServerRpc(remainingHealth + 1);
                if (validTargetsCount >= 2)
                {
                    yield return StartCoroutine(WaitWhileSelectingSecondCardToApplyResponseAbilityTo(isPlayer1Activating, true, false, false, 20, false, true, cardToAvoid));
                    healthModifier = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabHealthModifier();
                    remainingHealth = cardToApplyResponseAbilityTo.GetComponent<Card>().GrabRemainingHealth();
                    cardToApplyResponseAbilityTo.GetComponent<Card>().SetHealthModifierServerRpc(healthModifier + 1);
                    cardToApplyResponseAbilityTo.GetComponent<Card>().SetRemainingHealthServerRpc(remainingHealth + 1);
                }
            }
            else { }//do nothing
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }



        //general cleanup at end in case it's needed
        isSelectingCardToApplyResponseAbilityTo = false;
        cardToApplyResponseAbilityTo = null;
        isCheckingForAbilityActivation = false;
        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        Debug.Log("The WhenActivatingReponseCheck coroutine has ended");
        yield break;
    }

























    //weapon equip checks
    public IEnumerator WhenWeaponEquippedChecks(GameObject weapon, string WeaponName, string WeaponAbilityText, string cardEquippingToName, bool isLeader, GameObject CardEquippedTo)
    {

        Debug.Log("the whenweaponequippedchecks function was ran and our weapon name was: " + WeaponName);
        isCheckingForAbilityActivation = true;
        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        bool isPlayer1Activating = weapon.GetComponent<Card>().GrabIsPlayer1Card();
        if (WeaponName == "Black Jade Dagger")
        {
            yield return new WaitForSeconds(.1f);
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            
            cbh.ShowAbilityDecisionUI(true, WeaponAbilityText, "Activate", "", "Skip Activation");
            Debug.Log("We got past the showing ability decision ui");
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            Debug.Log("We got past the ability activation check");
            if (isActivatingAbilityOption1)
            {
                GameObject leaderCard = null;
                if (IsHost)//basically if we are player 1
                {
                    leaderCard = gameManager.FindAndGrabLeaderCards(true);//we want to find our leader card in this case beacuse wea re damaging ourselves
                }
                else if (!IsHost)
                {
                    leaderCard = gameManager.FindAndGrabLeaderCards(false);//we want to find our leader card in this case because we are damaging ourselves
                }

                // gameManager.DamageLeaderCard(1, leaderCard);
                gameManager.DealEffectDamage(gameManager.FindAndGrabLeaderCards(leaderCard.GetComponent<Card>().GrabIsPlayer1Card()), 1, false, false);//find the leader of whoever is attacking and damage it
                weapon.GetComponent<Card>().SetWeaponAttackBonusServerRpc(1);
                CardEquippedTo.GetComponent<Card>().SetAttackModifierServerRpc(CardEquippedTo.GetComponent<Card>().GrabAttackModifier() + 1);
                CardEquippedTo.GetComponent<Card>().SetTotalAttackServerRpc(CardEquippedTo.GetComponent<Card>().GrabTotalAttack() + 1);

                Debug.Log("we got this far for now and we chose to activate the ability = " + isActivatingAbilityOption1);
            }
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }
        else if (WeaponName == "Tenshin")
        {
            yield return new WaitForSeconds(.1f);
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating, !isPlayer1Activating);
            
            yield return new WaitForSeconds(.1f);//little delay to try to ensure the covers get setup right
            cbh.ShowAbilityDecisionUI(true, WeaponAbilityText, "Damage Opponents Leader", "Damage Your Leader", "Skip Activation");
            Debug.Log("We got past the showing ability decision ui");
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            Debug.Log("We got past the ability activation check");
            if (isActivatingAbilityOption1 || isActivatingAbilityOption2)//we will deal damage to opponents leader
            {
                GameObject leaderCard = null;
                if (IsHost && isActivatingAbilityOption1)//basically if we are player 1
                {
                    leaderCard = gameManager.FindAndGrabLeaderCards(false);//we want to find our opponents leader card in this case beacuse wea re damaging theirs
                }
                else if (!IsHost && isActivatingAbilityOption1)
                {
                    leaderCard = gameManager.FindAndGrabLeaderCards(true);//we want to find our opponents leader card in this case because we are damaging theirs
                }
                if (IsHost && isActivatingAbilityOption2)//basically if we are player 1
                {
                    leaderCard = gameManager.FindAndGrabLeaderCards(true);//we want to find our leader card in this case beacuse we are damaging ourselves
                }
                else if (!IsHost && isActivatingAbilityOption2)
                {
                    leaderCard = gameManager.FindAndGrabLeaderCards(false);//we want to find our  leader card in this case because we are damaging ourselves
                }
                // gameManager.DamageLeaderCard(1, leaderCard);
                gameManager.DealEffectDamage(gameManager.FindAndGrabLeaderCards(leaderCard.GetComponent<Card>().GrabIsPlayer1Card()), 1, false, false);//find the leader of whoever is attacking and damage it

                Debug.Log("we got this far for now and we chose to activate the ability1 = " + isActivatingAbilityOption1 + " or ability2 = " + isActivatingAbilityOption2);

            }
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        }

        else if (WeaponName == "Lightning Kanabō")
        {
            CardEquippedTo.GetComponent<Card>().SetHasShockedAbilityServerRpc(true);
            //CardEquippedTo.GetComponent<Card>().SetHasFrozenAbilityServerRpc(true);//this is just a temp to test some things, which it did work but now we are going to remove it for the time being
        }

        else if (WeaponName == "Monk Staff of Warding" && isLeader)
        {
            int currentLeaderCombatArmor = CardEquippedTo.GetComponent<Card>().GrabLeaderCombatArmorStat();
            int newArmorStat = currentLeaderCombatArmor + 1;
            CardEquippedTo.GetComponent<Card>().SetLeaderCombatArmorStatServerRpc(newArmorStat);
            Debug.Log("The leaderarmorcombat stat should now be = " + newArmorStat + "for: " + cardEquippingToName);
        }

        else if (WeaponName == "Stormglass Daggers" && isLeader)
        {
            CardEquippedTo.GetComponent<Card>().SetHasAlleyAttackAbilityServerRpc(true);
            Debug.Log("The leader card we equipped to: " + cardEquippingToName + " now has alley attack for this turn");
        }




        //general cleanup at end in case it's needed
        isCheckingForAbilityActivation = false;
        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        Debug.Log("The WhenWeaponEquippedCheck coroutine has ended");
        RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
        yield break;
    }

    //End whenWeaponEquipped Checks













    public IEnumerator WhenAttackedChecks(GameObject cardAttacked, GameObject attackerCard)
    {

        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        if (cardAttacked.GetComponent<Card>().GrabIsEntity() && cardAttacked.GetComponent<Card>().GrabIsFrozen()) { yield break; }// no need to continue
        Card cardAttackedScript = cardAttacked.GetComponent<Card>();
        bool isPlayer1Activating = cardAttackedScript.GrabIsPlayer1Card();
        string cardattackedName = cardAttackedScript.GrabCardName();
        uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);

        if (cardattackedName == "Gus")
        {
            yield return StartCoroutine(cardAttackedScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
            cbh.ShowAbilityDecisionUI(true, "Woudl you like to return Gus to your Hand?", "Return to Hand", "", "Skip Activation");
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            if (isActivatingAbilityOption1)
            {
                cbh.ShowAbilityDecisionUI(false, "", "", "", "");
                cardAttacked.GetComponent<Card>().SetIsInGardenServerRpc(false);
                cardAttacked.GetComponent<Card>().SetIsInHandServerRpc(true);
                if (cardAttacked.GetComponent<Card>().GrabIsUntapped() == false) { cardAttacked.GetComponent<Card>().RequestStartRotatingServerRpc(); }//gotta make sure it goes back to hand orientated right
                gameManager.ResetEntityStatsAndUntap(cardAttacked);
                //potentially do something about the weapons equipped to the card as well
                ulong cardId = cardAttacked.GetComponent<NetworkObject>().NetworkObjectId;
                bool isPlayer1Card = cardAttacked.GetComponent<Card>().GrabIsPlayer1Card();
                gameManager.SendEquippedWeaponsToDiscardServerRpc(cardId, isPlayer1Card);//this should send all equipped weapons to the discard pile
                gameManager.RequestPutCardInHandServerRpc(isPlayer1Card, cardId);//this should put the card back into the players hand

                //Handle check for any cards that respond to entities being returned to hand
                yield return WhenCardReturnedToHandCheck(true, isPlayer1Activating);
            }
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(true);
        }
        if (cardattackedName == "Black Jade Vault Master")
        {
            yield return StartCoroutine(cardAttackedScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
            cbh.ShowAbilityDecisionUI(true, "Deal 1 dmg to a leader", "Damage Opponents Leader", "Damage Your Leader", "Skip Activation");

            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));

            if (isActivatingAbilityOption1 || isActivatingAbilityOption2)//we will deal damage to opponents leader
            {
                GameObject leaderCard = null;
                if (IsHost && isActivatingAbilityOption1)//basically if we are player 1
                {
                    leaderCard = gameManager.FindAndGrabLeaderCards(false);//we want to find our opponents leader card in this case beacuse wea re damaging theirs
                }
                else if (!IsHost && isActivatingAbilityOption1)
                {
                    leaderCard = gameManager.FindAndGrabLeaderCards(true);//we want to find our opponents leader card in this case because we are damaging theirs
                }
                if (IsHost && isActivatingAbilityOption2)//basically if we are player 1
                {
                    leaderCard = gameManager.FindAndGrabLeaderCards(true);//we want to find our leader card in this case beacuse we are damaging ourselves
                }
                else if (!IsHost && isActivatingAbilityOption2)
                {
                    leaderCard = gameManager.FindAndGrabLeaderCards(false);//we want to find our  leader card in this case because we are damaging ourselves
                }
                // gameManager.DamageLeaderCard(1, leaderCard);
                gameManager.DealEffectDamage(gameManager.FindAndGrabLeaderCards(leaderCard.GetComponent<Card>().GrabIsPlayer1Card()), 1, false, false);//find the leader of whoever is attacking and damage it
                isActivatingAbilityOption1 = false;
                isActivatingAbilityOption2 = false;

                Debug.Log("we got this far for now and we chose to activate the ability1 = " + isActivatingAbilityOption1 + " or ability2 = " + isActivatingAbilityOption2);
            }
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
        }
        if (cardattackedName == "Denmu")
        {
            yield return StartCoroutine(cardAttackedScript.PopUpCardActivatingAbility());
            cbh.ShowAbilityInfoUIForBothPlayersServerRpc(true, "Applying shock to attacking entity or leader");
            yield return new WaitForSeconds(1.5f);
            cbh.ShowAbilityInfoUIForBothPlayersServerRpc(false, "");
            yield return new WaitForSeconds(1f);
            attackerCard.GetComponent<Card>().SetIsShockedServerRpc(true);//give the attacker shock, they don't untap next start phase
        }

        uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
        isCheckingForAbilityActivation = false;//no longer checking when we get to this point
        yield break;
    }

















    public IEnumerator AfterAttackingChecks(GameObject cardThatAttacked)
    {
        // while (cbh.AbilityCheckBackgroundObj.activeInHierarchy)
        // { 
        //     yield return new WaitForSeconds(.1f);
        // }
        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        if (cardThatAttacked.GetComponent<Card>().GrabIsEntity() && cardThatAttacked.GetComponent<Card>().GrabIsFrozen()) { yield break; }// no need to continue
        Card cardThatAttackedScript = cardThatAttacked.GetComponent<Card>();
        bool isPlayer1Activating = cardThatAttackedScript.GrabIsPlayer1Card();
        string cardThatAttackedName = cardThatAttackedScript.GrabCardName();


        if (cardThatAttackedName == "Black Jade Warlord")
        {
            
            yield return new WaitForSeconds(.1f);
            RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, false, false, !isPlayer1Activating, false, false);
            
            cbh.ShowAbilityDecisionUI(true, "You may Sacrifice Black Jade Warlord: Give a Leader or an Entity in your Garden +2 attack until end of turn ", "Sacrifice?", "", "Skip Activation");

            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));

            if (isActivatingAbilityOption1)//we will deal damage to opponents leader
            {
                yield return StartCoroutine(cardThatAttackedScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
                uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
                isActivatingAbilityOption1 = false;
                gameManager.DealEffectDamage(cardThatAttacked, 9999, false, true);
                yield return new WaitForSeconds(.1f);
                cbh.ShowAbilityDecisionUI(true, "Select a leader or any of your Garden Entities to give +2 Attack to until the end of turn", "", "", "");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyAfterAttackingAbilityTo(isPlayer1Activating, true, false, true, 0, 20, false, true));
                int newAttackModifier = cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabAttackModifier() + 2;
                int newTotalAttack = cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabBaseAttack() + cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabConstantAttackModifier() + newAttackModifier >= 0 ?
                    cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabBaseAttack() + cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().GrabConstantAttackModifier() + newAttackModifier : 0;
                cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().SetAttackModifierServerRpc(newAttackModifier);
                cardToApplyAfterAttackingAbilityTo.GetComponent<Card>().SetTotalAttackServerRpc(newTotalAttack);

            }
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Activating);
        }


        isCheckingForAbilityActivation = false;//no longer checking when we get to this point
        yield break;
    }


























    //Handle Any WhenAttckingChecks
    public IEnumerator WhenAttackingChecks(GameObject[] weapons, GameObject entityOrLeaderAttacking)
    {
        // while (cbh.AbilityCheckBackgroundObj.activeInHierarchy)
        // { 
        //     yield return new WaitForSeconds(.1f);
        // }
        string attackerName = "";
        attackerScript = null;
        isCheckingForAbilityActivation = true;
        isActivatingAbilityOption1 = false;
        isActivatingAbilityOption2 = false;
        bool isPlayer1Activating;
        bool isPlayer1Attacking = entityOrLeaderAttacking.GetComponent<Card>().GrabIsPlayer1Card();
        if (entityOrLeaderAttacking.GetComponent<Card>().GrabIsFrozen() || entityOrLeaderAttacking == null) { yield break; }//probably wont happen but if so no need to continue
        //some setup for getting our weapon and attacker script references
        // if (entityOrLeaderAttacking != null)
        // {
        attackerScript = entityOrLeaderAttacking.GetComponent<Card>();
        attackerName = attackerScript.GrabCardName();
        isPlayer1Activating = attackerScript.GrabIsPlayer1Card();

        // }
        // else { attackerName = null; }
        isCheckingForAbilityActivation = true;
        Debug.Log("We started checking whenAttackingChecks");

        Debug.Log("The entity or leader attacking is: " + attackerScript.GrabCardName());
        //handle all weapon related when attacking abilities in here
        foreach (GameObject weapon in weapons)
        {
            Card weaponScript = weapon.GetComponent<Card>();
            if (weaponScript.GrabCardName() == "Ikazuchi" && entityOrLeaderAttacking.GetComponent<Card>().GrabCardName() == "Raizan" || entityOrLeaderAttacking.GetComponent<Card>().GrabCardName() == "Raizan-Leader")
            {
                //we are dealing damage to opponents cards so we want to deal dmg to the player that doesn't own the weapon
                foreach (GameObject entity in gameManager.FindAllEntitiesInTargetArea(!weaponScript.GrabIsPlayer1Card(), false, true, false, false, false))
                {
                    gameManager.DealEffectDamage(entity, 1, false, false);
                    yield return new WaitForSeconds(.1f);
                }
            }

            if (weaponScript.GrabCardName() == "Lightning Shuriken")
            {
                if (weaponScript.GrabIsPlayer1Card())
                {
                    gameManager.GrabFirstCardInPlayersDeck(true).GetComponent<Card>().SetIsInDiscardServerRpc(true);//update so it knows it's in discard not deck
                    gameManager.GrabFirstCardInPlayersDeck(true).GetComponent<Card>().RequestStartMovingServerRpc(GameObject.Find("Player1DiscardArea").transform.position, .5f);
                    gameManager.RequestRemoveFirstCardFromSpecifiedPlayersDeckServerRpc(true);
                }
                else//handle player 2 situation
                {
                    gameManager.GrabFirstCardInPlayersDeck(false).GetComponent<Card>().SetIsInDiscardServerRpc(true);//update so it knows it's in discard not deck
                    gameManager.GrabFirstCardInPlayersDeck(false).GetComponent<Card>().RequestStartMovingServerRpc(GameObject.Find("Player2DiscardArea").transform.position, .5f);
                    gameManager.RequestRemoveFirstCardFromSpecifiedPlayersDeckServerRpc(false);
                }
                yield return new WaitForSeconds(.1f);
            }
        }

        uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Attacking);

        if(attackerName == "Trade Guild Cavalry" && gameManager.FindAllEntitiesInTargetArea(isPlayer1Activating,false,true,false,false,false).Length > 1)//make sure we have another entity in garden
        {
            yield return StartCoroutine(attackerScript.PopUpCardActivatingAbility());
            RequestSetCardCoversActiveStatusServerRpc(true, true, !isPlayer1Activating, true, true, isPlayer1Activating);
            cbh.ShowAbilityDecisionUI(true, "Select another entity in your Garden to give +2 attack to until end of turn", "", "", "");
            while (cardToApplyMainAbilityTo == null || cardToApplyMainAbilityTo.GetComponent<NetworkObject>().NetworkObjectId == entityOrLeaderAttacking.GetComponent<NetworkObject>().NetworkObjectId)
            {
                cardToApplyMainAbilityTo = null;//reset to null each time
                Debug.Log("This is either the first runthrough or we selected the Trade Guild Cavalry that was activating this ability");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyMainAbilityTo(isPlayer1Activating, true, false, false, 20, false, true));
            }
            cbh.ShowAbilityDecisionUI(true, "Buffing the attack of " + cardToApplyMainAbilityTo.GetComponent<Card>().GrabCardName() + "by 2", "", "", "");
            yield return new WaitForSeconds(1f);
            int newAttackModifier = cardToApplyMainAbilityTo.GetComponent<Card>().GrabAttackModifier() + 2;
            int newTotalAttack = cardToApplyMainAbilityTo.GetComponent<Card>().GrabTotalAttack() + 2 > 0 ? cardToApplyMainAbilityTo.GetComponent<Card>().GrabTotalAttack() + 2 : 0;//set to new val otw zero
            cardToApplyMainAbilityTo.GetComponent<Card>().SetAttackModifierServerRpc(newAttackModifier);
            cardToApplyMainAbilityTo.GetComponent<Card>().SetTotalAttackServerRpc(newTotalAttack);
            cardToApplyMainAbilityTo = null; // gotta reset or we might accidentally automatically buff the same card again
            yield return new WaitForSeconds(.1f);
            //cleanup
            RequestSetCardCoversActiveStatusServerRpc(false, false, false, false, false, false);
            cbh.ShowAbilityDecisionUI(false, "", "", "", "");
            
        }
        if (attackerName == "Alley Thug")
        {
            yield return StartCoroutine(attackerScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
            int newAttackModifier = attackerScript.GrabAttackModifier() + 1;
            int newTotalAttack = attackerScript.GrabTotalAttack() + 1 > 0 ? attackerScript.GrabTotalAttack() + 1 : 0;//set to new val otw zero
            attackerScript.SetAttackModifierServerRpc(newAttackModifier);
            attackerScript.SetTotalAttackServerRpc(newTotalAttack);
            yield return new WaitForSeconds(.1f);
        }
        if (attackerName == "Silver Current, Haruhi" && attackerScript.GrabUsedOncePerTurnAbility() == false)
        {
            yield return StartCoroutine(attackerScript.PopUpCardActivatingAbility()); //move the card up a bit and then back down to help symbolize that its ability was activated
            cbh.ShowAbilityDecisionUI(true, "Deal up to 1 Damage to a Leader or an Entity in your opponent's garden", "Damage Leader", "Damage Entity", "Skip activation");
            yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
            if (isActivatingAbilityOption1)
            {
                isActivatingAbilityOption1 = false;
                cbh.ShowAbilityDecisionUI(true, "Choose Leader to Damage", "Damage Opponent's Leader", "Damage your Leader", "");
                yield return StartCoroutine(WaitWhileDecidingToActivateAbility(false));
                if (isActivatingAbilityOption1)
                {
                    isActivatingAbilityOption1 = false;
                    gameManager.DealEffectDamage(gameManager.FindAndGrabLeaderCards(!isPlayer1Activating), 1, false, false);//find the leader of whoever is not attacking and damage it
                }
                else if (isActivatingAbilityOption2)
                {
                    isActivatingAbilityOption2 = false;
                    gameManager.DealEffectDamage(gameManager.FindAndGrabLeaderCards(isPlayer1Activating), 1, false, false);//find the leader of whoever is attacking and damage it
                }
                attackerScript.SetUsedOncePerTurnAbilityServerRpc(true);//gotta set it as used
            }
            if (isActivatingAbilityOption2)
            {
                cbh.ShowAbilityDecisionUI(true, "Select Entity in opponent's Garden to deal 1 damage to", "", "", "");
                yield return StartCoroutine(WaitWhileSelectingCardToApplyOncePerTurnAbilityTo(isPlayer1Attacking, false, true, false, 20, false, true, null, null, false, false));
                gameManager.DealEffectDamage(cardToApplyOncePerTurnAbilityTo, 1, false, false);
                attackerScript.SetUsedOncePerTurnAbilityServerRpc(true);//gotta set it as used
            }
            cbh.ShowAbilityDecisionUI(false, "", "", "", "'");

        }


        uiManager.ResetLastSelectedForDefendingPlayerServerRpc(isPlayer1Attacking);
        isCheckingForAbilityActivation = false;//no longer checking when we get to this point
        yield break;
    }

    //End of When Attacking checks




    //additional helper functions can go here
    //funciton is as it says main thing is the cardToApplyToTypeIndex gotta make sure we line it up properly with
    public IEnumerator CheckFieldAreaForMaxFieldSizeAndPlayEntityOrReplaceCurrentEntityInAreaThenPlayEntity(bool isPlayer1Playing, bool checkingAlley, bool checkingGarden, bool setCardToApplyAbilityToNull, bool cardIsBeingPlayedFromOffField, GameObject cardToPlay)
    {
        cardToApplyAbilityToHolder = null;
        cardToApplyOnPlayAbilityTo = null;
        yield return new WaitForSeconds(.5f);
        bool isPlayer1Activating = isPlayer1Playing;
        Debug.Log("We are stuck in the checkfieldareaformaxfieldsize coroutines ahdncover check loop");
        RequestSetCardCoversActiveStatusServerRpc(isPlayer1Activating, isPlayer1Activating, false, !isPlayer1Activating, !isPlayer1Activating, false);
        
        if (gameManager.GetCountOfAllEntitiesInTargetArea(isPlayer1Playing, checkingAlley, checkingGarden, false, false, false) <= 4)//play the card in the alley/garden if we have 4 or less entities there already
        {
            Debug.Log("we had 4 or less entities in the target area");
            //we don't need to do anything here yet
        }
        else if (gameManager.GetCountOfAllEntitiesInTargetArea(isPlayer1Playing, checkingAlley, checkingGarden, false, false, false) == 5) // we already know it's an entity that can be played and we have 5 entities on the field and activating ability 1
        {
            Debug.Log("we had 5 entities in the target area");
            ulong cardToPlayLaterId = cardToPlay.GetComponent<NetworkObject>().NetworkObjectId;
            //handle replacing a card on the field
            if (checkingAlley) { cbh.ShowAbilityDecisionUI(true, "Select entity in alley to replace with this new entity(the former will be sent to the discard and is not considered destroyed)", "", "", ""); }
            if (checkingGarden) { cbh.ShowAbilityDecisionUI(true, "Select entity in garden to replace with this new entity(the former will be sent to the discard and is not considered destroyed)", "", "", ""); }
            if (isPlayer1Playing) { RequestSetCardCoversActiveStatusServerRpc(true, true, false, false, false, false); }
            else { RequestSetCardCoversActiveStatusServerRpc(false, false, false, true, true, false); }
            yield return StartCoroutine(WaitWhileSelectingCardToApplyOnPlayAbilityTo(isPlayer1Playing, true, false, false, 0, 20, checkingAlley, checkingGarden));//using onplay because it's already flexible
            cardToPlay = cardToApplyOnPlayAbilityTo;//using onplay because it's flexible
            cardToApplyOnPlayAbilityTo = null;//using on play because it's flexible
            gameManager.DealEffectDamage(cardToPlay, 9999, false, true);
            yield return new WaitForSeconds(.3f);
            yield return WaitWhileFieldLocationIsUnavailable(isPlayer1Playing, checkingAlley, checkingGarden);//once we get past this everything should run as normal
            //reset cardtoapplyonplayabilityto to the card we stored earlier
            cardToPlay = NetworkManager.Singleton.SpawnManager.SpawnedObjects[cardToPlayLaterId].gameObject;
        }
        cbh.ShowAbilityDecisionUI(false, "", "", "", "");
        //put the card onto the field now
        Vector3 newCardLocation = gameManager.GetEmptyFieldLocation(isPlayer1Playing, checkingAlley, checkingGarden);
        newCardLocation.y += .2f;
        if (cardToPlay.GetComponent<Card>().GrabHasChargeAbility() == false)
        {
            cardToPlay.GetComponent<Card>().SetHasSummoningSicknessServerRpc(true);
        }
        Debug.Log("new Card Location is" + newCardLocation + "The card we are playing is: " + cardToPlay.GetComponent<Card>().GrabCardName());
        if(checkingAlley){ cardToPlay.GetComponent<Card>().SetIsInAlleyServerRpc(true); }
        if(checkingGarden){ cardToPlay.GetComponent<Card>().SetIsInGardenServerRpc(true); }
        yield return new WaitForSeconds(.2f);//little delay for checking things
        cardToPlay.GetComponent<Card>().RequestStartMovingServerRpc(newCardLocation, .5f);
        cardToPlay.GetComponent<Card>().SetIsBeingCheckedServerRpc(false);//gotta remove it from cards being checked
        ulong cardToPlayId = cardToPlay.GetComponent<NetworkObject>().NetworkObjectId;//need for removing card from hand on server
        gameManager.RemoveSpecifiedPlayersCardFromHandListServerRpc(isPlayer1Playing, cardToPlayId);//need to remove from hand if it indeed is in our hand otw this will do nothing and be fine anyways
        Debug.Log("if" + cardToPlay.GetComponent<Card>().GrabCardName() + "Was in our hand, it is no longer in our hand");
        yield return new WaitForSeconds(.6f);//gotta let the card get to the field first
        gameManager.AdjustCardsInHandsLocations(isPlayer1Playing);//need to update hand card locations for the specified player assuming we took any cards from it
        yield return new WaitForSeconds(.3f);//gotta let the card get to the field first and adjust hand
        if(cardToPlay.transform.position != newCardLocation){ cardToPlay.transform.position = newCardLocation; }
        if (checkingAlley) 
        {
            if (cardToPlay.GetComponent<Card>().GrabIsInAlley() == false) { cardToPlay.GetComponent<Card>().SetIsInAlleyServerRpc(true); }
            if (cardIsBeingPlayedFromOffField)
            {
                cardToPlay.GetComponent<Card>().SetWasPlayedThisTurnServerRpc(true);
                // cardToPlay.GetComponent<Card>().SetWasPlayedThisTurnServerRpc(true);
                if (cardToPlay.GetComponent<Card>().GrabIsPlayer1Card())
                {
                    gameManager.SetPlayer1EntitiesPlayedThisTurnServerRpc(1);
                }
                else
                {
                    gameManager.SetPlayer2EntitiesPlayedThisTurnServerRpc(1);
                } 
                yield return StartCoroutine(WhenOnPlayAbilityUsedChecks(cardToPlay)); 
            } 
        }
        else if (checkingGarden)
        {
            if (cardToPlay.GetComponent<Card>().GrabIsInGarden() == false) { cardToPlay.GetComponent<Card>().SetIsInGardenServerRpc(true); }
            if (cardIsBeingPlayedFromOffField)
            {
                cardToPlay.GetComponent<Card>().SetWasPlayedThisTurnServerRpc(true);
                if (cardToPlay.GetComponent<Card>().GrabIsPlayer1Card())
                {
                    gameManager.SetPlayer1EntitiesPlayedThisTurnServerRpc(1);
                }
                else
                {
                    gameManager.SetPlayer2EntitiesPlayedThisTurnServerRpc(1);
                }
                yield return StartCoroutine(WhenOnPlayAbilityUsedChecks(cardToPlay));
            } 
        }
        if (setCardToApplyAbilityToNull)
        {
            cardToApplyAbilityToHolder = null;
            cardToPlay = null;
        }
        else { cardToApplyAbilityToHolder = cardToPlay; }//so that we can continue working on this card outside of here
        yield return new WaitForSeconds(.2f);
        RequestSetCardCoversActiveStatusServerRpc(false,false,false,false,false,false);
    }
}
