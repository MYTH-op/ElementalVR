using UnityEngine;
using TMPro; // Required for TextMeshPro

public class ButtonClickCounter : MonoBehaviour
{
    [Header("Text to Show After 3 Clicks")]
    public TMP_Text displayText; 
    public string textToShow = "O3 (Ozone)";

    private int clickCount = 0;

    // Call this on button press
    public void OnButtonPressed()
    {
        clickCount++;

        if (clickCount >= 3)
        {
            if (displayText != null)
            {
                displayText.text = textToShow;
            }
            clickCount = 0; 
        }
    }
}
