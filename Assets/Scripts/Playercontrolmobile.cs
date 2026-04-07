using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class Playercontrolmobile : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private FixedJoystick joystick;
    [SerializeField] private Animator animator;
    public GameObject playerKitty;
    [SerializeField] public float moveSpeed;

    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {

        float moveX = joystick.Horizontal + Input.GetAxisRaw("Horizontal");
        float moveZ = joystick.Vertical + Input.GetAxisRaw("Vertical");


        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ).normalized;

        // Rotate the character based on direction
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            float targetAngle = Mathf.Atan2(moveX, moveZ) * Mathf.Rad2Deg;
            playerKitty.transform.localRotation = Quaternion.Euler(0, targetAngle, 0);
        }

        // Move the player
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);

        // Animate the Blend Tree (0 = Idle, 1 = Run)
        float moveAmount = moveDirection.magnitude;
        animator.SetFloat("speed", moveAmount);
        Debug.Log("Joystick Speed: " + moveAmount);
        Debug.Log($"Joystick: ({joystick.Horizontal}, {joystick.Vertical}), Touches: {Input.touchCount}");
    }



}
