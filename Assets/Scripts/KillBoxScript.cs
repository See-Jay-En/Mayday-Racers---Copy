using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillBoxScript : MonoBehaviour
{


    private void OnTriggerEnter(Collider other)
    {
        
        if (other.GetComponent<RespawnScript>())
        {

            other.GetComponent<RespawnScript>().Respawn();

        }



    }






}