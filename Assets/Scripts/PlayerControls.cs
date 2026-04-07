using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControls : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public Animator animator;
    public GameObject playerKitty;

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.A))
        {
            transform.Translate(Vector3.left * Time.deltaTime * moveSpeed);
            playerKitty.transform.localRotation= Quaternion.Euler(0,270,0);
            
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector3.left * Time.deltaTime * moveSpeed * -1);
            playerKitty.transform.localRotation = Quaternion.Euler(0, 90, 0);
        }
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector3.forward * Time.deltaTime * moveSpeed);
            playerKitty.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Vector3.forward * Time.deltaTime * moveSpeed * -1);
            playerKitty.transform.localRotation = Quaternion.Euler(0, 180, 0);
        }

        if (Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.D))
        {
            playerKitty.transform.localRotation = Quaternion.Euler(0, 45, 0);

        }
        if (Input.GetKey(KeyCode.D) && Input.GetKey(KeyCode.S))
        {
            playerKitty.transform.localRotation = Quaternion.Euler(0, 135, 0);

        }
        if (Input.GetKey(KeyCode.S) && Input.GetKey(KeyCode.A))
        {
            playerKitty.transform.localRotation = Quaternion.Euler(0, 225, 0);

        }
        if (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.W))
        {
            playerKitty.transform.localRotation = Quaternion.Euler(0, 315, 0);

        }


        float moveX = Input.GetAxisRaw("Horizontal"); // A/D
        float moveZ = Input.GetAxisRaw("Vertical");   // W/S

        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ).normalized;

        // Move character
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);

        // Pass speed to Blend Tree
        float moveAmount = moveDirection.magnitude; // Value from 0 (Idle) to 1 (Running)
        animator.SetFloat("speed", moveAmount);

    }
}
