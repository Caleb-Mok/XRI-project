using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PodiumController : MonoBehaviour
{
    // public GameObject redPlate;
    // public GameObject greenPlate;
    // public GameObject bluePlate;
    // public GameObject yellowPlate;
    public GameObject redKey;
    public GameObject greenKey;
    public GameObject blueKey;
    public GameObject yellowKey;

    private bool isRed;
    private bool isGreen;
    private bool isBlue;
    private bool isYellow;



    // Start is called before the first frame update
    void Start()
    {
        isRed = false;
        isGreen = false;
        isBlue = false;
        isYellow = false;
    }

    // Update is called once per frame
    void Update()
    {

        if (isRed & isGreen & isBlue & isYellow){
            Debug.Log("You Win!!");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Red")) 
        {
            Debug.Log("Red is on the plate");
            isRed = true;
        }

        if (other.CompareTag("Green")) 
        {
            Debug.Log("Green is on the plate");
            isGreen = true;
        }   

        if (other.CompareTag("Blue")) 
        {
            Debug.Log("Blue is on the plate");
            isBlue = true;
        }

        if (other.CompareTag("Yellow")) 
        {
            Debug.Log("Yellow is on the plate");
            isYellow = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Red")) 
        {
            Debug.Log("Red is off the plate");
            isRed = false;
        }

        if (other.CompareTag("Green")) 
        {
            Debug.Log("Green is off the plate");
            isGreen = false;
        }   

        if (other.CompareTag("Blue")) 
        {
            Debug.Log("Blue is off the plate");
            isBlue = false;
        }

        if (other.CompareTag("Yellow")) 
        {
            Debug.Log("Yellow is off the plate");
            isYellow = false;
        }
    }


    


}
