using UnityEngine;

public class ButtonInteractionHandler : MonoBehaviour
{
    private SafeController safeController;
    private int buttonIndex;

    // Initialize the handler with the SafeController reference and button index
    public void Initialize(SafeController controller, int index)
    {
        safeController = controller;
        buttonIndex = index;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the colliding object is the presser
        if (other.CompareTag("Presser"))
        {
            safeController.OnUpButtonPressed(buttonIndex); // Trigger the button press
            Debug.Log($"Presser collided with Up Button {buttonIndex}");
        }
    }
}
