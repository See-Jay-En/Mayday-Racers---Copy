using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponBase : MonoBehaviour
{

    public SO_WeaponData thisWeaponData; // Hey Charlie, use this to add shit like ammo count, fire rate etc. There's also a script called Weapon Primary. That's to divide up which weapons belong in what "slot" and/or big differences between weapons.
    // Start is called before the first frame update

    [SerializeField] LockOnAim lockOn;
    [SerializeField] Shooting weaponShooting;


    void Start()
    {
        weaponShooting.thisWeaponData = thisWeaponData;
        lockOn.thisWeaponData = thisWeaponData;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
