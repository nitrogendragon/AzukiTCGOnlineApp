using System.Collections.Generic;
using Unity.VisualScripting;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using System;
using Unity.Mathematics;

public class CardDataManager : MonoBehaviour
{
    private Texture2D[] standardCardTextures; // Array to hold your textures
    private Texture2D[] leaderCardTextures; // Array to hold your textures
    private Texture2D[] gateCardTextures; // Array to hold your textures
    private Texture2D[] iKZCardTextures; // Array to hold your textures

    [SerializeField]
    private GameObject revealDeckSelectButton;
    [SerializeField]
    private GameObject deckSelectPanel;

    private bool useCustomDeck;

    private int[] starterDeckRaizanCardIndexReferences = new int[52];//the 51st item is for leader and 52nd is for gate
    private int[] starterDeckShaoCardIndexReferences = new int[52];//the 51st item is for leader and 52nd is for gate
    private int[] customDeckCardIndexReferences = new int[52];//the 51st item is for leader and 52nd is for gate
    private int[] localPlayersDeckCardIndexReferences = new int[50]; // an int array that holds integers referencing the card indexes of the cards in our deck

    //Below are all the values of the standard cards, gates, and leaders we need to be aware of for setting up the cards not including art which is handled differently
    private int[] standardCardsIKZValues = new int[] {
2,
1,
2,
0,
3,
2,
1,
3,
1,
1,
5,
2,
3,
4,
4,
1,
2,
1,
3,
2,
4,
1,
6,
4,
5,
3,
2,
3,
7,
1,
5,
2,
1,
1,
1,
2,
4,

5,
3,
3,
2,
6,
3,
2,
4,
3,
1,
1,
3,
1,
1,
3,
4,
1,
2,
5,
1,
6,
4,
5,
3,
1,
4,
3,
2,
3,
6,
1,
3,
3,
3,
5,
3,
2,
6,
2,
4,
2,
1,
8,
2,
4,
2,
8,
3,
2,
1,
5,
1,
5,
1,
1,
8,
5,
4,
8, };
    //this array is for all the equipment cards atk bonus values
    private int[] standardCardsWeaponAttackPlusValues = new int[] {
0,
0,
0,
0,
0,
0,
0,
0,
1,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
4,

0,
0,
0,
0,
0,
0,
0,
0,
2,
0,
1,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
3,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0,
1,
0,
3,
2,
0,
0,
0,
0,
0,
0,
0,
0,
0,
0, };
    private int[] standardCardsHealthValues = new int[] {
2,
1,
1,
-1,
2,
2,
1,
2,
-1,
1,
3,
1,
2,
2,
3,
-1,
-1,
1,
2,
-1,
3,
1,
3,
-1,
-1,
3,
1,
2,
5,
1,
3,
1,
1,
1,
-1,
-1,

-1,
2,
1,
2,
1,
4,
2,
1,
3,
-1,
-1,
-1,
2,
-1,
1,
2,
2,
1,
2,
4,
1,
4,
-1,
3,
1,
1,
3,
-1,
1,
1,
3,
2,
-1,
2,
1,
2,
3,
1,
-1,
2,
2,
2,
-1,
7,
2,
3,
-1,
7,
-1,
-1,
-1,
-1,
-1,
3,
1,
-1,
7,
4,
2,
7, };
    private int[] standardCardsAttackValues = new int[] {
1,
1,
1,
-1,
1,
1,
1,
2,
-1,
1,
1,
2,
2,
2,
1,
-1,
-1,
1,
2,
-1,
3,
1,
3,
-1,
-1,
1,
0,
1,
4,
1,
3,
1,
1,
1,
-1,
-1,

-1,
3,
2,
1,
1,
4,
1,
1,
0,
-1,
-1,
-1,
1,
-1,
1,
1,
2,
1,
1,
3,
1,
4,
-1,
3,
2,
0,
2,
-1,
1,
2,
4,
1,
-1,
2,
2,
3,
1,
2,
-1,
1,
2,
1,
-1,
7,
1,
3,
-1,
7,
-1,
-1,
-1,
-1,
-1,
3,
1,
-1,
7,
2,
2,
7, };
    private int[] standardCardsGatePowerValues = new int[] {
0,
0,
2,
-1,
1,
0,
0,
1,
-1,
1,
2,
1,
0,
1,
2,
-1,
-1,
1,
1,
-1,
1,
1,
2,
-1,
-1,
1,
1,
1,
3,
1,
1,
1,
1,
1,
-1,
-1,

-1,
3,
1,
1,
0,
3,
2,
1,
0,
-1,
-1,
-1,
1,
-1,
1,
1,
2,
0,
1,
2,
1,
1,
-1,
2,
2,
0,
0,
-1,
0,
1,
4,
0,
-1,
1,
1,
2,
1,
0,
-1,
1,
2,
1,
-1,
2,
1,
0,
-1,
2,
-1,
-1,
-1,
-1,
-1,
2,
1,
-1,
2,
2,
2,
2, };
    private string[] standardCardsNameValues = new string[] {
"Alley Guy", //0
"Alley Thug", //1
"Alpine Prowler",//2
"Aquatic Veil",
"Aya",
"Benzai the Merchant",//5
"Black Jade Courier",
"Black Jade Crewleader",
"Black Jade Dagger",
"Black Jade Recruit",
"Black Jade Vault Master",//10
"Black Jade Warlord",
"Bubblemancer",
"Caravan Guard",
"Chillax",
"Chilling Water",//15
"Commune with Water",
"Crate Rate Kurobo",
"Denmu",
"Earth Orb",
"Ed",//20
"Elder Hoshin",
"Enzo",
"Fire Orb",
"Fire Storm",
"Firebrand Renji",//25
"Foamback Crab",
"Fumiko",
"Geodust Smuggler",
"Glass Blower, Hokuto",
"Gou the Iron Judge",//30
"Gus",
"Hayabusa Itto",
"Hayabusa Saburo",
"Healing Flutter",
"Hook Sword Strike",//35
"Ikazuchi",

"Indra",
"Jay",
"JD",
"Johnny",//40
"Kaiya Mizumi",
"Kale",
"Kira",
"Lighthouse Keeper",
"Lightning Kanabō",//45
"Lightning Orb",
"Lightning Shuriken",
"Lone Journeyman",
"Lotus of Paradise",
"Lounge Siren, Saeko",//50
"Maho",
"Mastersmith Yamada",
"Mina the Geomancer",
"Mirage Frog",
"Mizuki",//55
"Mizuto",
"Mo",
"Monk Staff of Warding",
"Moonlit Crane",
"Pekiro",//60
"Penny",
"Piko",
"Power of Friendship",
"Raimaru the Stolen",
"Rainy Day Assassin",//65
"Raizan",
"Rei",
"Rippling Recall",
"Riven Flashborne",
"Rooftop Hunter",//70
"Scarlett",
"Selis of the Shore",
"Serene Fist, Misaki",
"Shao's Perseverance",
"Shiko the Priestess",//75
"Shroom Tender",
"Silver Current, Haruhi",
"Sleight of Hand",
"Soryu no Rin",
"Spice",//80
"Stormcaller Tenkichi",
"Stormglass Daggers",
"Teb Fea",
"Tenraku",
"Tenshin",//85
"The Red Bean",
"Thunderclap",
"Tidal Insight",
"Trade Guild Cavalry",
"Treetop Scout",//90
"Water Orb",
"Wu Cha",
"Yojin",
"Young Shao",
"Zero", };//95
    private string[] standardCardsAbilityType1Values = new string[] {
"On Play",
"When Attacking",
"Alley Only Ability",
"Response",
"On Play",
"On Play",
"On Play",
"EntityEquippedWithWeapon",
"When Equipping",
"On Play",
"Defender",
"After Attacking",
"Garden Only Ability",
"On Play",
"Defender",
"Main",
"Response",
"On Play",
"When Attacked",
"Response",
"No Ability",
"On Play",
"On Play in Garden Only",
"Main",
"Main",
"Once/Turn",
"Defender",
"On Play",
"Garden Only Ability",
"On Play",
"On Play",
"When Attacked",
"On Play",
"On Play",
"Main",
"Main",
"When Attacking",

"Charge",
"ElementCheck",
"ElementCheck",
"On Play",
"On Play",
"Carapace 1",
"Alley Only Ability",
"Defender",
"GivesShocked",
"Response",
"When Attacking",
"Defender",
"Response",
"Garden Only Ability",
"Garden Only Ability",
"DiscardCheck",
"Garden Only Ability",
"On Play",
"On Play",
"On Play",
"On Play",
"LeaderCombatArmor",
"Response",
"Once/Turn",
"Defender",
"When Equipped",
"Main",
"Defender",
"On Play",
"InPlayCheck",
"No Ability",
"Main",
"AlleyAttack",
"Charge",
"Charge",
"Garden Only Ability",
"CardEffectDmgNullifier",
"Main",
"Once/Turn",
"On Play",
"Once/Turn",
"Main",
"On Play",
"Once/Turn",
"Charge",
"LeaderEquipped Check",
"Godmode",
"DiscardCheck",
"When Equipping",
"Main",
"Main",
"Main",
"When Attacking",
"On Play",
"Response",
"Garden Only Ability",
"EntitiesInBothGardenCheck",
"EntitiesInBothGardenCheck",
"Garden Only Ability", };
    private string[] standardCardsAbilityType2Values = new string[] {
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"When Attacked",
"No Ability",
"No Ability",
"No Ability",
"When Attacked",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"CardEffectDmgNullifier",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",

"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"CardEffectDmgNullifier",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"Start of Your Turn",
"End of Your Turn",
"No Ability",
"Start of Your Turn",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"Once/Turn",
"No Ability",
"No Ability",
"No Ability",
"Response",
"Response",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"Garden Only Ability",
"When Attacking",
"No Ability",
"No Ability",
"No Ability",
"When Attacking",
"No Ability",
"When Attacking",
"No Ability",
"No Ability",
"No Ability",
"AlleyAttack",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability",
"No Ability", };
    private string[] standardCardsAbility1Values = new string[] {
"(Activates when played) You may discard 1: Draw 1.",
"(Activates after you declare attack target) This card gets +1 attack until the end of the turn.",
"(Can only be activated while this card is in the alley) You may sacrifice this card: Draw 3 and discard 2.",
"(Can be activated in response to your opponent's attack during the beginning of the defending player's response phase) Discard 2: Reduce a leader's or an entity's attack by 3 until the end of the turn.",
"(Activates when played) You may return an entity with a cost of 2 or more in your Garden to your hand: Return up to 1 entity with a cost of 2 or less in your opponent's Garden to its owner's hand.",
"(Activates when played) Draw 1.",
"(Activates when played) Look at the top 5 cards of your deck, reveal up to 1 Black Jade card other than Black Jade Courier and add it to your hand, then bottom deck the rest in any order.",
"When equipped with a Weapon card, this card has +1 attack.",
"(Activates during the step of equipping the weapon) You may deal 1 damage to your leader: This card gives an additional +1 attack.",
"(Activates when played) You may discard a Weapon card: Look at the top 5 cards of your deck, reveal up to 1 Weapon card and add it to your hand, then bottom deck the rest in any order.",
"Can be used as a blocker to redirect attacks towards itself.",
"(Activates during the end of damage resolution step) You may sacrifice this card: Give a leader or an entity in your Garden +2 attack until the end of the turn.",
"(Can only be activated while this card is in the Garden) You may sacrifice this card: Choose an entity in your Garden; it cannot take damage from card effects until the start of your next turn.",
"(Activates when played) Deal up to 1 damage to an entity in your opponent's Garden.",
"Can be used as a blocker to redirect attacks towards itself.",
"(Usable during your main phase) Choose an entity with a cost of 2 or less in your opponent's Garden; until the start of your next turn, it is Frozen.",
"(Can be activated in response to opponent attack at beginning of defending player's response step) Return an entity with a cost of 3 or less in any Garden to its owner's hand.",
"(Activates when played) Put 3 cards from the top of your deck into your discard pile. If you have no Weapon cards in your discard pile when you activate this ability, put 5 cards instead.",
"(Activates when the card is being attacked, at the end of the defending player's response window) The attacking leader or entity becomes shocked.",
"(Can be activated in response to opponent attack at beginning of defending player's response step) Deal up to 1 damage to a leader or an entity in your opponent's Garden and reduce that card's attack by 1 until the end of the turn.",
"No Ability.",
"(Activates when played) Look at the top 5 cards of your deck, reveal up to 1 Steelborn card and add it to your hand, then bottom deck the rest in any order.",
"(Can only be activated when played in the garden) Deal up to 3 damage to a leader or an entity in any Garden.",
"(Usable during your main phase) Deal up to 5 damage to a leader or an entity in any Garden.",
"(Can be activated during your main phase) Deal 2 damage to all leaders and entities in each player's Garden.",
"When this card takes damage from 3 different damage sources in 1 turn, deal up to 3 damage to a leader or entity in any Garden.",
"Can be used as a blocker to redirect attacks towards itself.",
"(Activates when played) You may return an entity in your Garden to your hand: Play an entity with a cost of ❷ or less from your hand.",
"As long as this card is in play, all other entities in your Garden have +1 health.",
"(Activates when played) Look at the top 5 cards of your deck, reveal up to 1 Scorchweaver card and add it to your hand, then bottom deck the rest in any order.",
"(Activates when played) Your opponent chooses 1— • Sacrifice an entity in their Garden. • Discard 2.",
"(Activates when the card is being attacked, at the end of the defending player's response window) You may return this card to your hand.",
"(Activates when played) Look at the top 5 cards of your deck, reveal up to 1 Watercrafting card and add it to your hand, then bottom deck the rest in any order.",
"(Activates when played) If you played 2 other entities this turn, draw 1.",
"(Usable during your main phase) Heal 2 to your leader.",
"(Usable during your main phase) Deal up to 1 damage to an entity in any Garden and up to 1 damage to a leader.",
"(Activates after you declare attack target) If equipped to a Raizan card, deal 1 damage to all entities in your opponent's Garden.",

"(Can attack the turn it enters the Garden.)",
"(Checks elements of cards) If you only have NeutralElementIcon entities in your Garden, this card has +2 health.",
"(Checks elements of cards) If you only have NeutralElementIcon entities in your Garden, this card has +2 attack.",
"(Activates when played) Give an entity in your Garden +1 attack until the end of the turn.",
"(Activates when played) You may discard up to 4 cards: Draw that many cards.",
"Reduces Damage from all sources by 1.",
"(Usable only while this card is in the Alley) When an entity in your Garden is attacked, you may swap that entity and this card, then make this card the new attack target.",
"Can be used as a blocker to redirect attacks towards itself.",
"Leaders or entities equipped with this card apply Shocked to cards they deal damage to.",
"(Can be activated in response to opponent attack at beginning of defending player's response step) Deal up to 1 damage to an entity in your opponent's Garden and up to 1 damage to another entity in your opponent's Garden.",
"(Activates after you declare attack target) Put the top card of your deck into your discard pile.",
"(Can be used as a blocker to redirect attacks towards itself)",
"(Can be activated in response to opponent attack at beginning of defending player's response step) Untap up to 2 IKZ.",
"(Ability only activates while in the Garden)",
"(Ability only activates while in the Garden)",
"(Checks discard for condition) If there are 6 or more Weapon cards in your discard pile this card has +2 attack",
"(Only activates while card is in the Garden) When this card enters the Garden, tap it. This entity never untaps.",
"(Activates when played) You may discard 1: Return an entity with a cost of ❷ or less in any Garden to its owner's hand.",
"(Activates when played) Look at the top 3 cards of your deck, reveal up to 1 WaterElementIcon type card with a cost of 2 or less and add it to your hand, then bottom deck the rest in any order. You may play the card in the Alley if it is an entity card.",
"(Activates when played) Look at the top 5 cards of your deck, reveal up to 1 Driftward card and add it to your hand, then bottom deck the rest in any order.",
"(Activates when played) If your leader is— • WaterElementIcon: untap 1 IKZ. • EarthElementIcon: heal 2 to your leader. • LightningElementIcon: gain Charge. • FireElementIcon: deal 2 damage to target leader.",
"Leaders equipped with this card take 1 less damage from combat.",
"(Can be activated in response to opponent attack at beginning of defending player's response step)",
"(Usable once per turn) If this card would take damage from an ability or spell, you may redirect that damage to another entity in any Garden. If this card would take damage from an ability or spell, you may redirect that damage to another entity in any Garden.",
"Can be used as a blocker to redirect attacks towards itself.",
"Gain Charge.",
"(Usable during your main phase) Give 2 entities in your Garden each +1 attack until the end of the turn.",
"Can be used as a blocker to redirect attacks towards itself.",
"(Activates when played) You may sacrifice this card: Destroy an entity with a cost of ❸ or less in your opponent's Garden.",
"As long as this card is in play, the card Ikazuchi has +5 attack instead of +4.",
"No Ability.",
"(Usable during your main phase) Return an entity with a cost of 2 or less in your Garden to your hand: Return up to 1 entity with a cost of 4 or less in your opponent's Garden to its owner's hand.",
"This card can attack entities in your opponent's Alley.",
"(Can attack the turn it enters the Garden).",
"(Can attack the turn it enters the Garden).",
"When an entity is returned to its owner's hand, you may TapIcon this card, then draw 1. (This ability is not affected by Cooldown).",
"This card cannot take damage from card effects.",
"(Usable during your main phase) If your leader is Shao, return all entities with a cost of 4 or less in your opponent's Garden to their owner's hand.",
"(Usable once per turn).",
"(Activates on play) Heal 2 to your leader.",
"(Usable once per turn).",
"(Usable during your main phase) Draw 2, then discard 2.",
"(Activates when played) You must discard your hand: Return all other entities in each player's Garden to their owner's hands.",
"(Usable once per turn) If this card takes damage, it gets +1 attack until the end of the turn.",
"(Can attack the turn it enters the Garden).",
"When equipped to a leader, the leader can attack entities in your opponent's Alley.",
"(Cannot leave the field by taking damage or by card effects).",
"If you have 15 or more cards in your discard pile, this card gives an additional +1 attack.",
"(Activates during the step of equipping the weapon) Deal up to 1 damage to a leader.",
"(Can be activated during your main phase) Give an entity with a cost of 4 or less Charge.",
"(Can be activated during your main phase) Deal 3 damage, 2 damage, and 1 damage to 3 different entities in your opponent's Garden.",
"(Can be activated during your main phase) Look at the top 3 cards of your deck, reveal up to 1 WaterElementIcon card and add it to your hand, then put the rest on the top or bottom of your deck in any order.",
"(Activates after you declare attack target) Give another entity in your Garden +2 attack until the end of your turn.",
"(Activates when played) Look at the top 5 cards of your deck, reveal up to 1 Obsidian card and add it to your hand, then bottom deck the rest in any order.",
"(Can be activated in response to opponent attack at beginning of defending player's response step) Discard 1: Reduce a leader's or an entity's attack by 2 until the end of the turn.",
"(Usable only while card is in the Garden) 1 IKZ: Equip up to 2 Weapon cards with a cost of 2 or less from your discard pile to this card.",
"If the number of entities in your Garden is less than the number of entities in your opponent's Garden, this card has Defender.",
"If the number of entities in your Garden is 2 or more than the number of entities in your opponent's Garden, this card has +1 attack and +1 health.",
"(Activates when entering Garden and thus is in Garden) When this card enters the Garden, deal 2 damage to all entities in each player's Garden.",
    };
private string[] standardCardsAbility2Values = new string[] {
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
"(When attacked, activates at the end of the defending players response window) Deal up to 1 damage to a leader.",
" ",
" ",
" ",
"(When attacked, activates at the end of the defending players response window) You may give another entity in your Garden +1 health until the end of the turn.",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
"This card cannot take damage from card effects.",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",

" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
"This card cannot take damage from card effects.",
" ",
" ",
" ",
" ",
" ",
"(Activates at the start of your turn) You must deal 1 damage to a target entity in your Garden and a target entity in your opponent's Garden.",
"(Activates at the end of your turn) If you have 2 or less cards in your hand, draw 1.",
" ",
"(Activates at the start of your turn) Deal up to 1 damage to a leader.",
" ",
" ",
" ",
" ",
" ",
"(only activatable once per turn) You may discard 1: Reduce a leader's or an entity's attack by 1 until the end of the turn.",
" ",
" ",
" ",
"(Usable when attacked, during the defending players start of response window phase) Give 2 entities in your Garden each +1 health until the end of the turn.",
"(Usable when attacked, during the defending players start of response window phase) This card can be played as a Response",
" ",
" ",
" ",
" ",
" ",
"(Activates only when the card is in the Garden) If this card is untapped at the end of your turn, sacrifice it.",
"(Activatable after the attacking player declares the attack target) You may give this card Infiltrate and +1 attack. If you do, you must sacrifice this card at the end of the turn.",
" ",
" ",
" ",
"(Activatable after the attacking player declares the attack target) Heal 1 to your leader.",
" ",
"(Activatable after the attacking player declares the attack target) Deal up to 1 damage to a leader or and entity in your opponent's Garden.",
" ",
" ",
" ",
"This card can attack entities in your opponent's Alley.",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
" ",
};
    private string[] standardCardsTypeValues = new string[] { "Entity",
"Entity",
"Entity",
"Spell",
"Entity",
"Entity",
"Entity",
"Entity",
"Weapon",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Spell",
"Spell",
"Entity",
"Entity",
"Spell",
"Entity",
"Entity",
"Entity",
"Spell",
"Spell",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Spell",
"Spell",
"Weapon",

"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Weapon",
"Spell",
"Weapon",
"Entity",
"Spell",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Weapon",
"Entity",
"Entity",
"Entity",
"Entity",
"Spell",
"Entity",
"Entity",
"Entity",
"Entity",
"Spell",
"Entity",
"Entity",
"Entity",
"Entity",
"Entity",
"Spell",
"Entity",
"Entity",
"Entity",
"Spell",
"Entity",
"Entity",
"Entity",
"Weapon",
"Entity",
"Weapon",
"Weapon",
"Spell",
"Spell",
"Spell",
"Entity",
"Entity",
"Spell",
"Entity",
"Entity",
"Entity",
"Entity",
 };
    private string[] standardCardsSubType1Values = new string[] {
"Dawnling",
"Dawnling",
"Bandit",
"Aquashield",
"Watercrafting",
"Frog",
"Black Jade",
"Black Jade",
"Black Jade",
"Black Jade",
"Tiger",
"Black Jade",
"Driftward",
"Samurai",
"Sloth",
"Subzero",
"Watercrafting",
"Black Jade",
"Bat",
"Earthfury",
"BEANZ",
"Monk",
"Chef",
"Scorchweaver",
"Scorchweaver",
"Pyreskin",
"Crab",
"Watercrafting",
"Obsidian",
"Firemancer",
"Fatedealer",
"BEANZ",
"Elder",
"Sushi Chef",
"BEANZ",
"Steelborn",
"Raizan",

"Monk",
"BEANZ",
"Dawnling",
"BEANZ",
"Wavecaller",
"Obsidian",
"Voltguard",
"Elder",
"Shockcoil",
"Stormcaller",
"Shuriken",
"Earthwarden",
"Watercrafting",
"Scorchweaver",
"Wavecaller",
"Steelborn",
"Earthfury",
"Frog",
"Wavecaller",
"Wavecaller",
"Dawnling",
"Staff",
"Bird",
"Red Panda",
"BEANZ",
"Cat",
"BEANZ",
"Cat",
"Assassin",
"Raizan",
"Dawnling",
"Watercrafting",
"Riftwalk",
"Steelborn",
"Blazerker",
"Wavecaller",
"Driftward",
"Watercrafting",
"Earthwarden",
"BEANZ",
"Elder",
"Trickster",
"Wavecaller",
"Red Panda",
"Riftwalk",
"Riftwalk",
"Obsidian",
"Sword",
"Sword",
"Legendary Bean",
"Stormcaller",
"Sirencall",
"Samurai",
"Scout",
"Driftward",
"Steelborn",
"Earthwarden",
"Shao",
"Scorchweaver",
 };
    private string[] standardCardsSubType2Values = new string[] {
"Alley Dweller",
"Alley Dweller",
"-",
"-",
"Water Painter",
"Wavecaller",
"Strider",
"Steelborn",
"Dagger",
"Dawnling",
"Black Jade",
"Blazerker",
"-",
"Steelborn",
"Earthwarden",
"-",
"-",
"-",
"Shockcoil",
"Orb",
"-",
"Stormcaller",
"Scorchweaver",
"Orb",
"-",
"-",
"Rippleborn",
"Water Painter",
"-",
"-",
"-",
"Trickster",
"Sushi Chef",
"-",
"-",
"-",
"Sword",

"Steelborn",
"-",
"JD",
"Invigorate",
"-",
"-",
"-",
"Driftward",
"-",
"Orb",
"Shadowfang",
"-",
"Lotus",
"-",
"-",
"-",
"-",
"Watercrafting",
"-",
"-",
"Fox Fire",
"-",
"Driftward",
"Pyreskin",
"-",
"Steelborn",
"JD",
"Statue",
"-",
"Steelborn",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"Shao",
"-",
"Earthwarden",
"Monk",
"-",
"Watercrating",
"Chef",
"Stormcaller",
"Dagger",
"-",
"-",
"-",
"-",
"-",
"-",
"Invigorate",
"-",
"Orb",
"Fox Fire",
"-",
"Dawnling",
"Black Jade",
};
    private string[] standardCardsSubType3Values = new string[] {
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"Voltguard",
"Invigorate",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"Driftward",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",

"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"Rippleborn",
"-",
"-",
"-",
"-",
"Rippleborn",
"-",
"-",
"-",
"-",
"Voltguard",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"Pyreskin",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
"-",
};
    private string[] standardCardsElementValues = new string[] {
"Neutral",
"Neutral",
"Lightning",
"Water",
"Water",
"Water",
"Neutral",
"Lightning",
"Neutral",
"Neutral",
"Lightning",
"Fire",
"Water",
"Neutral",
"Earth",
"Water",
"Water",
"Lightning",
"Lightning",
"Earth",
"Neutral",
"Lightning",
"Fire",
"Fire",
"Fire",
"Fire",
"Water",
"Water",
"Earth",
"Fire",
"Neutral",
"Neutral",
"Water",
"Water",
"Neutral",
"Neutral",
"Lightning",

"Lightning",
"Neutral",
"Neutral",
"Neutral",
"Water",
"Earth",
"Lightning",
"Water",
"Lightning",
"Lightning",
"Lightning",
"Earth",
"Water",
"Fire",
"Water",
"Lightning",
"Earth",
"Water",
"Water",
"Water",
"Neutral",
"Neutral",
"Water",
"Fire",
"Neutral",
"Lightning",
"Neutral",
"Lightning",
"Neutral",
"Lightning",
"Neutral",
"Water",
"Lightning",
"Neutral",
"Fire",
"Water",
"Water",
"Water",
"Earth",
"Earth",
"Lightning",
"Neutral",
"Water",
"Fire",
"Lightning",
"Lightning",
"Earth",
"Neutral",
"Neutral",
"Neutral",
"Lightning",
"Water",
"Neutral",
"Earth",
"Water",
"Lightning",
"Earth",
"Neutral",
"Fire",
};

