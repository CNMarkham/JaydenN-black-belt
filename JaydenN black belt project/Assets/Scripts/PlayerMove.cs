using System.Collections;
using System.Collections.Generic;
using System.Security.Claims;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    public bool canJump;
    public Rigidbody rb;
    public LayerMask ground;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        transform.Rotate(Vector3.up * mouseX);

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        rb.velocity = transform.forward * vertical * speed + transform.right * horizontal * speed + Vector3.up * rb.velocity.y;

            Climb climb = GetComponent<Climb>();
            canJump = Physics.BoxCast(transform.position, Vector3.one/2, Vector3.down, Quaternion.identity, .75f,ground);
        if (Input.GetKeyDown(KeyCode.Space) && canJump)
        {
            Vector3 temp = rb.velocity;
            temp.y = 0;
            rb.velocity = temp;
            rb.AddForce(Vector3.up * 9.75f, ForceMode.Impulse);
            rb.useGravity = true;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                rb.AddForce(Vector3.up * 20f, ForceMode.Impulse);
            }
        }
    }
}
