using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HittingLogic : MonoBehaviour
{
    public Transform target;
    public float force = 13;
    public int hitHeight = 5;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            Debug.Log("Ball Hit the Bat");
            Vector3 direction = target.position - transform.position;
            other.GetComponent<Rigidbody>().velocity = direction.normalized * force + new Vector3(0, hitHeight, 0);
        }
    }
}
