// using UnityEngine;
// using TMPro;

// public class SafeController : MonoBehaviour
// {
//     public GameObject[] displays;
//     public GameObject[] upButtons;
//     public GameObject[] downButtons;
//     private int[] numbers;

//     private void Start()
//     {
//         numbers = new int[4] { 0, 0, 0, 0 };
//         Debug.Log(numbers[0]);
//         UpdateDisplays();
//         SetupButtonInteractions();
//     }

//     private void UpdateDisplays()
//     {
//         for (int i = 0; i < 4; i++)
//         {
//             // Use TextMeshPro for text updates
//             // displays[i].GetComponent<TextMeshPro>().text = numbers[i].ToString();
//         }
//     }

//     public void OnUpButtonPressed(int index)
//     {
//         numbers[index]++;
//         UpdateDisplays();
//     }

//     public void OnDownButtonPressed(int index)
//     {
//         numbers[index]--;
//         UpdateDisplays();
//     }

//     public void SetupButtonInteractions()
//     {
//         for (int i = 0; i < 4; i++)
//         {
//             if (upButtons[i] != null)
//             {
//                 var upButton = upButtons[i].GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
//                 if (upButton != null)
//                 {
//                     upButton.selectEntered.AddListener((interactor) => OnUpButtonPressed(i));
//                 }
//             }

//             if (downButtons[i] != null)
//             {
//                 var downButton = downButtons[i].GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
//                 if (downButton != null)
//                 {
//                     downButton.selectEntered.AddListener((interactor) => OnDownButtonPressed(i));
//                 }
//             }
//         }
//     }
// }
using UnityEngine;
using TMPro; // Ensure TextMeshPro is used for updating text displays


public class SafeController : MonoBehaviour
{
    
    public GameObject[] displays; // The number displays on the safe (TextMeshPro)

    public GameObject[] upButtons; // The "Up" buttons

    public GameObject yellowKey;

    public GameObject safe;

    private int[] numbers; // Stores the current values of each display

    private int[] pin = {1,0,0,0};

    private void Start()
    {
        yellowKey.SetActive(false);
        // Initialize the numbers array
        numbers = new int[displays.Length];
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = 0; // Start with 0
        }

        // Update the displays at the start
        UpdateDisplays();

        // Assign interactions to buttons
        SetupButtonInteractions();
    }

    private void Update(){
        if (numbers==pin){
            safe.SetActive(false);
            yellowKey.SetActive(true);
        }
        

    }

    private void UpdateDisplays()
    {
        for (int i = 0; i < displays.Length; i++)
        {
            // // Use TextMeshPro to update the display text
            // TextMeshPro textMesh = displays[i].GetComponent<TextMeshPro>();
            // if (textMesh != null)
            // {
            //     textMesh.text = numbers[i].ToString();
            // }
        }
    }

    public void OnUpButtonPressed(int index)
    {
        // Increase the number at the specified index and update displays
        if (index >= 0 && index < numbers.Length)
        {
            numbers[index]++;
            UpdateDisplays();
            Debug.Log($"Up Button {index} Pressed. New Value: {numbers[index]}");
        }
    }

    
    private void SetupButtonInteractions()
    {   
        Debug.Log("Setting up button interactions...");
        // Assign the OnUpButtonPressed event to each "Up" button
        for (int i = 0; i < upButtons.Length; i++)
        {
            UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable upInteractable = upButtons[i].GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
            if (upInteractable != null)
            {
                Debug.Log($"Adding listener to up button {i} ...");
                // Add a listener to trigger OnUpButtonPressed when the button is selected
                int index = i; // Capture the loop variable to avoid closure issues
                upInteractable.hoverEntered.AddListener((interaction) => Debug.Log($"Hover detected on Up Button {index}"));
                upInteractable.selectEntered.AddListener((interaction) => OnUpButtonPressed(index));
            }
        }

    }
}
