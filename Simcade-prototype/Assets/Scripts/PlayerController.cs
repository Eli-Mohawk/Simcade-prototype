using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class PlayerController: MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] Camera playerCam;

    private float moveSpeed = 5;

    private float cameraSens = 10;
    private float vRot = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void FixedUpdate()
    {
        Movement();
        CameraMovement();
    }

    private void Movement()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        rb.velocity = move * moveSpeed;
    }

    private void CameraMovement()
    {
        float x = Input.GetAxis("Mouse X") * cameraSens;
        float y = Input.GetAxis("Mouse Y") * cameraSens;

        vRot -= y;
        vRot = Mathf.Clamp(vRot, -90, 90);

        playerCam.transform.localRotation = Quaternion.Euler(vRot, 0, 0);

        transform.Rotate(Vector3.up * x);
    }
}
