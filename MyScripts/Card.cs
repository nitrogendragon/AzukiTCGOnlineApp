using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Card : NetworkBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString64Bytes>> cardName = new NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString64Bytes>>();
    // private string weaponRuleText = "Weapon cards must be equipped to your leader or entities and go to the discard pile at end of turn";
    private Vector3 RotationOnTapUntappedValue = new Vector3(0, 89.9f, 0);
    [SerializeField]
    private NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString512Bytes>> ability1FlavorText = new NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString512Bytes>>();
    [SerializeField]
    private NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString512Bytes>> ability2FlavorText = new NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString512Bytes>>();
    [SerializeField]
    private NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString32Bytes>> element = new NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString32Bytes>>();
    [SerializeField]
    private NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString32Bytes>> subType1 = new NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString32Bytes>>();
    [SerializeField]
    private NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString32Bytes>> subType2 = new NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString32Bytes>>();
    [SerializeField]
    private NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString32Bytes>> subType3 = new NetworkVariable<ForceNetworkSerializeByMemcpy<FixedString32Bytes>>();
    private Vector3 initialRotationWhenPlayed;
    private Vector3 PositionOnField;
    CardButtonHandler cbh;//reference to our card button handler so we can disable end turn when we need to

    private bool isCard = true;// easy way to let people know this is a card when they click on it
    private NetworkVariable<bool> isPlayer1Card = new NetworkVariable<bool>();// we don't know immediately who this card belongs to
    private NetworkVariable<bool> isSelected = new NetworkVariable<bool>(false);//whether or not the card is currently selected, false by default
    private NetworkVariable<bool> isConstantAbilityApplied = new NetworkVariable<bool>(false);//default to false but this tells us if the cards constant ability(assuming it has one) is applied or activated

    private NetworkVariable<bool> isInDeck = new NetworkVariable<bool>(true);//by default cards are in our deck
    private NetworkVariable<bool> isInHand = new NetworkVariable<bool>(false);//by default cards are not in our hand
    private NetworkVariable<bool> isInDiscard = new NetworkVariable<bool>(false);//by default cards are not in our hand
    private NetworkVariable<bool> isInAlley = new NetworkVariable<bool>(false);//by default cards are not in our hand
    private NetworkVariable<bool> isInGarden = new NetworkVariable<bool>(false);//by default cards are not in our hand
    private NetworkVariable<bool> isBeingChecked = new NetworkVariable<bool>(false);//by default cards are not being checked
    private NetworkVariable<bool> isEquippedWeapon = new NetworkVariable<bool>(false);//by default weapons are not equipped

    private GameObject highlighterObj;// our hightlighter obj
    private GameObject highlighterAbilityActivationObj;// our hightlighter obj
    private GameObject highlighterIsActiveAndCanAttackObj;// our hightlighter obj
    //bools for defining what we are
    private NetworkVariable<bool> isEntity = new NetworkVariable<bool>(); // are we an entity
    private NetworkVariable<bool> isLeader = new NetworkVariable<bool>(); // are we a leader card
    private NetworkVariable<bool> isWeapon = new NetworkVariable<bool>(); // are we a weapon or equipment card
    private NetworkVariable<bool> isSpell = new NetworkVariable<bool>(); //are we a spell card
    private NetworkVariable<bool> isGate = new NetworkVariable<bool>(); //are we a gate card
    //general int stats and modifiers for entities,weapons and spells
    private NetworkVariable<int> totalAttack = new NetworkVariable<int>();//the total atttack including base and modifier 
    private NetworkVariable<int> baseAttack = new NetworkVariable<int>();//base attack straightforward enough
    private NetworkVariable<int> attackModifier = new NetworkVariable<int>();//the modifier to attack so any bonuses or reducers compiled together
    private NetworkVariable<int> constantAttackModifier = new NetworkVariable<int>();//the modifier from constant ability attack modiifiers that doesn't get reset at turn end
    private NetworkVariable<int> weaponAttack = new NetworkVariable<int>();//if we are a weapon then we will have this stat above 0 most likely
    private NetworkVariable<int> weaponAttackBonus = new NetworkVariable<int>();//this is for any bonuses to weaponattack stat that abilities may give it
    private NetworkVariable<int> baseHealth = new NetworkVariable<int>();//this is our entities or leaders base health
    private NetworkVariable<int> healthModifier = new NetworkVariable<int>();//this is for any modifiers to max health tho i dont think they exist in this game
    private NetworkVariable<int> constantHealthModifier = new NetworkVariable<int>();//this is for any constant modifiers to max health tho i dont think they exist in this game
    private NetworkVariable<int> remainingHealth = new NetworkVariable<int>();//this is how much health an entity or leader has left
    private NetworkVariable<int> carapaceAbilityStat = new NetworkVariable<int>();//the amount of dmg reduced when attacked or otw damaged if we have the carapace ability
    private NetworkVariable<int> abilityCostStat = new NetworkVariable<int>();//the cost of an ability that requires us to use ikz resources to activate it
    private NetworkVariable<ulong> idOfCardEquippedTo = new NetworkVariable<ulong>();// the id of the card we are equipped to in the case of this card being a weapon that is equipped
    //cost and gate related power stats
    private NetworkVariable<int> gatePower = new NetworkVariable<int>();//the gate power of the card
    private NetworkVariable<int> ikzCost = new NetworkVariable<int>();//the ikzCost of the card to play it
    private NetworkVariable<bool> isUntapped = new NetworkVariable<bool>(true);//by default we will be untapped
    private NetworkVariable<bool> wasPlayedThisTurn = new NetworkVariable<bool>(true);//by default when a card is played it will have been played this turn
    private NetworkVariable<bool> hasSummoningSickness = new NetworkVariable<bool>(true);// barring abilities, any card played or moved to the garden from the alley will have summoning sickness



    //combat Effects: order flow is attack declaration -> when attacking effect -> defending player response 1. response cards 2. tap blockers to block 3. activate when attacked effects -> combat resolution -> after attacking effects -> finished
    private NetworkVariable<bool> hasWhenAttackedAbility = new NetworkVariable<bool>();//whether we have an ability that activates when the unit is attacked (at the end of the defneding players response window)
    private NetworkVariable<bool> hasResponseAbility = new NetworkVariable<bool>();// whether this card can be activate its ability during the response window(when the opponent declares an attack at the beginning of the defending players response window)
    private NetworkVariable<bool> hasWhenAttackingAbility = new NetworkVariable<bool>();//whether we have an ability that activates when the unit declares an attack
    private NetworkVariable<bool> hasAfterAttackAbility = new NetworkVariable<bool>();// whether we have an ability that activates after the card resolves an attack(at the end of the combat resolution steps)
    //timing focused conditional abilities
    private NetworkVariable<bool> hasMainAbility = new NetworkVariable<bool>();//whether we have an ability usable on MainPhase
    private NetworkVariable<bool> hasOnPlayAbility = new NetworkVariable<bool>();//whether we have an ability that activates onPlay
    private NetworkVariable<bool> hasOnPlayInGardenOnlyAbility = new NetworkVariable<bool>();// whether we have an ability that only works when played in the garden
    private NetworkVariable<bool> hasOnPlayInAlleyOnlyAbility = new NetworkVariable<bool>();// whether we have an ability that only works when played in the alley
    private NetworkVariable<bool> hasStartOfYourTurnAbility = new NetworkVariable<bool>();// whether we have an ability that activates during the start of our turn
    private NetworkVariable<bool> hasEndOfYourTurnAbility = new NetworkVariable<bool>();// whether we have an ability that activates during the end of our turn
    private NetworkVariable<bool> hasOncePerTurnAbility = new NetworkVariable<bool>();//whether we have an ability that activates once per turn
    private NetworkVariable<bool> usedOncePerTurnAbility = new NetworkVariable<bool>(false);//whether we have an ability that activates once per turn, by default we haven't used it
    //timing focused weapon abilities
    private NetworkVariable<bool> hasWhenEquippingAbility = new NetworkVariable<bool>();// whether this equipment card has an ability that activates during the process of equipping
    private NetworkVariable<bool> hasWhenEquippedAbility = new NetworkVariable<bool>();// whether this equipment card has an ability that activates while the card is equipped
    //field specific effects
    private NetworkVariable<bool> hasGardenOnlyAbility = new NetworkVariable<bool>();//whether we have an ability only usable in the garden
    private NetworkVariable<bool> hasAlleyOnlyAbility = new NetworkVariable<bool>();//whether we have an ability only usable in the alley
    private NetworkVariable<bool> hasEntitiesInBothGardensAbility = new NetworkVariable<bool>();//whether we have an ability that checks entities in both gardens for some condition
    //extras I added
    private NetworkVariable<int> leaderCombatArmorStat = new NetworkVariable<int>(0);// whether we have a leader armor ability that works when equipped on a leader
    private NetworkVariable<bool> hasLeaderEquippedAbility = new NetworkVariable<bool>();// whether we have a leader equipped ability that activates when the weapon is equipped on the leader
    private NetworkVariable<bool> hasCardEffectDmgNullifierAbility = new NetworkVariable<bool>();// whether we have an ability that nullifies damage from card effects
    private NetworkVariable<bool> hasTempCardEffectDmgNullifierAbility = new NetworkVariable<bool>();// whether we have an ability that nullifies damage from card effects
    private NetworkVariable<bool> hasAlleyAttackAbility = new NetworkVariable<bool>();// whether we have an ability that lets us attack entities in the alley as well as garden
    private NetworkVariable<bool> hasInPlayCheckAbility = new NetworkVariable<bool>();// whether we have an ability that checks for cards in play to meet conditions for activation 
    private NetworkVariable<bool> hasDiscardCheckAbility = new NetworkVariable<bool>();// whether we have an ability that checks for cards in discard to meet conditions for activation 
    private NetworkVariable<bool> hasElementCheckAbility = new NetworkVariable<bool>();// whether we have an ability that checks for cards with element to meet conditions for activation
    private NetworkVariable<bool> hasEntityEquippedWithWeaponAbility = new NetworkVariable<bool>();// whether we have an ability that checks if the weapon is equipped to an entity rather than a leader to meet conditions for activation
    private NetworkVariable<bool> hasGiveChargeAbility = new NetworkVariable<bool>(); //whether we have an ability that gives target entity or leader? the charge ability
    //tap ability
    private NetworkVariable<bool> hasTapAbility = new NetworkVariable<bool>();//whether we have an ability that can be used by tapping this card
    private NetworkVariable<bool> hasIKZCostAbility = new NetworkVariable<bool>();//whether we have an ability that can be used by paying a cost
    //general inherent or keyword abilities
    private NetworkVariable<bool> hasChargeAbility = new NetworkVariable<bool>();//whether we have an ability that lets us attack on turn we enter
    private NetworkVariable<bool> hasDefenderAbility = new NetworkVariable<bool>();//whether we have the defender ability that lets us block attacks
    private NetworkVariable<bool> hasCarapaceAbility = new NetworkVariable<bool>();//whether we have the carapace ability that reduces dmg taken by the value of the carapace stat(carapace 1 reduces dmg from all sources by 1, so 2 would be 2 and so on)
    private NetworkVariable<bool> hasInfiltrateAbility = new NetworkVariable<bool>();//whether we have the infiltrate ability that lets us ignore cards with blocker when attacking, basically this card can't be blocked
    private NetworkVariable<bool> hasGodModeAbility = new NetworkVariable<bool>();//whether we have the godmode ability that makes it so we cant leave the field from taking damage or card effects
    private NetworkVariable<bool> hasGivesFrozenAbility = new NetworkVariable<bool>();//whether we have the ability to give other units frozen status which means their abilities are disabled, and they cannot attack or be damaged
    private NetworkVariable<bool> hasGivesShockedAbility = new NetworkVariable<bool>();//whether we have the ability to give other units shocked status which means they do not untap during their next untap step
    private NetworkVariable<bool> hasLeaderCombatArmor = new NetworkVariable<bool>();//whether we have the leader armor likely given to us from a weapon which for now just reduces damage taken from combat by 1

    //status effects aka negative conditions
    private NetworkVariable<bool> isFrozen = new NetworkVariable<bool>();//whether we are frozen and abilities are thusly disabled and we cannot attack or be damaged
    private NetworkVariable<bool> isShocked = new NetworkVariable<bool>();//whether we have are shocked and do not untap during the next untap step
    private TextMeshPro attackTMP; // Reference to the attack TextMeshPro component
    private TextMeshPro attackChangeTMP; // Reference to the attack TextMeshPro component
    private TextMeshPro healthTMP; // Reference to the health TextMeshPro component
    private TextMeshPro healthChangeTMP; // Reference to the health change on dmg and heal TextMeshPro component
    private GameObject StatsBackground; // reference to the background for card stats
    private GameObject frozenIcon; // reference to the frozen icon on our card
    private GameObject shockedIcon; // reference to the shocked icon on our card
    private GameObject cardBack; // the quote on quote back side of the card which will just be used as a cover to hide the cards until they are played or revealed
    
    private GameObject dulledCover; // a cover we will use to make cards look dulled when they are tapped

    private void Awake()
    {
        // Find the TextMeshPro components in the child objects
        attackTMP = transform.Find("AttackText").GetComponent<TextMeshPro>();
        attackChangeTMP = transform.Find("AttackChangeText").GetComponent<TextMeshPro>();
        healthTMP = transform.Find("HealthText").GetComponent<TextMeshPro>();
        healthChangeTMP = transform.Find("HealthChangeText").GetComponent<TextMeshPro>();
        shockedIcon = transform.Find("ShockedIcon").gameObject;
        frozenIcon = transform.Find("FrozenIcon").gameObject;
        cardBack = transform.Find("CardBack").gameObject;
        StatsBackground = transform.Find("StatsBackground").gameObject;
        StatsBackground.SetActive(false);
        dulledCover = transform.Find("DulledCover").gameObject;
        dulledCover.SetActive(false);
        attackTMP.text = "";
        healthTMP.text = "";


    }

    private int TryParseStringIntDifferenceAndReturn(string formerValue, string newValue)
    {
         string str1 = formerValue;
        string str2 = newValue;

        if (int.TryParse(str1, out int num1) && int.TryParse(str2, out int num2))
        {
            int difference = num2 - num1;
            Debug.Log("Difference: " + difference);
            return difference;
        }
        else
        {
            Debug.Log("One of the strings is not a valid integer.");
            return 0;
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetInitialRotationReferenceServerRpc()
    {
        initialRotationWhenPlayed = new Vector3(transform.localEulerAngles.x, transform.localEulerAngles.y, transform.localEulerAngles.z);
    }

    [ServerRpc(RequireOwnership = false)]
    public void UpdateStatsTextServerRpc(bool updateHealth, int newHealth, bool updateAttack, int newAttack)
    {
        UpdateStatsTextClientRpc(updateHealth, newHealth, updateAttack, newAttack);
    }

    [ClientRpc]
    private void UpdateStatsTextClientRpc(bool updateHealth, int newHealth, bool updateAttack, int newAttack)
    {
        if (updateAttack)
        {

            UpdateStatChangeTextServerRpc(0, TryParseStringIntDifferenceAndReturn(attackTMP.text, newAttack.ToString()));
            
            attackTMP.text = newAttack.ToString();
        }
        if (updateHealth)
        {
            UpdateStatChangeTextServerRpc(TryParseStringIntDifferenceAndReturn(healthTMP.text, newHealth.ToString()), 0);
            healthTMP.text = newHealth.ToString();
        }
    }
    [ServerRpc(RequireOwnership = false)]
    public void UpdateStatChangeTextServerRpc(int healthChange, int attackChange)
    {
        UpdateStatChangeTextClientRpc(healthChange, attackChange);
    }
    [ClientRpc]
    private void UpdateStatChangeTextClientRpc(int healthChange, int attackChange)
    {
        if (healthChange != 0)
        {
            StartCoroutine(UpdateAndMoveThenNullStatChangeText(healthChangeTMP, healthChange));
        }
        if (attackChange != 0)
        {   
            StartCoroutine(UpdateAndMoveThenNullStatChangeText(attackChangeTMP, attackChange));
        }
    }

    private IEnumerator UpdateAndMoveThenNullStatChangeText(TextMeshPro targetText, int valueChange)
    {
        Vector3 startPosition;
        if (valueChange > 0)
        {
            targetText.text = "+" + valueChange.ToString();

        }
        else { targetText.text = valueChange.ToString(); }
        if (targetText == attackChangeTMP) startPosition = gameObject.transform.position + targetText.transform.right * -.6f;
        else if (targetText = healthChangeTMP) startPosition = gameObject.transform.position + targetText.transform.right * .6f;
        else startPosition = gameObject.transform.position;//just in case
        
        Vector3 endPosition = startPosition;
        if (isPlayer1Card.Value)
        {
            endPosition = startPosition + targetText.transform.up * 2f;
        }
        else if (!isPlayer1Card.Value)
        {
            endPosition = startPosition + new Vector3(0, 0, 1f);
            endPosition = startPosition + targetText.transform.up * 2f;
        }

        Color startColor = targetText.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0); // Fully transparent

        float elapsedTime = 0;
        float duration = 2f;

        while (elapsedTime < duration)
        {
            targetText.gameObject.transform.position = Vector3.Lerp(startPosition, endPosition, elapsedTime / duration);
            targetText.color = Color.Lerp(startColor, endColor, (elapsedTime / duration));
            elapsedTime += Time.deltaTime;
            yield return null;  // Wait for the next frame
        }

        targetText.gameObject.transform.position = endPosition;  // Ensure it ends at the final position
        targetText.text = "";
        yield return new WaitForSeconds(.05f);
        targetText.color = startColor;
        targetText.gameObject.transform.position = startPosition;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetActiveStatusOfCardBackServerRpc( bool canPlayer1SeeBack, bool canPlayer2SeeBack)
    {
        SetActiveStatusOfCardBackClientRpc(canPlayer1SeeBack, canPlayer2SeeBack);
    }

    [ClientRpc]//we are setting per client whether the card back is visible or not so if we pass true then the card back is shown, false card back is not shown. just so we don't get confused here later on
    private void SetActiveStatusOfCardBackClientRpc( bool canPlayer1SeeBack, bool canPlayer2SeeBack)
    {
        if (IsHost && canPlayer1SeeBack)
        {
            cardBack.SetActive(true);
        }
        else if (IsHost && !canPlayer1SeeBack)
        {
            cardBack.SetActive(false);
        }
        if (!IsHost && canPlayer2SeeBack)
        {
            cardBack.SetActive(true);
        }
        else if (!IsHost && !canPlayer2SeeBack)
        {
            cardBack.SetActive(false);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetActiveStatusOfFrozenIconServerRpc(bool newBool)
    {
        SetActiveStatusOfFrozenIconClientRpc(newBool);
    }

    [ClientRpc]
    private void SetActiveStatusOfFrozenIconClientRpc(bool newBool)
    {
        frozenIcon.SetActive(newBool);
        Debug.Log("the card " + cardName + "is now frozen = " + newBool);
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetActiveStatusOfShockedIconServerRpc(bool newBool)
    {
        SetActiveStatusOfShockedIconClientRpc(newBool);
    }

    [ClientRpc]
    private void SetActiveStatusOfShockedIconClientRpc(bool newBool)
    {
        shockedIcon.SetActive(newBool);
        Debug.Log("the card " + cardName + "is now shocked = " + newBool);
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetIdOfCardEquippedToServerRpc(ulong cardId)
    {
        idOfCardEquippedTo.Value = cardId;
    }

    
    public ulong GrabIdOfCardEquippedTo()
    {
        ulong cardId = idOfCardEquippedTo.Value;
        return cardId;
    }



    public void ResetHealthForStartOfTurn()
    {
        SetRemainingHealthServerRpc(baseHealth.Value + healthModifier.Value + constantHealthModifier.Value);
    }

    //subscription setup for our networkvariables onvaluechange functions
    public override void OnNetworkSpawn()
    {
        // Subscribe to value changed events
        isEquippedWeapon.OnValueChanged += OnIsEquippedWeaponValueChanged;
        isInDeck.OnValueChanged += OnIsInDeckValueChanged;
        isInHand.OnValueChanged += OnIsInHandValueChanged;
        isInDiscard.OnValueChanged += OnIsInDiscardValueChanged;
        isInAlley.OnValueChanged += OnIsInAlleyValueChanged;
        isInGarden.OnValueChanged += OnIsInGardenValueChanged;
        // Subscribe to the OnValueChanged event
        isSelected.OnValueChanged += OnIsSelectedChanged;
        remainingHealth.OnValueChanged += OnRemainingHealthValueChanged;
        totalAttack.OnValueChanged += OnTotalAttackValueChanged;
    }
    //handle unsubscribing when despawned
    public override void OnNetworkDespawn()
    {
        // Unsubscribe from value changed events
        isInDeck.OnValueChanged -= OnIsInDeckValueChanged;
        isInHand.OnValueChanged -= OnIsInHandValueChanged;
        isInDiscard.OnValueChanged -= OnIsInDiscardValueChanged;
        isInAlley.OnValueChanged -= OnIsInAlleyValueChanged;
        isInGarden.OnValueChanged -= OnIsInGardenValueChanged;
        isSelected.OnValueChanged -= OnIsSelectedChanged;
        remainingHealth.OnValueChanged -= OnRemainingHealthValueChanged;
        totalAttack.OnValueChanged -= OnTotalAttackValueChanged;
    }




    //OnValueChanged functions for some of our networkvariables
    public void OnRemainingHealthValueChanged(int oldVal, int newVal)
    {
        UpdateStatsTextServerRpc(true, newVal, false, 0);
    }

    public void OnTotalAttackValueChanged(int oldVal, int newVal)
    {
        UpdateStatsTextServerRpc(false, 0, true, newVal);
    }


    public void OnIsEquippedWeaponValueChanged(bool oldVal, bool newVal)
    {
        if (newVal)
        {
            SetIsInHandServerRpc(false);
            SetIsInDeckServerRpc(false);
            SetIsInAlleyServerRpc(false);
            SetIsInGardenServerRpc(false);
            SetIsInDiscardServerRpc(false);
            SetActiveStatusOfCardBackServerRpc(false, false);
        }
    }

    public void OnIsInDeckValueChanged(bool oldVal, bool newVal)
    {
        if (newVal)
        {
            SetIsInHandServerRpc(false);
            SetIsEquippedWeaponServerRpc(false);
            SetIsInAlleyServerRpc(false);
            SetIsInGardenServerRpc(false);
            SetIsInDiscardServerRpc(false);
            SetActiveStatusOfCardBackServerRpc(true, true);
            SetIsShockedServerRpc(false);
            SetIsFrozenServerRpc(false);
            SetIsConstantAbilityAppliedServerRpc(false);
            SetAttackModifierServerRpc(0);
            SetConstantAttackModifierServerRpc(0);
            SetConstantHealthModifierServerRpc(0);
            SetTotalAttackServerRpc(baseAttack.Value);
            SetRemainingHealthServerRpc(baseHealth.Value);
            // SetIsUntappedServerRpc(true);
            // RequestStartRotatingOffFieldServerRpc();
        }
    }

    public void OnIsInHandValueChanged(bool oldVal, bool newVal)
    {
        if (newVal)
        {
            SetIsEquippedWeaponServerRpc(false);
            SetIsInDeckServerRpc(false);
            SetIsInAlleyServerRpc(false);
            SetIsInGardenServerRpc(false);
            // Debug.Log("We should no longer be in the garden");
            SetIsInDiscardServerRpc(false);
            SetIsShockedServerRpc(false);
            SetIsFrozenServerRpc(false);
            SetIsConstantAbilityAppliedServerRpc(false);
            SetConstantAttackModifierServerRpc(0);
            SetConstantHealthModifierServerRpc(0);
            SetAttackModifierServerRpc(0);
            SetTotalAttackServerRpc(baseAttack.Value);
            SetRemainingHealthServerRpc(baseHealth.Value);
            // SetIsUntappedServerRpc(true);
            if (isPlayer1Card.Value == true)
            {
                SetActiveStatusOfCardBackServerRpc(false, true);
            }
            else if (isPlayer1Card.Value == false)
            {
                SetActiveStatusOfCardBackServerRpc(true, false);
            }
            // RequestStartRotatingOffFieldServerRpc();
        }
        else if (isInDeck.Value == false)
        {
            SetActiveStatusOfCardBackServerRpc(false, false);
        }
    }

    public void OnIsInDiscardValueChanged(bool oldVal, bool newVal)
    {
        if (newVal)
        {
            SetIsEquippedWeaponServerRpc(false);
            SetIsInHandServerRpc(false);
            SetIsInDeckServerRpc(false);
            SetIsInAlleyServerRpc(false);
            SetIsInGardenServerRpc(false);
            SetActiveStatusOfCardBackClientRpc(false, false);
            SetIsShockedServerRpc(false);
            SetIsFrozenServerRpc(false);
            SetIsConstantAbilityAppliedServerRpc(false);
            SetAttackModifierServerRpc(0);
            SetConstantAttackModifierServerRpc(0);
            SetConstantHealthModifierServerRpc(0);
            SetTotalAttackServerRpc(baseAttack.Value);
            SetRemainingHealthServerRpc(baseHealth.Value);
            // SetIsUntappedServerRpc(true);
            // RequestStartRotatingOffFieldServerRpc();

        }
    }

    public void OnIsInAlleyValueChanged(bool oldVal, bool newVal)
    {
        if (newVal)
        {
            SetIsInHandServerRpc(false);
            SetIsInDeckServerRpc(false);
            SetIsEquippedWeaponServerRpc(false);
            SetIsInGardenServerRpc(false);
            SetIsInDiscardServerRpc(false);
            SetActiveStatusOfCardBackServerRpc(false, false);
        }
    }

    public void OnIsInGardenValueChanged(bool oldVal, bool newVal)
    {
        if (newVal)
        {
            if (hasChargeAbility.Value) { SetHasSummoningSicknessServerRpc(false); }//hopefully this will be useful?
            SetIsInHandServerRpc(false);
            SetIsInDeckServerRpc(false);
            SetIsInAlleyServerRpc(false);
            SetIsEquippedWeaponServerRpc(false);
            SetIsInDiscardServerRpc(false);
            SetActiveStatusOfCardBackServerRpc(false, false);
            
        }
    }

    public IEnumerator RevealCardForTimePeriod(float duration)
    {
        float timePassed = 0;
        SetActiveStatusOfCardBackServerRpc(false, false);
        RequestStartRotatingOnlyForOpponentServerRpc(true);//rotate so it's easier for opponent to see card
        RequestStartMovingServerRpc(new Vector3(0,20,0), .2f);
        while (timePassed < duration)
        {
            timePassed += .1f;
            yield return new WaitForSeconds(.1f);
        }
        RequestStartRotatingOnlyForOpponentServerRpc(false);//rotate back to normal
        if (isPlayer1Card.Value)
        {
            SetActiveStatusOfCardBackServerRpc(false, true);
        }
        else if (!isPlayer1Card.Value)
        {
            SetActiveStatusOfCardBackServerRpc(true, false);
        }
    }

    public IEnumerator PopUpCardActivatingAbility()
    {
        yield return StartCoroutine(WaitTilStopMoving());
        while(isInHand.Value && isEntity.Value){ yield return new WaitForSeconds(.1f); }//also want to just make sure it successfully got out of the hand
        Vector3 initialPosition = gameObject.transform.position;
        // SetActiveStatusOfCardBackServerRpc(false, false);
        // RequestStartRotatingOnlyForOpponentServerRpc(true);//rotate so it's easier for opponent to see card
        HighLightCardWhenAbilityActivatingServerRpc(true);//activate ability highlight

        RequestStartMovingServerRpc(new Vector3(initialPosition.x,initialPosition.y+2,initialPosition.z), .1f);
        yield return new WaitForSeconds(.5f);
        
        RequestStartMovingServerRpc(initialPosition, .1f);
        HighLightCardWhenAbilityActivatingServerRpc(false);//deactivate ability highlight
    }

    // public IEnumerator AttackMovementAndDamageAnimation(Card attackerScript, Card defenderScript)
    // {
    //     Vector3 initialAttackerPosition = attackerScript.gameObject.transform.position;
    //     Vector3 initialDefenderPosition = defenderScript.gameObject.transform.position;
    //     yield return StartCoroutine(WaitTilStopMoving());//if we are already moving don't update yet
    //     attackerScript.RequestStartMovingServerRpc(new Vector3(0, gameObject.transform.position.y, -1), .3f);

    //     defenderScript.RequestStartMovingServerRpc(new Vector3(0, gameObject.transform.position.y, 1), .3f);
    //     yield return new WaitForSeconds(.4f);
    //     attackerScript.RequestStartMovingServerRpc(new Vector3(0, gameObject.transform.position.y, -.2f), .1f);
    //     defenderScript.RequestStartMovingServerRpc(new Vector3(0, gameObject.transform.position.y, .2f), .1f);
    //     while (attackerScript.gameObject.transform.position != new Vector3(0, attackerScript.gameObject.transform.position.y, -.2f) && attackerScript.gameObject.transform.position != new Vector3(0, attackerScript.gameObject.transform.position.y, .2f))
    //     {
    //         yield return new WaitForEndOfFrame();
    //     }
    //     attackerScript.RequestStartMovingServerRpc(new Vector3(0, gameObject.transform.position.y, -1f), .1f);
    //     defenderScript.RequestStartMovingServerRpc(new Vector3(0, gameObject.transform.position.y, 1f), .1f);
    //     while (attackerScript.gameObject.transform.position != new Vector3(0, attackerScript.gameObject.transform.position.y, -.2f) && attackerScript.gameObject.transform.position != new Vector3(0, attackerScript.gameObject.transform.position.y, .2f))
    //     {
    //         yield return new WaitForEndOfFrame();
    //     }
    //     yield break;
    // }

    public IEnumerator WaitTilStopMoving()
    {
        bool didFirstCheck = false;
        Vector3 lastPosition = new Vector3(100,100,100);//just initializing to something out there
        while (didFirstCheck == false || lastPosition != gameObject.transform.position)//basically don't do anything until the gameObject has stopped moving hopefully
        {
            Debug.Log("old position: " + lastPosition + " new position: " + gameObject.transform.position);
            lastPosition = gameObject.transform.position;//update to new position
            didFirstCheck = true;
            Debug.Log("Waiting for card to stop moving:" + GrabCardName());
            yield return new WaitForSeconds(.3f);
        }
        Debug.Log("We stopped moving: " + GrabCardName());
    }



    [ServerRpc(RequireOwnership = false)]
    public void SetIsEntityServerRpc(bool newVal)
    {
        isEntity.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetIsLeaderServerRpc(bool newVal)
    {
        isLeader.Value = newVal;
        if (newVal)
        {
            SetActiveStatusOfCardBackServerRpc(false, false);
        }
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetIsWeaponServerRpc(bool newVal)
    {
        isWeapon.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetIsSpellServerRpc(bool newVal)
    {
        Debug.Log("we created a spell card");
        isSpell.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetIsGateServerRpc(bool newVal)
    {
        isGate.Value = newVal;
        if (newVal)
        {
            SetActiveStatusOfCardBackServerRpc(false, false);
        }
    }


    [ServerRpc(RequireOwnership = false)]
    public void SetCardNameServerRpc(FixedString64Bytes newName)
    {
        if (newName.Length > FixedString64Bytes.UTF8MaxLengthInBytes)
        {
            Debug.LogWarning("String exceeds FixedString64Bytes maximum length.");
            newName = newName.Substring(0, FixedString64Bytes.UTF8MaxLengthInBytes);
        }

        // Convert the normal string to FixedString64Bytes
        cardName.Value = newName;
        Debug.Log("New Name: " + newName.ToString()); // Log the original newName

    }

    [ServerRpc(RequireOwnership = false)]
    public void SetAbility1FlavorTextServerRpc(FixedString512Bytes abilityText)
    {
        if (abilityText.Length > FixedString512Bytes.UTF8MaxLengthInBytes)
        {
            Debug.LogWarning("String exceeds FixedString512Bytes maximum length.");
            abilityText = abilityText.Substring(0, FixedString512Bytes.UTF8MaxLengthInBytes);
        }

        // Set the ability 1 flavor text
        ability1FlavorText.Value = abilityText;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetAbility2FlavorTextServerRpc(FixedString512Bytes abilityText)
    {
        if (abilityText.Length > FixedString512Bytes.UTF8MaxLengthInBytes)
        {
            Debug.LogWarning("String exceeds FixedString512Bytes maximum length.");
            abilityText = abilityText.Substring(0, FixedString512Bytes.UTF8MaxLengthInBytes);
        }

        // Set the ability 2 flavor text
        ability2FlavorText.Value = abilityText;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetSubType1ServerRpc(FixedString32Bytes subTypeName)
    {
        if (subTypeName.Length > FixedString32Bytes.UTF8MaxLengthInBytes)
        {
            Debug.LogWarning("String exceeds FixedString32Bytes maximum length.");
            subTypeName = subTypeName.Substring(0, FixedString32Bytes.UTF8MaxLengthInBytes);
        }

        // Set the element name
        subType1.Value = subTypeName;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetSubType2ServerRpc(FixedString32Bytes subTypeName)
    {
        if (subTypeName.Length > FixedString32Bytes.UTF8MaxLengthInBytes)
        {
            Debug.LogWarning("String exceeds FixedString32Bytes maximum length.");
            subTypeName = subTypeName.Substring(0, FixedString32Bytes.UTF8MaxLengthInBytes);
        }

        // Set the element name
        subType2.Value = subTypeName;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetSubType3ServerRpc(FixedString32Bytes subTypeName)
    {
        if (subTypeName.Length > FixedString32Bytes.UTF8MaxLengthInBytes)
        {
            Debug.LogWarning("String exceeds FixedString32Bytes maximum length.");
            subTypeName = subTypeName.Substring(0, FixedString32Bytes.UTF8MaxLengthInBytes);
        }

        // Set the element name
        subType3.Value = subTypeName;
    }


    [ServerRpc(RequireOwnership = false)]
    public void SetElementServerRpc(FixedString32Bytes elementName)
    {
        if (elementName.Length > FixedString32Bytes.UTF8MaxLengthInBytes)
        {
            Debug.LogWarning("String exceeds FixedString32Bytes maximum length.");
            elementName = elementName.Substring(0, FixedString32Bytes.UTF8MaxLengthInBytes);
        }

        // Set the element name
        element.Value = elementName;
    }
    

    // NetworkVariable<bool> && Networkvariable<int> functions
    [ServerRpc(RequireOwnership = false)]
    public void SetTotalAttackServerRpc(int newVal)
    {
        totalAttack.Value = newVal;

    }

    [ServerRpc(RequireOwnership = false)]
    public void SetBaseAttackServerRpc(int newVal)
    {
        baseAttack.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetIsUntappedServerRpc(bool newVal)
    {
        isUntapped.Value = newVal;
        SetActiveStatusDulledCoverClientRpc(!newVal);
        if (hasSummoningSickness.Value == false) HighLightCardWhenActiveAndCanAttackClientRpc(newVal ? true : false);//if untapped and we don't have summoning sickeness highlight
        else HighLightCardWhenActiveAndCanAttackClientRpc(false);// otw we are not highlighted
    }
    [ClientRpc]
    private void SetActiveStatusDulledCoverClientRpc(bool isDulling)
    {
        dulledCover.SetActive(isDulling ? true : false);
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasSummoningSicknessServerRpc(bool newVal)
    {
        hasSummoningSickness.Value = newVal;
        if (isUntapped.Value == true) HighLightCardWhenActiveAndCanAttackClientRpc(newVal ? false : true);//if untapped we highlight when card does not have summoning sickness otw we unhighlight
        else HighLightCardWhenActiveAndCanAttackClientRpc(false);// otw we are not highlighted
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetWasPlayedThisTurnServerRpc(bool newVal)
    {
        wasPlayedThisTurn.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetAttackModifierServerRpc(int newVal)
    {
        attackModifier.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetConstantAttackModifierServerRpc(int newVal)
    {
        constantAttackModifier.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetWeaponAttackServerRpc(int newVal)
    {
        weaponAttack.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetWeaponAttackBonusServerRpc(int newVal)
    {
        weaponAttackBonus.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetBaseHealthServerRpc(int newVal)
    {
        baseHealth.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHealthModifierServerRpc(int newVal)
    {
        healthModifier.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetConstantHealthModifierServerRpc(int newVal)
    {
        constantHealthModifier.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetRemainingHealthServerRpc(int newVal)
    {
        remainingHealth.Value = newVal;

    }
    
    [ServerRpc(RequireOwnership = false)]
    public void SetCarapaceAbilityStatServerRpc(int newVal)
    {
        carapaceAbilityStat.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetAbilityCostStatServerRpc(int newVal)
    {
        abilityCostStat.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetGatePowerServerRpc(int newVal)
    {
        gatePower.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetIkzCostServerRpc(int newVal)
    {
        ikzCost.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetIsEquippedWeaponServerRpc(bool newVal)
    {
        isEquippedWeapon.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetIsInDeckServerRpc(bool newVal)
    {
        isInDeck.Value = newVal;
        SetActiveStatusDulledCoverClientRpc(false);// no point being dulled in deck
        if (newVal) HighLightCardWhenActiveAndCanAttackClientRpc(false);//no point being activeattackerhighlighted in the grave
        if(newVal && !IsCardWithPersistentCharge()){ SetHasChargeAbilityServerRpc(false); }//if they don't inherently have charge, make sure they don't keep it assuming they gained it on the field

    }

    [ServerRpc(RequireOwnership = false)]
    public void SetIsInHandServerRpc(bool newVal)
    {
        isInHand.Value = newVal;
        SetActiveStatusDulledCoverClientRpc(false);//no point being dulled in hand
        if(newVal && !IsCardWithPersistentCharge()){ SetHasChargeAbilityServerRpc(false); }//if they don't inherently have charge, make sure they don't keep it assuming they gained it on the field
        // if(newVal)HighLightCardWhenActiveAndCanAttackClientRpc(false);//no point being activeattackerhighlighted in the grave
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetIsInDiscardServerRpc(bool newVal)
    {
        isInDiscard.Value = newVal;
        SetActiveStatusDulledCoverClientRpc(false);//no point being dulled in the grave
        if (newVal) HighLightCardWhenActiveAndCanAttackClientRpc(false);//no point being activeattackerhighlighted in the grave
        if(newVal && !IsCardWithPersistentCharge()){ SetHasChargeAbilityServerRpc(false); }//if they don't inherently have charge, make sure they don't keep it assuming they gained it on the field
    }

    private bool IsCardWithPersistentCharge()
    {
        FixedString64Bytes name = cardName.Value;
        if (PersistentChargeCards.Contains(name.ToString()))
        {
            return true;
        }
        return false;
    }
    List<string> PersistentChargeCards = new List<string>() { "Indra", "Rooftop Hunter", "Scarlett", "Stormcaller Tenkichi", };

    [ServerRpc(RequireOwnership = false)]
    public void SetIsInAlleyServerRpc(bool newVal)
    {
        isInAlley.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetIsInGardenServerRpc(bool newVal)
    {
        isInGarden.Value = newVal;
        if (hasChargeAbility.Value && newVal) { HighLightCardWhenActiveAndCanAttackClientRpc(true); }//highlight when entering garden so we know we can attack
        
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetIsConstantAbilityAppliedServerRpc(bool newBool)
    {
        isConstantAbilityApplied.Value = newBool;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetIsBeingCheckedServerRpc(bool newVal)
    {
        isBeingChecked.Value = newVal;
        if (newVal)
        {
            if (isPlayer1Card.Value)
            {
                SetActiveStatusOfCardBackServerRpc(false, true);
            }
            if (isPlayer1Card.Value == false)
            {
                SetActiveStatusOfCardBackServerRpc(true, false);
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasWhenAttackedAbilityServerRpc(bool newVal)
    {
        hasWhenAttackedAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasResponseAbilityServerRpc(bool newVal)
    {
        hasResponseAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasWhenAttackingAbilityServerRpc(bool newVal)
    {
        hasWhenAttackingAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasAfterAttackAbilityServerRpc(bool newVal)
    {
        hasAfterAttackAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasMainAbilityServerRpc(bool newVal)
    {
        hasMainAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasOnPlayAbilityServerRpc(bool newVal)
    {
        hasOnPlayAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasOnPlayInGardenOnlyAbilityServerRpc(bool newVal)
    {
        hasOnPlayInGardenOnlyAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasEntitiesInBothGardensAbilityServerRpc(bool newVal)
    {
        hasEntitiesInBothGardensAbility.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetHasGiveChargeAbilityServerRpc(bool newVal)
    {
        hasGiveChargeAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasOnPlayInAlleyOnlyAbilityServerRpc(bool newVal)
    {
        hasOnPlayInAlleyOnlyAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasStartOfYourTurnAbilityServerRpc(bool newVal)
    {
        hasStartOfYourTurnAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasEndOfYourTurnAbilityServerRpc(bool newVal)
    {
        hasEndOfYourTurnAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasOncePerTurnAbilityServerRpc(bool newVal)
    {
        hasOncePerTurnAbility.Value = newVal;
    }

     [ServerRpc(RequireOwnership = false)]
    public void SetUsedOncePerTurnAbilityServerRpc(bool newVal)
    {
        usedOncePerTurnAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasWhenEquippingAbilityServerRpc(bool newVal)
    {
        hasWhenEquippingAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasWhenEquippedAbilityServerRpc(bool newVal)
    {
        hasWhenEquippedAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasGardenOnlyAbilityServerRpc(bool newVal)
    {
        hasGardenOnlyAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasAlleyOnlyAbilityServerRpc(bool newVal)
    {
        hasAlleyOnlyAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetLeaderCombatArmorStatServerRpc(int newVal)
    {
        leaderCombatArmorStat.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetHasLeaderEquippedAbilityServerRpc(bool newVal)
    {
        hasLeaderEquippedAbility.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetHasCardEffectDmgNullifierAbilityServerRpc(bool newVal)
    {
        hasCardEffectDmgNullifierAbility.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetHasTempCardEffectDmgNullifierAbilityServerRpc(bool newVal)
    {
        hasTempCardEffectDmgNullifierAbility.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetHasAlleyAttackAbilityServerRpc(bool newVal)
    {
        hasAlleyAttackAbility.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetHasInPlayCheckAbilityServerRpc(bool newVal)
    {
        hasInPlayCheckAbility.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetHasDiscardCheckAbilityServerRpc(bool newVal)
    {
        hasDiscardCheckAbility.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetHasElementCheckAbilityServerRpc(bool newVal)
    {
        hasElementCheckAbility.Value = newVal;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetHasEntityEquippedWithWeaponAbilityServerRpc(bool newVal)
    {
        hasEntityEquippedWithWeaponAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasTapAbilityServerRpc(bool newVal)
    {
        hasTapAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasIKZCostAbilityServerRpc(bool newVal)
    {
        hasIKZCostAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasChargeAbilityServerRpc(bool newVal)
    {
        hasChargeAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasDefenderAbilityServerRpc(bool newVal)
    {
        hasDefenderAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasCarapaceAbilityServerRpc(bool newVal)
    {
        hasCarapaceAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasLeaderCombatArmorServerRpc(bool newVal)
    {
        hasLeaderCombatArmor.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasInfiltrateAbilityServerRpc(bool newVal)
    {
        hasInfiltrateAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasGodModeAbilityServerRpc(bool newVal)
    {
        hasGodModeAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasFrozenAbilityServerRpc(bool newVal)
    {
        hasGivesFrozenAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetHasShockedAbilityServerRpc(bool newVal)
    {
        hasGivesShockedAbility.Value = newVal;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetIsFrozenServerRpc(bool newVal)
    {
        isFrozen.Value = newVal;
        SetActiveStatusOfFrozenIconClientRpc(newVal);
        if(newVal)HighLightCardWhenActiveAndCanAttackClientRpc(false);//we cannot attack when frozen so don't give highlight when we become frozen
    }

    [ServerRpc(RequireOwnership = false)]
    public void SetIsShockedServerRpc(bool newVal)
    {
        isShocked.Value = newVal;
        SetActiveStatusOfShockedIconClientRpc(newVal);
    }
    


    //Grab Functions for normal and networkVariables
    // Normal functions to grab boolean variables
    public bool GrabIsEntity()
    {
        return isEntity.Value;
    }

    public bool GrabIsLeader()
    {
        return isLeader.Value;
    }

    public bool GrabIsWeapon()
    {
        return isWeapon.Value;
    }

    public bool GrabIsSpell()
    {
        return isSpell.Value;
    }

    public bool GrabIsGate()
    {
        return isGate.Value;
    }

    // Normal function to grab card name
    public string GrabCardName()
    {
        FixedString64Bytes nameText = cardName.Value;
        return nameText.ToString();
    }

    public string GrabAbility1FlavorText()
    {
        FixedString512Bytes flavorText = ability1FlavorText.Value;
        return flavorText.ToString();
    }

    public string GrabAbility2FlavorText()
    {
        FixedString512Bytes flavorText = ability2FlavorText.Value;
        return flavorText.ToString();
    }

    public string GrabElement()
    {
        FixedString32Bytes elementText = element.Value;
        return elementText.ToString();
    }

    public string GrabSubType1()
    {
        FixedString32Bytes subTypeText = subType1.Value;
        return subTypeText.ToString();
    }
    public string GrabSubType2()
    {
        FixedString32Bytes subTypeText = subType2.Value;
        return subTypeText.ToString();
    }
    public string GrabSubType3()
    {
        FixedString32Bytes subTypeText = subType3.Value;
        return subTypeText.ToString();
    }

    // NetworkVariable<bool> && NetworkVariable<int> functions
    public int GrabTotalAttack()
    {
        return totalAttack.Value;
    }

    public int GrabBaseAttack()
    {
        return baseAttack.Value;
    }

    public bool GrabIsUntapped()
    {
        return isUntapped.Value;
    }

    public int GrabAttackModifier()
    {
        return attackModifier.Value;
    }

    public int GrabConstantAttackModifier()
    {
        return constantAttackModifier.Value;
    }

    public int GrabWeaponAttack()
    {
        return weaponAttack.Value;
    }

    public int GrabWeaponAttackBonus()
    {
        return weaponAttackBonus.Value;
    }

    public bool GrabWeaponIsEquipped()
    {
        return isEquippedWeapon.Value;
    }

    public int GrabBaseHealth()
    {
        return baseHealth.Value;
    }

    public int GrabHealthModifier()
    {
        return healthModifier.Value;
    }

    public int GrabConstantHealthModifier()
    {
        return constantHealthModifier.Value;
    }

    public int GrabRemainingHealth()
    {
        return remainingHealth.Value;
    }

    public int GrabCarapaceAbilityStat()
    {
        return carapaceAbilityStat.Value;
    }

    public int GrabAbilityCostStat()
    {
        return abilityCostStat.Value;
    }

    public int GrabGatePower()
    {
        return gatePower.Value;
    }

    public int GrabIkzCost()
    {
        return ikzCost.Value;
    }


    public bool GrabHasSummoningSickness()
    {
        return hasSummoningSickness.Value;
    }


    public bool GrabWasPlayedThisTurn()
    {
        return wasPlayedThisTurn.Value;
    }

    public bool GrabIsInDeck()
    {
        return isInDeck.Value;
    }

    public bool GrabIsInHand()
    {
        return isInHand.Value;
    }

    public bool GrabIsInDiscard()
    {
        return isInDiscard.Value;
    }

    public bool GrabIsInAlley()
    {
        return isInAlley.Value;
    }

    public bool GrabIsInGarden()
    {
        return isInGarden.Value;
    }
    public bool GrabIsConstantAbilityApplied()
    {
        return isConstantAbilityApplied.Value;
    }

    public bool GrabIsBeingChecked()
    {
        return isBeingChecked.Value;
    }

    public bool GrabHasWhenAttackedAbility()
    {
        return hasWhenAttackedAbility.Value;
    }

    public bool GrabHasResponseAbility()
    {
        return hasResponseAbility.Value;
    }

    public bool GrabHasWhenAttackingAbility()
    {
        return hasWhenAttackingAbility.Value;
    }

    public bool GrabHasAfterAttackAbility()
    {
        return hasAfterAttackAbility.Value;
    }

    public bool GrabHasMainAbility()
    {
        return hasMainAbility.Value;
    }

    public bool GrabHasOnPlayAbility()
    {
        return hasOnPlayAbility.Value;
    }

    public bool GrabHasOnPlayInGardenOnlyAbility()
    {
        return hasOnPlayInGardenOnlyAbility.Value;
    }

    public bool GrabHasOnPlayInAlleyOnlyAbility()
    {
        return hasOnPlayInAlleyOnlyAbility.Value;
    }

    public bool GrabHasEntitiesInBothGardensAbility()
    {
        return hasEntitiesInBothGardensAbility.Value;
    }

    public bool GrabHasGiveChargeAbility()
    {
        return hasGiveChargeAbility.Value;
    }

    public bool GrabHasStartOfYourTurnAbility()
    {
        return hasStartOfYourTurnAbility.Value;
    }

    public bool GrabHasEndOfYourTurnAbility()
    {
        return hasEndOfYourTurnAbility.Value;
    }

    public bool GrabHasOncePerTurnAbility()
    {
        return hasOncePerTurnAbility.Value;
    }
    public bool GrabUsedOncePerTurnAbility()
    {
        return usedOncePerTurnAbility.Value;
    }

    public bool GrabHasWhenEquippingAbility()
    {
        return hasWhenEquippingAbility.Value;
    }

    public bool GrabHasWhenEquippedAbility()
    {
        return hasWhenEquippedAbility.Value;
    }

    public bool GrabHasGardenOnlyAbility()
    {
        return hasGardenOnlyAbility.Value;
    }

    public bool GrabHasAlleyOnlyAbility()
    {
        return hasAlleyOnlyAbility.Value;
    }

  

    public bool GrabHasLeaderEquippedAbility()
    {
        return hasLeaderEquippedAbility.Value;
    }

    public bool GrabHasCardEffectDmgNullifierAbility()
    {
        return hasCardEffectDmgNullifierAbility.Value;
    }

    public bool GrabHasTempCardEffectDmgNullifierAbility()
    {
        return hasTempCardEffectDmgNullifierAbility.Value;
    }

    public bool GrabHasAlleyAttackAbility()
    {
        return hasAlleyAttackAbility.Value;
    }

    public bool GrabHasInPlayCheckAbility()
    {
        return hasInPlayCheckAbility.Value;
    }

    public bool GrabHasDiscardCheckAbility()
    {
        return hasDiscardCheckAbility.Value;
    }

    public bool GrabHasElementCheckAbility()
    {
        return hasElementCheckAbility.Value;
    }

    public bool GrabHasEntityEquippedWithWeaponAbility()
    {
        return hasEntityEquippedWithWeaponAbility.Value;
    }

    public bool GrabHasTapAbility()
    {
        return hasTapAbility.Value;
    }

    public bool GrabHasIKZCostAbility()
    {
        return hasIKZCostAbility.Value;
    }

    public bool GrabHasChargeAbility()
    {
        return hasChargeAbility.Value;
    }

    public bool GrabHasDefenderAbility()
    {
        return hasDefenderAbility.Value;
    }

    public bool GrabHasCarapaceAbility()
    {
        return hasCarapaceAbility.Value;
    }

    public int GrabLeaderCombatArmorStat()
    {
        return leaderCombatArmorStat.Value;
    }

    public bool GrabHasInfiltrateAbility()
    {
        return hasInfiltrateAbility.Value;
    }

    public bool GrabHasGodModeAbility()
    {
        return hasGodModeAbility.Value;
    }

    public bool GrabHasFrozenAbility()
    {
        return hasGivesFrozenAbility.Value;
    }

    public bool GrabHasShockedAbility()
    {
        return hasGivesShockedAbility.Value;
    }

    public bool GrabIsFrozen()
    {
        return isFrozen.Value;
    }

    public bool GrabIsShocked()
    {
        return isShocked.Value;
    }



    // Update is called once per frame
    // private void Update()
    // {
    //     // Check for clicks on other objects
    //     if (Input.GetMouseButtonDown(0)) // Left mouse button
    //     {

    //         Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
    //         RaycastHit hit;

    //         if (Physics.Raycast(ray, out hit))
    //         {

    //             // Check if the clicked object is not this card
    //             if (hit.collider != null && hit.collider.gameObject != gameObject && hit.collider.gameObject != GameObject.Find("DiscardButton"))// we don't want to deselect when hitting discard
    //             {
    //                 // Deselect this card if it was selected
    //                 if (isSelected.Value)
    //                 {
    //                     SetSelected(false);
    //                 }
    //             }
    //             else { }
    //         }
    //     }
    // }

    private void Start()
    {

        //        Debug.Log("This Card is owned by player1? = " + isPlayer1Card);
        
        highlighterObj = transform.Find("HighlighterObj").gameObject;
        
        highlighterAbilityActivationObj = transform.Find("HighlighterObjAbilityActivation").gameObject;
        highlighterIsActiveAndCanAttackObj = transform.Find("HighLighterIsActiveAndCanAttackObj").gameObject;
        // Debug.Log(highlighterObj);

    }
    [ServerRpc(RequireOwnership = false)]
    public void HighLightCardWhenIsAttackTargetServerRpc(bool newBool)//pass whether we are activating or deactivating
    {
        HighLightAttackTargetCardClientRpc(newBool);
    }
    [ClientRpc]
    private void HighLightAttackTargetCardClientRpc(bool newBool)
    {
        highlighterObj.SetActive(newBool);
    }
    [ServerRpc(RequireOwnership = false)]
    public void HighLightCardWhenAbilityActivatingServerRpc(bool newBool)//pass whether we are activating or deactivating
    {
        HighLightCardWhenAbilityActivatingClientRpc(newBool);
    }
    [ClientRpc]
    private void HighLightCardWhenAbilityActivatingClientRpc(bool newBool)
    {
        highlighterAbilityActivationObj.SetActive(newBool);
    }
    [ServerRpc(RequireOwnership = false)]
    public void HighLightCardWhenActiveAndCanAttackServerRpc(bool newBool)//pass whether we are activating or deactivating
    {
        HighLightCardWhenActiveAndCanAttackClientRpc(newBool);
    }
    [ClientRpc]
    private void HighLightCardWhenActiveAndCanAttackClientRpc(bool newBool)
    {
        if (highlighterIsActiveAndCanAttackObj) { highlighterIsActiveAndCanAttackObj.SetActive(newBool); }
    }

    private void OnIsSelectedChanged(bool oldValue, bool newValue)
    {
        if (newValue == true) { highlighterObj.SetActive(true); }
        else { highlighterObj.SetActive(false); }
    }

    public bool GrabIsCard()
    {
        return isCard;
    }

    public bool GrabIsSelected()
    {
        return isSelected.Value;
    }

    public bool GrabIsPlayer1Card()
    {
        return isPlayer1Card.Value;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetIsPlayer1CardServerRpc(bool setToPlayer1Card)
    {
        isPlayer1Card.Value = setToPlayer1Card;
    }

    [ServerRpc(RequireOwnership = false)]//I want everyone to be able to call this
    private void SetSelectedServerRpc(bool selected)
    {
        Debug.Log("We set the selected value of the card to " + selected + ". Also it is player1scard? = " + isPlayer1Card.Value);
        if (isSelected.Value != selected)
        {
            isSelected.Value = selected; // This will trigger the OnValueChanged event
            //deal with moving up and down while card is in hand
            if (selected && isInHand.Value == true && transform.position.y >= .21f && transform.position.y < .47f) { RequestStartMovingServerRpc(new Vector3(transform.position.x, transform.position.y + .5f, transform.position.z), .05f); }//move up to make more visible
            if (!selected && isInHand.Value == true && transform.position.y >= .47f ) { RequestStartMovingServerRpc(new Vector3(transform.position.x, transform.position.y - .5f, transform.position.z), .05f); }//move down back into normal hand position
        }
    }

    public void SetSelected(bool selected)
    {
        if (IsHost && isPlayer1Card.Value == true)
        {
            SetSelectedServerRpc(selected);
        }
        else if (!IsHost && isPlayer1Card.Value == false)
        {
            Debug.Log("the card clicked was not player1card and we are not the host");
            SetSelectedServerRpc(selected);
        }
    }

    public void EnableSelection(bool enable)
    {
        // Logic to visually indicate selection (e.g., change color)
        isSelected.Value = false;
    }

    private IEnumerator RotateSelfOverTime(Vector3 targetRotation, float duration)
    {
        Vector3 startRotation = gameObject.transform.localEulerAngles; // Get starting rotation
        float elapsedTime = 0f; // Track the elapsed time

        Debug.Log("Starting rotation: " + startRotation);
        Debug.Log("Target rotation: " + targetRotation);

        while (elapsedTime < duration)
        {
            // Calculate the fraction of time completed
            float t = elapsedTime / duration;

            // Interpolate the rotation using Slerp for smoother transitions
            gameObject.transform.localEulerAngles = Vector3.Slerp(startRotation, targetRotation, t);

            // Increment the elapsed time
            elapsedTime += Time.deltaTime;

            // Wait for the next frame
            yield return null;

            // Log the current rotation during the interpolation
            // Debug.Log("Current rotation of " + gameObject.name + " " + gameObject.GetComponent<Card>().GrabCardName() + " : " + gameObject.transform.rotation);
        }

        // Ensure the object ends up at the target rotation
        gameObject.transform.localEulerAngles = targetRotation;
        Debug.Log("Final rotation: " + gameObject.transform.localEulerAngles);
    }

    

    private IEnumerator MoveSelfToPositionOverTime(Vector3 targetPosition, float duration)
    {
        // yield return new WaitForSeconds(.1f);
        Vector3 startPosition = transform.position; // Get the starting position
        float elapsedTime = 0f; // Track the elapsed time

        while (elapsedTime < duration)
        {
            // Calculate the fraction of time completed
            float t = elapsedTime / duration;

            // Interpolate the position
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);

            // Increment the elapsed time
            elapsedTime += Time.deltaTime;

            // Wait for the next frame
            yield return null;
        }

        // Ensure the object ends up at the target position
        transform.position = targetPosition;
    }

    private IEnumerator MoveSelfInArcToPosition(Vector3 targetPosition, float duration)
    {
        Vector3 startPosition = transform.position; // Get the starting position
        float elapsedTime = 0f; // Track the elapsed time
        float arcMultiplier = UnityEngine.Random.Range(0f, .1f);

        while (elapsedTime < duration)
        {
            // Calculate the fraction of time completed
            float t = elapsedTime / duration;

            // Interpolate the position
            Vector3 currentPosition = Vector3.Lerp(startPosition, targetPosition, t);

            // Create an arc effect using a sine wave
            float arcHeight = Mathf.Sin(t * Mathf.PI) * arcMultiplier; // Adjust the multiplier for arc height
            currentPosition.y += arcHeight; // Add the arc height to the current position y x and z
            currentPosition.x += arcHeight;
            currentPosition.z += arcHeight;

            // Update the object's position
            transform.position = currentPosition;

            // Increment the elapsed time
            elapsedTime += Time.deltaTime;

            // Wait for the next frame
            yield return null;
        }

        // Ensure the object ends up at the target position
        transform.position = targetPosition + new Vector3(0, 0.1f, 0);
    }

    public void StartMoving(Vector3 targetPosition, float duration)
    {
        // Debug.Log("One card started moving");
        StartCoroutine(MoveSelfToPositionOverTime(targetPosition, duration));
    }
    [ServerRpc(RequireOwnership = false)]
    public void RequestStartMovingServerRpc(Vector3 targetPosition, float duration)
    {
        MoveClientRpc(targetPosition, duration);
        
    }
    [ClientRpc]
    private void MoveClientRpc(Vector3 targetPosition, float duration)
    {
        if(isSpell.Value)Debug.Log("Target position of spell card is " + targetPosition); 
        StartCoroutine(MoveSelfToPositionOverTime(targetPosition, duration));
    }
    [ServerRpc(RequireOwnership = false)]
    public void RequestStartRotatingOnlyForOpponentServerRpc(bool isFirstRotationForOpponentOnlyRotation)
    {
        RotateClientRpc(isPlayer1Card.Value, true, isFirstRotationForOpponentOnlyRotation);
        
    }

    [ServerRpc(RequireOwnership = false)]
    public void RequestStartRotatingServerRpc()
    {
       
        RotateClientRpc(false, false, false);
        
    }
    [ServerRpc(RequireOwnership = false)]
    public void RequestStartRotatingOffFieldServerRpc()
    {

        RotateInHandToProperAllignmentClientRpc();

    }
    [ClientRpc]
    private void RotateInHandToProperAllignmentClientRpc()
    {
        Vector3 targetRotation = new Vector3();
        if (isPlayer1Card.Value) { targetRotation = new Vector3(0, 180, 0); }
        // else{ targetRotation = new Vector3(0, 0, 0); }
        else
        {
            targetRotation = new Vector3(0, 0, 0);
        }
        StartCoroutine(RotateSelfOverTime(targetRotation, .3f));//regardless of special rotation or not, we rotate the same here
    }
    [ServerRpc(RequireOwnership = false)]
    public void RequestStartRotatingDefenderInCombatServerRpc(bool firstStepRotation)
    {
        Debug.Log("The defender combat rotation function is being called and the defender is player1 = " + GrabIsPlayer1Card());
        if (firstStepRotation) RotateClientRpc(GrabIsPlayer1Card(), false, false);
        else RotateDefenderBackClientRpc();
    }

    [ClientRpc]
    private void RotateDefenderBackClientRpc()
    {
        Vector3 targetRotation;
        if (isPlayer1Card.Value) { targetRotation = new Vector3(0, 180, 0); }
        // else{ targetRotation = new Vector3(0, 0, 0); }
        else
            targetRotation = new Vector3(gameObject.transform.localEulerAngles.x - RotationOnTapUntappedValue.x, gameObject.transform.localEulerAngles.y - RotationOnTapUntappedValue.y, gameObject.transform.localEulerAngles.z - RotationOnTapUntappedValue.z);
        StartCoroutine(RotateSelfOverTime(targetRotation, .3f));//regardless of special rotation or not, we rotate the same here
    }
    

    [ClientRpc]
    private void RotateClientRpc(bool isPlayer1Card, bool onlyRotateForOpponent, bool isFirstRotationForOpponentOnlyRotation)
    {
        //handle rotating when we are revealing cards
        Vector3 targetRotation = new Vector3();
        if (onlyRotateForOpponent && isPlayer1Card != IsHost)//make sure we are not player1 card and host checking or that we are player2card and this is the host checking
        {
            Debug.Log("the card was not the hosts and we were player 1 or we were player 2 and the card was the hosts, card is player1s = " + isPlayer1Card);
            // if (isFirstRotationForOpponentOnlyRotation) targetRotation = new Vector3(gameObject.transform.localEulerAngles.x, gameObject.transform.localEulerAngles.y + RotationOnTapUntappedValue.y*2, gameObject.transform.localEulerAngles.z);
            if (isFirstRotationForOpponentOnlyRotation && isPlayer1Card) targetRotation = new Vector3(0,0,0);
            else if (isFirstRotationForOpponentOnlyRotation && !isPlayer1Card) targetRotation = new Vector3(0,180,0);
            if (!isFirstRotationForOpponentOnlyRotation)
            {
                if (isPlayer1Card) { targetRotation = new Vector3(0, 180, 0); }
                // else{ targetRotation = new Vector3(0, 0, 0); }
                else
                targetRotation = new Vector3(0,0,0);
            }  
            StartCoroutine(RotateSelfOverTime(targetRotation, .3f));//regardless of special rotation or not, we rotate the same here
        }
        else if (onlyRotateForOpponent == false) //normal rotation that applies to both players
        {
            Debug.Log("One card started Rotating");
            if (isUntapped.Value == true) { Debug.Log("we were untapped when we started rotating"); targetRotation = GrabIsPlayer1Card() ? new Vector3(0,270,0) : RotationOnTapUntappedValue; }//we are tapping so we will rotate
            else if (isUntapped.Value == false)
            {
                if (isPlayer1Card) { targetRotation = new Vector3(0, 180, 0); }
                // else{ targetRotation = new Vector3(0, 0, 0); }
                else
                targetRotation = new Vector3(gameObject.transform.localEulerAngles.x - RotationOnTapUntappedValue.x, gameObject.transform.localEulerAngles.y - RotationOnTapUntappedValue.y, gameObject.transform.localEulerAngles.z - RotationOnTapUntappedValue.z);

            }
            StartCoroutine(RotateSelfOverTime(targetRotation, .3f));//regardless of special rotation or not, we rotate the same here
        
        }
    }

    public void StartMovingFancy(Vector3 targetPosition, float duration)
    {
        Debug.Log("The card is starting to move in a fancy arc");
        StartCoroutine(MoveSelfInArcToPosition(targetPosition, duration));
    }

    public void BoostAttackBasedOnWeaponEquipped(GameObject weapon)
    {
        AbilitiesManager tempAbilityManager = GameObject.Find("AbilitiesManager").GetComponent<AbilitiesManager>();
        Debug.Log(tempAbilityManager);
        StartCoroutine( tempAbilityManager.WhenWeaponEquippedChecks(weapon, weapon.GetComponent<Card>().GrabCardName(), weapon.GetComponent<Card>().GrabAbility1FlavorText() + " " + weapon.GetComponent<Card>().GrabAbility2FlavorText(),
        GrabCardName(), GrabIsLeader(), gameObject));
        int currentAttackModifier = attackModifier.Value;
        int AttackModifierChangeValue = weapon.GetComponent<Card>().GrabWeaponAttack();
        int newAttackModifier = currentAttackModifier + AttackModifierChangeValue;
        //do checks for if we should add any bonuses based on the weapons ability conditions here
        SetAttackModifierServerRpc(newAttackModifier);
        SetTotalAttackServerRpc(baseAttack.Value + newAttackModifier + constantAttackModifier.Value);
        Debug.Log("the new attack modifier should is: " + newAttackModifier);
    }

    public void RemoveStatBoostOnWeaponDestroyedOrUnequipped()
    {
        
        if (idOfCardEquippedTo.Value != 100000)
        {
            NetworkObject cardEquippedToNetworkObject = NetworkManager.Singleton.SpawnManager.SpawnedObjects[idOfCardEquippedTo.Value];//setting up our attackCard reference again for combat calcs
            GameObject cardEquippedTo = cardEquippedToNetworkObject.gameObject;
            //check if there were bonuses and then remove the total stat bonus
            //if( some check for whether the weapon bonus stats condition was met)
            int currentAttackModifier = cardEquippedTo.GetComponent<Card>().GrabAttackModifier();
            int baseAttackOfCardEquippedTo = cardEquippedTo.GetComponent<Card>().GrabBaseAttack();
            int weaponsAttack = weaponAttack.Value;
            int WeaponsBonusAttack = weaponAttackBonus.Value;
            SetWeaponAttackBonusServerRpc(0);//reset to zero when unequipped or destroyed
            int newAttackModifier = currentAttackModifier - weaponsAttack - WeaponsBonusAttack;
            cardEquippedTo.GetComponent<Card>().SetAttackModifierServerRpc(newAttackModifier);
            cardEquippedTo.GetComponent<Card>().SetTotalAttackServerRpc(baseAttackOfCardEquippedTo + newAttackModifier + constantAttackModifier.Value);
            SetIsConstantAbilityAppliedServerRpc(false);
        }
        else { Debug.LogError("We don't have a id even tho we should in this situation"); }
    }
}
