using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DespawnLogic : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other != null) Destroy(other.gameObject);
    }
}
