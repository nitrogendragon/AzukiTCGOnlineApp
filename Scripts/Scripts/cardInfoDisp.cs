using System;
using UnityEngine;
using TMPro;

public class cardInfoDisp : MonoBehaviour
{
    public TextMeshProUGUI Name;
    public TextMeshProUGUI Element;
    public TextMeshProUGUI IKZ_cost;
    public TextMeshProUGUI Rarity;
    public TextMeshProUGUI Subtype;
    public TextMeshProUGUI Subtype2_3;
    public TextMeshProUGUI GatePwr;
    public TextMeshProUGUI Atk;
    public TextMeshProUGUI HP;
    public TextMeshProUGUI Effect1;
    public TextMeshProUGUI Effect2;
    public TextMeshProUGUI Type;
    public TextMeshProUGUI Lore;


    public void onDisplay(int Index)
    {
        Debug.Log(Index);
        IKZ_cost.text = CardInfo.card_info[Index, 1];
        Name.text = CardInfo.card_info[Index, 2];
        Element.text = CardInfo.card_info[Index, 3];
        Type.text = CardInfo.card_info[Index, 4];
        Subtype.text = CardInfo.card_info[Index, 5];
        if (CardInfo.card_info[Index, 6] != "-")
        {
            Subtype2_3.text = CardInfo.card_info[Index, 6];
        }
        if (CardInfo.card_info[Index, 7] != "-")
        {
            Subtype2_3.text += ", " + CardInfo.card_info[Index, 7];
        }

        if (Type.text == "Entity")
        {
            GatePwr.text = CardInfo.card_info[Index, 8];
            Atk.text = CardInfo.card_info[Index, 9];
            HP.text = CardInfo.card_info[Index, 10];
        }
        else
        {
            GatePwr.text = "NA";
            Atk.text = "NA";
            HP.text = "NA";
        }
        if (Type.text == "Weapon")
        {
            Atk.text = CardInfo.card_info[Index, 11];
        }

        
        Rarity.text = CardInfo.card_info[Index, 13];
        Effect1.text = CardInfo.card_info[Index, 14] + ": " + CardInfo.card_info[Index, 15];
        if (CardInfo.card_info[Index, 16] != "No Ability")
        {
            Effect2.text = CardInfo.card_info[Index, 16] + ": " + CardInfo.card_info[Index, 17];
        }
        if (CardInfo.card_info[Index, 18] != "-")
        {
            Lore.text = CardInfo.card_info[Index, 18];
        }
    }

}