    private string[] gateCardsElementValues = new string[] { "Water", "Lightning" };
    private string[] gateCardsNameValues = new string[] { "Hydromancy Gate", "Surge Gate" };
    private string[] gateCardsAbilityType1Values = new string[] { "N/A", "N/A" };
    private string[] gateCardsAbilityType2Values = new string[] { "-", "-" };
    private string[] gateCardsAbility1Values = new string[] { "Portal an untapped entity from the Alley into the Garden, then you may untap IKZ up to the GatePowerIcon of the portaled card.", "Portal an untapped entity from the Alley into the Garden then you may play from your discard pile a Weapon card with a cost equal to or less than the GatePowerIcon of the portaled entity." };
    private string[] gateCardsAbility2Values = new string[] { "-", "-" };
    private string[] leaderCardsElementValues = new string[] { "Lightning", "Lightning", "Water", "Water" };
    private string[] leaderCardsNameValues = new string[] { "Raizan-Leader", "Raizan-Leader-Full", "Shao-Leader", "Shao-Leader-Full" };
    private string[] leaderCardsAbilityType1Values = new string[] { "Once/Turn", "Once/Turn", "Once/Turn", "Once/Turn" };
    private string[] leaderCardsAbilityType2Values = new string[] { "Charge", "Charge", "-", "-" };
    private string[] leaderCardsAbility1Values = new string[] { "-", "-", "1 IKZ: Reduce a leader's or an entity's attack by 1 until the end of the turn.", "1 IKZ: Reduce a leader's or an entity's attack by 1 until the end of the turn." };
    private string[] leaderCardsAbility2Values = new string[] { "1 IKZ: Give an entity equipped with a Weapon card Charge", "1 IKZ: Give an entity equipped with a Weapon card Charge", "-", "-" };
    private int localPlayersLeaderCardIndexReference; // see above for gist but it's a reference to the index of the Leader Card the player is using
    private int localPlayersGateCardIndexReference; // see above for gist but it's a reference to the index of the Gate Card the player is using

