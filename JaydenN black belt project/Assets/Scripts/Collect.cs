using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Collect : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("collect"))
        {
            Debug.Log("Collecting");
            //Won't destroy the collectable object
            Destroy(collision.gameObject);
            //It doesn't become visible after collecting the object
            gameObject.SetActive(true);
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (gameObject.activeInHierarchy)
        {
            if (collision.gameObject.CompareTag("locked"))
            {
                gameObject.SetActive(false);
                Destroy(collision.gameObject);
            }
        }
    }
}
