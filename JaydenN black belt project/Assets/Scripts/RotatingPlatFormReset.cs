using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingPlatFormReset : MonoBehaviour
{
    private Rigidbody rb;
    public Quaternion startRotation;
    public float delay;
    public bool reset = true;
    public float rotationSpeed = 25f;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startRotation = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        if (!reset)
        {
            delay += Time.deltaTime;
            if (delay >= 10)
            {
                if (rb != null)
                {
                    rb.angularVelocity = Vector3.zero;
                    rb.velocity = Vector3.zero;
                }
                transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                startRotation,
                rotationSpeed * Time.deltaTime
            );
                if (Quaternion.Angle(transform.rotation, startRotation) < 0.01f)
                {
                    transform.rotation = startRotation;
                    reset = true;
                    delay = 0;
                }
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            reset = false;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            reset = true;
            delay = 0;
        }
    }
}
