using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameMaster : MonoBehaviour
{
    // variables for object gravity
    private GameObject[] objects;
    private float gravity = 250f;

    // variables for the scoring system
    [SerializeField] private TextMeshProUGUI scoreUI;
    public float score = 0;
    private float timeAlive;

    void Start()
    {
        objects = GameObject.FindGameObjectsWithTag("Object");
    }

    void FixedUpdate()
    {
        ObjectGravity();
    }

    private void Update()
    {
        ScoreSystem();
    }

    private void ObjectGravity()
    {
        foreach (GameObject obj in objects)
        {
            Rigidbody rb = obj.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.useGravity = false;
                rb.AddForce(Vector3.up * gravity);
            }
        }
    }

    private void ScoreSystem()
    {
        timeAlive = Time.time * 100;
        score = Mathf.Round(timeAlive);

        scoreUI.text = score.ToString("N0");
    }
}