    void Start()
    {
        SetUpDeckIndexReferences(true, true, false);
        LoadAllCardTexturesIntoArrays();
    }

    public int GrabStandardCardsIKZValues(int index)
    {
        return standardCardsIKZValues[index];
    }
    
    public int GrabStandardCardsWeaponAttackPlusValues(int index)
    {
        return standardCardsWeaponAttackPlusValues[index];
    }
    public int GrabStandardCardsAttackValues(int index)
    {
        return standardCardsAttackValues[index];
    }
    public int GrabStandardCardsHealthValues(int index)
    {
        return standardCardsHealthValues[index];
    }
    public int GrabStandardCardsGatePowerValues(int index)
    {
        return standardCardsGatePowerValues[index];
    }
    public string GrabStandardCardsNameValues(int index)
    {
        return standardCardsNameValues[index];
    }
    public string GrabStandardCardsAbilityType1Values(int index)
    {
        return standardCardsAbilityType1Values[index];
    }
    public string GrabStandardCardsAbilityType2Values(int index)
    {
        return standardCardsAbilityType2Values[index];
    }
    public string GrabStandardCardsAbility1Values(int index)
    {
        return standardCardsAbility1Values[index];
    }
    public string GrabStandardCardsAbility2Values(int index)
    {
        return standardCardsAbility2Values[index];
    }
    public string GrabStandardCardsTypeValues(int index)
    {
        return standardCardsTypeValues[index];
    }
    public string GrabStandardCardsSubType1Values(int index)
    {
        return standardCardsSubType1Values[index];
    }
    public string GrabStandardCardsSubType2Values(int index)
    {
        return standardCardsSubType2Values[index];
    }
    public string GrabStandardCardsSubType3Values(int index)
    {
        return standardCardsSubType3Values[index];
    }
    public string GrabStandardCardsElementValues(int index)
    {
        return standardCardsElementValues[index];
    }
   
