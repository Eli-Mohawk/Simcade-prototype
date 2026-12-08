using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// overall level - 1, 2, 3
/// spawn points per object
/// spawn point given per points rn
/// 
/// </summary>
public class SpawnBehavior : MonoBehaviour
{
    public GameObject cube;
    private GameMaster gm;

    private int spawnTimer = 2;
    private float spawnCD;
    private int spawnCount = 10;
    private bool canSpawn;

    private float minX = -17;
    private float maxX = 20;
    private float minZ = -16;
    private float maxZ = 21;

    private float gravity = 450f;

    private void Start()
    {
        spawnCD = spawnTimer;
    }

    private void Update()
    {
        spawnCD -= Time.deltaTime;
        TempSpawning();
    }

    private void TempSpawning()
    {
        if (spawnCD <= 0) canSpawn = true;

        if (!canSpawn) return;
        canSpawn = false;
        spawnCD = spawnTimer;

        for (int i = 0; i < spawnCount; i++)
        {
            // randomize position within the game boundary
            float x = Random.Range(minX, maxX);
            float z = Random.Range(minZ, maxZ);
            Vector3 pos = new Vector3(x, -50, z);

            // randomize rotation
            Quaternion rotation = Random.rotation;

            // create an instance of the object
            GameObject cubes = Instantiate(cube, pos, rotation);

            // randomizes the scale of each object
            float size = Random.Range(1, 3);
            cubes.transform.localScale = new Vector3(size, size, size);

            Rigidbody rb = cubes.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.useGravity = false;
                rb.AddForce(Vector3.up * gravity, ForceMode.Acceleration);
            }
        }
    }
}

/*
public class ObjectTypes : SpawnBehavior
{
    [NonSerialized] public float mass;
    [NonSerialized] public int value;
}

#region Objects
public class Laptop : ObjectTypes
{
    private void Start()
    {
        
    }
}

public class Rock1 : ObjectTypes
{

}

public class Chair : ObjectTypes
{

}

public class TV : ObjectTypes
{

}

public class Crate : ObjectTypes
{

}

public class Table : ObjectTypes
{

}

public class Rock2 : ObjectTypes
{

}

public class Locker : ObjectTypes
{

}

public class StreetLight : ObjectTypes
{

}

public class Car : ObjectTypes
{

}

public class Tree : ObjectTypes
{

}

public class Truck : ObjectTypes
{

}

public class Hallway : ObjectTypes
{

}

public class GasStation : ObjectTypes
{

}

public class Apartment : ObjectTypes
{

}
#endregion
*/