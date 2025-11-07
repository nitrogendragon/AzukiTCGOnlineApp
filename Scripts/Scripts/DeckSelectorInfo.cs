using UnityEngine;
using TMPro;
using System;

public class DeckSelectorInfo : MonoBehaviour
{

    public TextMeshProUGUI DeckName;
    public string DeckPath;
    private GameObject SideView;
    void Start()
    {
        // quantity = 1;
        SideView = GameObject.Find("SidePanel");
    }

    public void SelectThisDeck()
    {
        SideView.GetComponent<SidePanel>().LoadSelectedDeck(DeckPath);
    }
 




}