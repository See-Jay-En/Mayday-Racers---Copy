using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Button : MonoBehaviour
{
    public Turret turret;
    void OnTriggerEnter(Collider buttonPress)
    {
        // When a missile or car enters the buttons collider the turret is set as active
        if (buttonPress.gameObject.tag == "Missile" || buttonPress.gameObject.tag == "Car")
        {
            if (turret.active == false)
            {
                turret.active = true;
            }
            else if (turret.active == true)
            {
                turret.active = false;
            }
        }
    }
}
