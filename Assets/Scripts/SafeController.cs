using UnityEngine;
using TMPro; // Ensure TextMeshPro is used for updating text displays


public class SafeController : MonoBehaviour
{
    
    public GameObject[] displays; // The number displays on the safe (TextMeshPro)

    public GameObject[] upButtons; // The "Up" buttons

    public GameObject yellowKey;

    public GameObject safe;

    public AudioSource openSound;
    public AudioSource buttonSound;
    private bool openSoundPlayed;

    private int[] numbers = {0,0,0,0}; 

    private int[] pin = {8,1,3,4};

    private void Start()
    {
        openSoundPlayed = false;
        yellowKey.SetActive(false);
        
        // Update the displays at the start
        UpdateDisplays();

        // Assign interactions to buttons
        SetupButtonInteractions();
    }

    private void Update(){
        if (IsPinCorrect())
        {
            if (!openSoundPlayed){
                openSound.Play();
                openSoundPlayed = true;
            }
            safe.SetActive(false); // Hide the safe
            yellowKey.SetActive(true); // Show the yellow key
        }

    }

    private void UpdateDisplays()
    {
        for (int i = 0; i < displays.Length; i++)
        {
            if (displays[i] == null)
            {
                Debug.LogError($"Display at index {i} is null! Ensure it is assigned in the Inspector.");
                continue;
            }

            TextMeshProUGUI textMesh = displays[i].GetComponent<TextMeshProUGUI>();
            if (textMesh == null)
            {
                Debug.LogError($"TextMeshPro component missing on Display at index {i}. Check the GameObject assigned to this index.");
                continue;
            }
            textMesh.text = numbers[i].ToString();
        }
    }

    public void OnUpButtonPressed(int index)
    {
        // Increase the number at the specified index and update displays
        if (index >= 0 && index < numbers.Length)
        {
            buttonSound.Play();
            if (numbers[index] < 9){
                numbers[index]++;
            }
            else{
                numbers[index] = 0;
            }
            
            UpdateDisplays();
            Debug.Log($"Up Button {index} Pressed. New Value: {numbers[index]}");
        }
    }

    
    private void SetupButtonInteractions()
    {   
        // Debug.Log("Setting up button interactions...");
        // Assign the OnUpButtonPressed event to each "Up" button
        for (int i = 0; i < upButtons.Length; i++)
        {
            // Add a collider to detect the presser
            var collider = upButtons[i].GetComponent<Collider>();
            if (collider == null)
            {
                Debug.LogError($"No Collider found on Up Button {i}. Please add a Collider component.");
                continue;
            }

            // Ensure the collider is set as a trigger
            collider.isTrigger = true;

            // Add a ButtonInteractionHandler to each button
            ButtonInteractionHandler buttonHandler = upButtons[i].AddComponent<ButtonInteractionHandler>();
            buttonHandler.Initialize(this, i); // Pass the SafeController reference and button index
        }

    }

    private bool IsPinCorrect()
    {
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] != pin[i]) return false;
        }
        return true;
    }
}
