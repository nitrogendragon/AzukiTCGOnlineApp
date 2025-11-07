using UnityEngine;

public class popupCardInfo : MonoBehaviour
{
    public GameObject displayWindow;

    //public bool display { get; set; } = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private bool display = false;
    public bool Display
    {
        get { return display; }
        set { display = value; }
    }
    private void Update()
    {
        displayWindow.SetActive(display);
    }
}
