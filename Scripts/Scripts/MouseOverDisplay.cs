using System.Collections.Generic;
//using System.Numerics;
using System.Reflection;
using JetBrains.Annotations;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class MouseOverDisplay : MonoBehaviour
{
    private bool wasOnCard = false;
    private float hoverThreshold = 0.5f;
    private bool mouseOnCard;
    private float hovertime = 0f;
    private bool infoDisplayUp = false;
    public GameObject infoDisplay;
    private GameObject scrollview;
    private GameObject sideview;
    private GameObject cardInfoDisplay;
    List<string> usablecardtypes;


    void Start()
    {
        scrollview = GameObject.Find("ScrollView");
        sideview = GameObject.Find("SidePanel");
        usablecardtypes = new List<string> { "Weapon", "Entity", "Spell" };
    }

    private void Update()
    {
        mouseOnCard = MouseOverCard();
        if (EventSystem.current.IsPointerOverGameObject() && mouseOnCard)
        {
            if (hovertime < hoverThreshold)
            {
                hovertime += Time.deltaTime;
            }
            else if (!infoDisplayUp)
            {
                infoDisplayUp = true;

                // int lastobject = gameObject.GetComponentInParent<Transform>().childCount - 1;
                int children = transform.parent.childCount;
                int lastobject = 0;
                for (int j = 0; j < children; j++)
                {
                    if (transform.parent.GetChild(j).gameObject.activeInHierarchy)
                    {
                        lastobject = j;
                    }
                }
                // Debug.Log(lastobject);
                Transform lastGridChild = transform.parent.GetChild(lastobject).gameObject.transform;
                // Debug.Log(lastGridChild.name);

                cardInfoDisplay = Instantiate(infoDisplay, transform);
                cardInfoDisplay.transform.SetParent(lastGridChild);
                cardInfoDisplay.transform.position = gameObject.GetComponent<Transform>().position + new UnityEngine.Vector3(275, 40, 0);
                // Debug.Log(cardInfoDisplay.transform.position);
                // Debug.Log(cardInfoDisplay.transform.position.x);
                // Debug.Log(cardInfoDisplay.GetComponent<RectTransform>().rect.x);
                // Debug.Log(cardInfoDisplay.GetComponent<RectTransform>().rect.width);
                
                // Debug.Log(scrollview.transform.position);
                // Debug.Log(scrollview.GetComponent<RectTransform>().rect.x);
                // Debug.Log(scrollview.GetComponent<RectTransform>().rect.width);
                // Debug.Log(gameObject.GetComponent<Transform>().position);

                // Ensure display is inside the scroll view
                if (!Insidescrollview(cardInfoDisplay.GetComponent<RectTransform>(), scrollview.GetComponent<RectTransform>()))
                {
                    cardInfoDisplay.transform.position = cardInfoDisplay.transform.position + new UnityEngine.Vector3(-550, 00, 0);
                }
                cardInfoDisplay.SetActive(true);

                // Populate info
                // Debug.Log(gameObject.GetComponent<card_index>().cardIndex);
                cardInfoDisplay.GetComponent<effectlore>().onDisplay(gameObject.GetComponent<card_index>().cardIndex);


            }
            else
            {
                // Debug.Log("Mouse over object " + gameObject.name + " for more than threshold");
                // Debug.Log(gameObject.GetComponent<card_index>().cardIndex);
                // cardInfoDisplay.SetActive(true);


            }

            wasOnCard = true;
        }

        if (wasOnCard && !mouseOnCard)
        {
            // Debug.Log("Mouse no longer over " + gameObject.name);
            wasOnCard = false;
            hovertime = 0f;
            infoDisplayUp = false;
            if (cardInfoDisplay != null)
            {
                Destroy(cardInfoDisplay);
            }

        }

        if (mouseOnCard && Mouse.current.leftButton.wasPressedThisFrame)
        {
            int card_ind = gameObject.GetComponent<card_index>().cardIndex;
            if (CardInfo.card_info[card_ind, 4] == "Leader")
            {
                sideview.GetComponent<SidePanel>().SetLeaderInfo(card_ind);
            }
            else if (CardInfo.card_info[card_ind, 4] == "Gate")
            {
                sideview.GetComponent<SidePanel>().SetGateInfo(card_ind);
            }
            else if (usablecardtypes.Contains(CardInfo.card_info[card_ind, 4]))
            {
                sideview.GetComponent<SidePanel>().AddDeckCard(card_ind);
            }
        }

    }

    private bool MouseOverCard()
    {
        PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
        pointerEventData.position = Input.mousePosition;

        List<RaycastResult> raycastResultsList = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerEventData, raycastResultsList);
        bool mouseOnThisObject = false;
        for (int i = 0; i < raycastResultsList.Count; i++)
        {
            // Debug.Log(raycastResultsList[i].gameObject.name);
            // if (raycastResultsList[i].gameObject.GetComponent<IsaCard>() == null)
            // {
            //     raycastResultsList.RemoveAt(i);
            //     i--;
            // }

            // Debug.Log(raycastResultsList[i].gameObject.name);
            if (raycastResultsList[i].gameObject.name == gameObject.name)
            {
                mouseOnThisObject = true;
                //break;
            }
            if (raycastResultsList[i].gameObject.name == "InvalidCard" |
                raycastResultsList[i].gameObject.name == "Dropdown List" |
                raycastResultsList[i].gameObject.name == "LoadDeckPopUp" |
                raycastResultsList[i].gameObject.name == "DeleteDeckPopUp")
            {
                mouseOnThisObject = false;
                break;
            }

        }
        return mouseOnThisObject;
    }

    private bool Insidescrollview(RectTransform dispWind, RectTransform scrollview)
    {
        return dispWind.position.x < scrollview.rect.width - sideview.GetComponent<RectTransform>().rect.width/2;
    }


}

