using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FreeAim : MonoBehaviour
{

    public Vector3 aimPosition;
    public GameObject aimScript;
    public GameObject weaponRotationPoint;

    //Debug Only - assign collider-less mesh to use as aiming visualiser
    public GameObject aimReticle;

    // Update is called once per frame
    void FixedUpdate()
    {
        //Get Mouse-Aim raycast location and point gun towards that location
        aimPosition = aimScript.GetComponent<GetAimLocation>().hitLocation;
        weaponRotationPoint.transform.LookAt(aimPosition);
    }

    //Debug Only - set aim visualiser position to position of ray-cast collision
    void Update()
    {
        aimReticle.transform.position = aimPosition;
    }
}
