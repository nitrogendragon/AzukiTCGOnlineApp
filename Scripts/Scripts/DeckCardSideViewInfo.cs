using UnityEngine;
using TMPro;
using System;

public class DeckCardSideViewInfo : MonoBehaviour
{

    public TextMeshProUGUI CardName;
    public TextMeshProUGUI Card_info;
    public TextMeshProUGUI quantitytext;
    public int quantity;
    public int cardIndex;
    private GameObject SideView;
    void Start()
    {
        // quantity = 1;
        SideView = GameObject.Find("SidePanel");
    }

    public void IncQuantity()
    {
        if (quantity < 4)
        {
            quantitytext.text = Convert.ToString(quantity + 1);
            quantity += 1;
            SideView.GetComponent<SidePanel>().Update_md_count(1);
        }
        Debug.Log("Inc Called");
        
    }

    public void DecQuantity()
    {
        quantitytext.text = Convert.ToString(quantity - 1);
        quantity -= 1;
        SideView.GetComponent<SidePanel>().Update_md_count(-1);

        if (quantity == 0)
        {
            Destroy(gameObject);
        }
        Debug.Log("Dec Called");
    }




}