    public string GrabGateCardsElementValues(int index)
    {
        return gateCardsElementValues[index];
    }
    public string GrabGateCardsNameValues(int index)
    {
        return gateCardsNameValues[index];
    }
    public string GrabGateCardsAbilityType1ValuesValues(int index)
    {
        return gateCardsAbilityType1Values[index];
    }
    public string GrabGateCardsAbilityType2Values(int index)
    {
        return gateCardsAbilityType2Values[index];
    }
    public string GrabGateCardsAbility1Values(int index)
    {
        return gateCardsAbility1Values[index];
    }
    public string GrabGateCardsAbility2Values(int index)
    {
        return gateCardsAbility2Values[index];
    }
    public string GrabLeaderCardsElementValues(int index)
    {
        return leaderCardsElementValues[index];
    }
    public string GrabLeaderCardsNameValues(int index)
    {
        return leaderCardsNameValues[index];
    }
    public string GrabLeaderCardsAbilityType1Values(int index)
    {
        return leaderCardsAbilityType1Values[index];
    }
    public string GrabLeaderCardsAbilityType2Values(int index)
    {
        return leaderCardsAbilityType2Values[index];
    }
    public string GrabLeaderCardsAbility1Values(int index)
    {
        return leaderCardsAbility1Values[index];
    }
    public string GrabLeaderCardsAbility2Values(int index)
    {
        return leaderCardsAbility2Values[index];
    }


