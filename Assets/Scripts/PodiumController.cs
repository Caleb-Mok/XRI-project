using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PodiumController : MonoBehaviour
{
    public GameObject redPlate;
    public GameObject greenPlate;
    public GameObject bluePlate;
    public GameObject yellowPlate;

    public GameObject redKey;
    public GameObject greenKey;
    public GameObject blueKey;
    public GameObject yellowKey;

    public GameObject winText; // Reference to the win text object
    public Camera playerCamera; // Reference to the player's camera

    public AudioSource hitSound;
    public AudioSource winSound;


    private bool isRed;
    private bool isGreen;
    private bool isBlue;
    private bool isYellow;
    private bool hasWon = false;
    private bool winSoundPlayed;

    // Start is called before the first frame update
    void Start()
    {
        isRed = false;
        isGreen = false;
        isBlue = false;
        isYellow = false;
        winSoundPlayed = false;
        winText.SetActive(false); // Ensure the win text is hidden initially
    }

    // Update is called once per frame
    void Update()
    {

        if (isRed & isGreen & isBlue & isYellow){
            hasWon = true;
            winText.SetActive(true);
            if (!winSoundPlayed){
                winSound.Play();
                winSoundPlayed = true;
            }
    
        }
        else{
            hasWon = false;
            winText.SetActive(false);
        }

        if (hasWon)
        {
            PositionWinText();
        }
    }

    void PositionWinText()
    {
        // Rotate the text to face the player
        winText.transform.LookAt(playerCamera.transform);
        winText.transform.Rotate(0, 180, 0); // Flip the text to face the player correctly
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Red") && Vector3.Distance(other.transform.position, redPlate.transform.position) < 0.5f)
        {
            Debug.Log("Red key is correctly placed on the red plate");
            isRed = true;
            hitSound.Play();

        }
    
        if (other.CompareTag("Green") && Vector3.Distance(other.transform.position, greenPlate.transform.position) < 0.5f)
        {
            Debug.Log("Green key is correctly placed on the green plate");
            isGreen = true;
            hitSound.Play();
        }

        if (other.CompareTag("Blue") && Vector3.Distance(other.transform.position, bluePlate.transform.position) < 0.5f)
        {
            Debug.Log("Blue key is correctly placed on the blue plate");
            isBlue = true;
            hitSound.Play();

        }

        if (other.CompareTag("Yellow") && Vector3.Distance(other.transform.position, yellowPlate.transform.position) < 0.5f)
        {
            Debug.Log("Yellow key is correctly placed on the yellow plate");
            isYellow = true;
            hitSound.Play();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == redKey) 
        {
            Debug.Log("Red is off the plate");
            isRed = false;
        }

        if (other.gameObject == greenKey) 
        {
            Debug.Log("Green is off the plate");
            isGreen = false;
        }   

        if (other.gameObject == blueKey) 
        {
            Debug.Log("Blue is off the plate");
            isBlue = false;
        }

        if (other.gameObject == yellowKey) 
        {
            Debug.Log("Yellow is off the plate");
            isYellow = false;
        }
    }


    


}
