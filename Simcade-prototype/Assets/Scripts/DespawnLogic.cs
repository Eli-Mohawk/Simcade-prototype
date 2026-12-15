using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DespawnLogic : MonoBehaviour
{
    [SerializeField] private GameMaster gm;

    private void OnTriggerEnter(Collider other)
    {
        if (other != null)
        {
            Destroy(other.gameObject);
            gm.isScore = false;
        }
    }
}