using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameMaster : MonoBehaviour
{
    // variables for object gravity
    private GameObject[] objects;
    private float gravity = 4.5f;

    #region ScoreVariables
    // components
    [SerializeField] private TextMeshProUGUI scoreUI;
    [SerializeField] private TextMeshProUGUI scoreBonusesUI;
    [SerializeField] private PlayerController player;

    // base score vars
    private float timeAlive;
    private float score;
    [NonSerialized] public float scoreTotal = 0;

    // position vars (reconsider)
    private float playerY;
    private int maxHeight = 20;

    // survival multi vars
    private float timeAliveClock;
    private int timeMulti = 1;
    private float survivorMulti;

    // nearly miss vars
    private int nearMiss;
    private float skilledMulti;

    // hitless vars
    private float hitlessTime;
    private float perfectionismMulti;
    public bool isHit;
    #endregion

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

    public void ObjectGravity()
    {
        // makes all objects tagged with "Object" have the new gravity
        foreach (GameObject obj in objects)
        {
            Rigidbody rb = obj.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.useGravity = false;
                rb.AddForce(((Vector3.up * gravity) * rb.mass) * (rb.mass * 0.001f));
            }
        }
    }

    private void ScoreSystem()
    {
        timeAlive += Time.deltaTime;
        timeAliveClock += Time.deltaTime;

        // adds to the score multiplier every # seconds alive
        if (timeAliveClock >= 10)
        {
            timeAliveClock = 0;
            timeMulti++;
        }

        if (hitlessTime < 20 && !isHit) hitlessTime += Time.deltaTime;
        else if (hitlessTime > 20) hitlessTime = 20;
        if (isHit)
        {
            hitlessTime = 0;
        }

        // gets the players y position and takes the total allowed height out of it
        playerY = player.transform.position.y;
        playerY -= maxHeight;

        // multipliers to score
        survivorMulti = 1 + (timeMulti * 0.1f);
        skilledMulti = 1 + (nearMiss * 0.01f);
        perfectionismMulti = 1 + (hitlessTime * 0.05f);

        // calculation for the players score
        score = (((timeAlive * 100) * -playerY) * ((survivorMulti + skilledMulti - 1) * perfectionismMulti));
        scoreTotal = Mathf.Floor(score);

        // displays the score elements on screen
        scoreUI.text = scoreTotal.ToString("N0");
        scoreBonusesUI.text =
            $"+ {survivorMulti}x (Survivor)" +
            $"\n+ {skilledMulti}x (Skilled)" +
            $"\n<color=#d6be76>+ {perfectionismMulti:F2}x (Perfectionism)</color>" +
            $"\n+ {1 + -transform.position.y}x (Distance)"; // needs to be fixed
    }
}