    //get the deck int[] index references set up at the start so we don't have to worry about it later
    private void SetUpDeckIndexReferences(bool isShaoStarter, bool isRaizanStarter, bool isCustomDeck)
    {
        if (isShaoStarter)
        {
            starterDeckShaoCardIndexReferences = new int[]{/*standard card refs*/
                // 15,15,15,15,15,15,15,15,15,15,15,77,77,77,77,77,77,77,77,77,77,77,77,77,77,36,72,72,
                // 15,15,15,15,15,15,15,15,15,15,15,54,54,54,54,54,54,54,54,54,54,54,
                
                //the following is the actual starter deck, the above will just be for testing purposes
                 4,4,4,4,5,5,5,5,12,12,12,12,15,15,16,16,16,16,26,26,26,26,
                32,32,32,32,33,33,33,33,55,55,67,67,67,67,72,72,73,73,73,73,74,74,91,91,94,94,94,94,
                /*leader card ref*/
                3,/*gate card ref*/0
            };
            // Debug.Log("Shao starter deck values at one index is: " + starterDeckShaoCardIndexReferences[49]);
            // Debug.Log("Shao starter deck values at the leader index is: " + starterDeckShaoCardIndexReferences[50]);
            // Debug.Log("Shao starter deck values at the gate index is: " + starterDeckShaoCardIndexReferences[92]);
        }
        if (isRaizanStarter)
        {
            starterDeckRaizanCardIndexReferences = new int[]{/*standard card refs*/
                //  0,0,0,0,2,2,2,2,7,7,7,7,8,8,8,8,9,9,9,9,17,17,17,17,36,36,37,37,
                //  86,86,91,91,91,91,91,91,91,91,91,3,3,3,3,3,3,3,88,88,88,88,
                // 15,15,15,15,15,15,15,15,15,15,15,77,77,77,77,77,77,77,77,77,77,77,77,77,77,36,72,72,
                // 15,15,15,15,15,15,15,15,15,15,15,54,54,54,54,54,54,54,54,54,54,54,
                 
                
                 //the following is the actual startdeck, the above is just temporary for testing purposes as i work on abilities
                 0,0,0,0,2,2,2,2,7,7,7,7,8,8,8,8,9,9,9,9,17,17,17,17,36,36,37,37,
                 46,46,46,46,47,47,47,47,52,52,52,52,66,66,77,77,84,84,85,85,85,85,  
                /*leader card ref*/
                1,/*gate card ref*/1
            };
            // Debug.Log("Raizan starter deck values at one index is: " + starterDeckRaizanCardIndexReferences[21]);
            // Debug.Log("Raizan starter deck values at the leader index is: " + starterDeckShaoCardIndexReferences[50]);
            // Debug.Log("Raizan starter deck values at the gate index is: " + starterDeckRaizanCardIndexReferences[51]);
        }
        if (isCustomDeck)
        {
            //do something later to set up index references for deck
        }
    }
    public void SetUpCustomDeck(int[] CustomDeck)
    {
        customDeckCardIndexReferences = CustomDeck;
        useCustomDeck = true;
    }

