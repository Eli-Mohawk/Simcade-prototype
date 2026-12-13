using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnBehavior : MonoBehaviour
{
    // components
    public GameObject[] obs;
    private Rigidbody rb;
    private PlayerController player;

    // controller variables
    private float credits;
    private float time;
    private float spawnCDM = 0.2f;
    private float spawnCD;

    // object variables
    private int obNum;
    private int value;
    private float spawnWeight;

    // player targeting variables
    private float targetCD;
    private float targetCDM = 2;

    // object spawning variables
    [NonSerialized] public int[] bounds = { -20, 20, -20, 20 }; // min > max / x > z
    private int posY = -100;
    private Vector3 pos;
    private Quaternion rot;

    private void Start()
    {
        Physics.gravity = new Vector3(0, 9.81f, 0); // inverts the scenes gravity
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        spawnCD -= Time.deltaTime;
        targetCD -= Time.deltaTime;

        time = 2 * (Time.deltaTime * (1 + (Time.time * 0.25f)));
    }

    private void Update()
    {
        credits += time;

        Debug.Log(credits);

        if (spawnCD > 0) return;
        spawnCD = spawnCDM;
        SpawnController();
    }

    private void SpawnController()
    {
        int type = Random.Range(0, 9);
        obNum = type;

        #region The Ifs
        if (obNum == 0) Laptop();
        if (obNum == 1) Crate();
        if (obNum == 2) Table();
        if (obNum == 3) Locker();
        if (obNum == 4) Car();
        if (obNum == 5) GasTank();
        if (obNum == 6) Tree();
        if (obNum == 7) Truck();
        if (obNum == 8) Playground();
        #endregion
    }

    private void ObjectCore()
    {
        credits -= value;

        float posX = Random.Range(bounds[0], bounds[1]);
        float posZ = Random.Range(bounds[2], bounds[3]);

        pos = new Vector3(posX, posY, posZ);

        rot = Random.rotation;

        //SpawnTarget();

        Instantiate(obs[obNum], pos, rot);
    }

    private void SpawnTarget()
    {
        if (targetCD > 0) return;

        Vector3 playerPos = player.transform.position;

        pos = new Vector3(playerPos.x, posY, playerPos.z);

        targetCD = targetCDM;
    }

    #region Objects
    private void Laptop()
    {
        value = 10;
        spawnWeight = 0;
        if (credits < value) return;

        ObjectCore();
    }

    private void Crate()
    {
        value = 30;
        spawnWeight = 0;
        if (credits < value) return;

        ObjectCore();
    }

    private void Table()
    {
        value = 50;
        spawnWeight = 0;
        if (credits < value) return;

        ObjectCore();
    }

    private void Locker()
    {
        value = 100;
        spawnWeight = 0;
        if (credits < value) return;

        ObjectCore();
    }

    private void Car()
    {
        value = 250;
        spawnWeight = 0;
        if (credits < value) return;

        ObjectCore();
    }
    private void GasTank()
    {
        value = 500;
        spawnWeight = 0;
        if (credits < value) return;

        ObjectCore();
    }

    private void Tree()
    {
        value = 1500;
        spawnWeight = 0;
        if (credits < value) return;

        ObjectCore();
    }

    private void Truck()
    {
        value = 2000;
        spawnWeight = 0;
        if (credits < value) return;

        ObjectCore();
    }

    private void Playground()
    {
        value = 5000;
        spawnWeight = 0;
        if (credits < value) return;

        ObjectCore();
    }
    #endregion
}