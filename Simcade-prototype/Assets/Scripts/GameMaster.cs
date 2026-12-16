using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMaster : MonoBehaviour
{
    #region ScoreVariables
    // components
    [SerializeField] private TextMeshProUGUI scoreUI;
    [SerializeField] private TextMeshProUGUI scoreBonusesUI;
    [SerializeField] private PlayerController player;

    // base score vars
    [NonSerialized] public bool isScore = true;
    [NonSerialized] public float scoreTotal = 0;

    // survival multi vars
    private float timeAliveClock;
    private int timeMulti = 1;
    private float survivorMulti;

    // hitless vars
    private float hitlessTime;
    private float perfectionismMulti;
    public bool isHit;
    private bool waitTime;
    private float dt = 3;
    #endregion

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) SceneManager.LoadScene(0);

        if (!isScore) return;

        ScoreSystem();
    }

    private void ScoreSystem()
    {
        timeAliveClock += Time.deltaTime;

        // adds to the score multiplier every # seconds alive
        if (timeAliveClock >= 10)
        {
            timeAliveClock = 0;
            timeMulti++;
        }

        // builds up perfectionism and resets it with dt when hit
        if (hitlessTime < 20 && !isHit && !waitTime) hitlessTime += Time.deltaTime;
        else if (hitlessTime > 20) hitlessTime = 20;
        if (isHit)
        {
            hitlessTime = 0;
            waitTime = true;
        }
        if (waitTime) dt -= Time.deltaTime;
        if (dt <= 0)
        {
            dt = 3;
            waitTime = false;
        }

        // multipliers to score
        survivorMulti = (1 + (timeMulti * 0.1f)) * (1 + (timeMulti * 0.1f));
        perfectionismMulti = 1 + (hitlessTime * 0.05f);

        // calculation for the players score
        float sps = (1000 * survivorMulti) * perfectionismMulti;
        scoreTotal += Mathf.Max(0, sps) * Time.deltaTime;

        // displays the score elements on screen
        scoreUI.text = scoreTotal.ToString("N0");
        scoreBonusesUI.text =
            $"Score Gain: {sps:F2}" +
            $"\n+ {survivorMulti:F2}x (Survivor)" +
            $"\n<color=#d6be76>+ {perfectionismMulti:F2}x (Perfectionism)</color>";
    }
}