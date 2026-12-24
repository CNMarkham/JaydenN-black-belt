using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Collect : MonoBehaviour
{
    public GameObject holding;
    
    // Update is called once per frame
    void Start()
    {
        holding.SetActive(false);   
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("collect"))
        {
            Debug.Log("Collecting");
            Destroy(other.gameObject);
            holding.SetActive(true);
        }
    }
   private void OnTriggerExit(Collider collision)
    {
        if (holding.activeInHierarchy)
        {
            if (collision.gameObject.CompareTag("locked"))
            {
                holding.SetActive(false);
                Destroy(collision.gameObject);
            }else
            {
                Debug.Log("Need key");
            }
        }
    }
}