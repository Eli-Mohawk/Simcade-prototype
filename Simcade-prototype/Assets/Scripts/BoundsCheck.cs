using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BoundsCheck : MonoBehaviour
{
    private SpawnBehavior sb;
    private Vector3 pos;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "Object") return;

        pos = collision.transform.position;

        if (pos.x <= sb.bounds[0]) pos.x += sb.bounds[0] - pos.x;
        if (pos.x >= sb.bounds[1]) pos.x += sb.bounds[1] - pos.x;
        if (pos.z <= sb.bounds[2]) pos.z += sb.bounds[2] - pos.z;
        if (pos.z >= sb.bounds[3]) pos.z += sb.bounds[3] - pos.z;
    }
}
