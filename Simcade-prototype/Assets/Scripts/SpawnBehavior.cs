using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// overall level - 1, 2, 3
/// spawn points per object
/// spawn point given per points rn
/// 
/// </summary>
public class SpawnBehavior : MonoBehaviour
{
    
}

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