    // Method to load all textures from a specified folder into a specified Texture2D array
    private void LoadTexturesFromFolder(string ImagesFolderName, ref Texture2D[] desiredTextureArray)
    {
        Debug.Log(ImagesFolderName);
        desiredTextureArray = Resources.LoadAll<Texture2D>(ImagesFolderName);
        
    }

    //we will run our LoadTexturesFromFolder function to setup all our cardTexture Arrays
    private void LoadAllCardTexturesIntoArrays()
    {
        LoadTexturesFromFolder("StandardCardImages", ref standardCardTextures);
        LoadTexturesFromFolder("LeaderCardImages", ref leaderCardTextures);
        LoadTexturesFromFolder("GateCardImages", ref gateCardTextures);
        LoadTexturesFromFolder("IKZCardImages", ref iKZCardTextures);
    }

    //Get the local players decks card index reference at the specified index in the localplayersdeckcardindexreferences array
    public int GrabLocalPlayersDeckCardIndex(int deckIndex)
    {
        return localPlayersDeckCardIndexReferences[deckIndex];
    }

    //Get the localPlayers Leader card index reference
    public int GrabLocalPlayersLeaderCardIndex()
    {
        return localPlayersLeaderCardIndexReference;
    }

    //Get the localPlayers Gate card index reference
    public int GrabLocalPlayersGateCardIndex()
    {
        return localPlayersGateCardIndexReference;
    }

