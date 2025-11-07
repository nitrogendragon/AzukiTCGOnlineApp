using System;
using UnityEngine;
using TMPro;

public class effectlore : MonoBehaviour
{
    public TextMeshProUGUI Effect1;
    public TextMeshProUGUI Lore;
    public GameObject LorePanel;


    public void onDisplay(int Index)
    {
        Effect1.text = CardInfo.card_info[Index, 14] + ": " + CardInfo.card_info[Index, 15];
        if (CardInfo.card_info[Index, 16] != "No Ability")
        {
            Effect1.text += "<br>" + CardInfo.card_info[Index, 16] + ": " + CardInfo.card_info[Index, 17];
        }
        if (CardInfo.card_info[Index, 18] != "-")
        {
            Lore.text = CardInfo.card_info[Index, 18];
        }
        else
        {
            LorePanel.SetActive(false);
        }
    }

}
