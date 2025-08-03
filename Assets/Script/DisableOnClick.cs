using UnityEngine;
using UnityEngine.UI; // Required for UI components

// This ensures the script can only be added to GameObjects that have a Button
[RequireComponent(typeof(Button))]
public class DisableOnClick : MonoBehaviour
{
    private Button button;

    void Awake()
    {
        // Get the Button component on this same GameObject
        button = GetComponent<Button>();

        // Add a listener to the button's onClick event.
        // This tells the button to call our "Disable" method when it's clicked.
        button.onClick.AddListener(Disable);
    }

    private void Disable()
    {
        // Set the button's interactable property to false
        button.interactable = false;
    }
}