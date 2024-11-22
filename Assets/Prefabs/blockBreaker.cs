using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class blockBreaker : MonoBehaviour
{
    public GameObject brokenBlock;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(waiter());
    }

    IEnumerator waiter()
    {
        yield return new WaitForSeconds(5f);
        Instantiate(brokenBlock, new Vector3(0f, 0f, 0f), Quaternion.identity);
        Destroy(gameObject);
    }
}
