using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigger : MonoBehaviour
{
    public Spin spin;

    void OnTriggerEnter(Collider trigger)
    {
        Debug.Log("collided");
        if (trigger.gameObject.tag == "OilSpill")
        {
            Destroy(trigger.gameObject);
            spin.spill = true;
        }

        if (trigger.gameObject.tag == "Crash")
        {
            trigger.GetComponent<Crashable>().flyAway = true;
        }
    }
}
