using UnityEngine;
using TMPro;

public class ShowTMPTextOnButton : MonoBehaviour
{
    [Header("UI Reference")]
    public TMP_Text displayText;          // Assign your TMP text in the Inspector

    [Header("Message Settings")]
    [TextArea]
    public string message = "H2O (Water)";

    public void OnButtonPressed()
    {
        if (displayText != null)
        {
            displayText.text = message;
            displayText.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogWarning("DisplayText not assigned in ShowTMPTextOnButton!");
        }
    }
}