    public void RevealDeckSelect()
    {
        revealDeckSelectButton.SetActive(revealDeckSelectButton.activeInHierarchy ? false : true);
        deckSelectPanel.SetActive(deckSelectPanel.activeInHierarchy ? false : true);

    }

    public void InitializeDeckScrambled(bool isPlayer1) // where we pass our selected deck through
    {
        int[] tempArray;
        //player1 will get Shaos deck for now and player 2 will get Raizans deck, evntually we can add custom decks and do some logic here to switch to that as well
        if (isPlayer1)
        {
            if (useCustomDeck)
            {
                tempArray = customDeckCardIndexReferences;
            }
            else
            {
                tempArray = starterDeckShaoCardIndexReferences;
            }
        }
        else
        {
            if (useCustomDeck)
            {
                tempArray = customDeckCardIndexReferences;
            }
            else
            {
                tempArray = starterDeckRaizanCardIndexReferences;    
            }
            
        }

       
        //set up the index references for the leader and gate and then setup our localplayerdeckindexreferences
        localPlayersLeaderCardIndexReference = tempArray[50];
        Debug.Log("the local players leader card index reference is: " + localPlayersLeaderCardIndexReference);
        Debug.Log("The texture file for the leader is: " + GrabCardArtTexture(1, localPlayersLeaderCardIndexReference));
        localPlayersGateCardIndexReference = tempArray[51];
        Debug.Log("the local players gate card index reference is: " + localPlayersGateCardIndexReference);
        Debug.Log("The texture file for the gate is: " + GrabCardArtTexture(2, localPlayersGateCardIndexReference));

        Array.Copy(tempArray, localPlayersDeckCardIndexReferences, 50);


        //randomize the localplayersdeckindexreferences to effectively shuffle the deck
        for (int i = 0; i < localPlayersDeckCardIndexReferences.Length; i++)
        {
            // Generate a random index
            int randomIndex = UnityEngine.Random.Range(i, localPlayersDeckCardIndexReferences.Length);
            // Swap the current element with the random element
            int temp = localPlayersDeckCardIndexReferences[i];
            localPlayersDeckCardIndexReferences[i] = localPlayersDeckCardIndexReferences[randomIndex];
            localPlayersDeckCardIndexReferences[randomIndex] = temp;
        }
    }

