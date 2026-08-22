using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Debug_FireWeaponExample : MonoBehaviour
{
    public GameObject weaponAimer;
    public string weaponAimScriptName;

    public GameObject missilePrefab;
    public string missileScriptName;

    private GameObject currentTarget;
    private bool isLocked;
    private GameObject missileInstance;

    void Update()
    {
        currentTarget = weaponAimer.GetComponent<LockOnAim>().missileTarget;
        isLocked = weaponAimer.GetComponent<LockOnAim>().lockStatus;

        if (Input.GetMouseButtonDown(0))
        {
            missileInstance = Instantiate(missilePrefab, transform.position, transform.rotation);
            missileInstance.GetComponent<DummyMissile>().currentTarget = currentTarget;
            missileInstance.GetComponent<DummyMissile>().isLocked = isLocked;
        }
    }
}
