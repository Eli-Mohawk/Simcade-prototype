using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class PlayerController: MonoBehaviour
{
    // components
    private Rigidbody rb;
    [SerializeField] Camera playerCam;
    private GameMaster gm;

    // movements vars
    private float moveSpeed = 5;

    // camera vars
    private float cameraSens = 10;
    private float vRot = 90;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        gm = FindObjectOfType<GameMaster>();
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

        // vertical camera movement
        vRot -= y;
        vRot = Mathf.Clamp(vRot, -90, 90); // stops flipping camera
        playerCam.transform.localRotation = Quaternion.Euler(vRot, 0, 0);

        // horizontal "camera" movement (moves player)
        transform.Rotate(Vector3.up * x);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Object") gm.isHit = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (gm.isHit) gm.isHit = false;
    }
}