    public Texture2D[] GrabCardArtTextures(int indexRef)
    {
        // 0 will be standard
        // 1 will be leader
        // 2 will be gate
        // 3 will be IKZ
        try
        {
            if (indexRef == 0) return standardCardTextures;
            if (indexRef == 1) return leaderCardTextures;
            if (indexRef == 2) return gateCardTextures;
            if (indexRef == 3) return iKZCardTextures;
        }
        catch
        {
            Debug.Log("we tried to grab from an array that doesn't exist and or the index was out of the bounds. Please check function call to ensure value is 0,1,2 or 3");
        }
        return null;
    }

    public Texture2D GrabCardArtTexture(int cardArrayIndexRef, int cardIndexRef)
    {
         // 0 will be standard
        // 1 will be leader
        // 2 will be gate
        // 3 will be IKZ
        try
        {
            if (cardArrayIndexRef == 0) return standardCardTextures[cardIndexRef];
            if (cardArrayIndexRef == 1) return leaderCardTextures[cardIndexRef];
            if (cardArrayIndexRef == 2) return gateCardTextures[cardIndexRef];
            if (cardArrayIndexRef == 3) return iKZCardTextures[cardIndexRef];
        }
        catch
        {
            Debug.Log("we tried to grab from an array that doesn't exist and or the index was out of the bounds. Please check function call to ensure value is 0,1,2 or 3");
        }
        return null;
    }

}
