using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class KartMain : MonoBehaviour
{
    [SerializeField]
    SO_WeaponData weaponData;

    Controller thisController;
    Shooting thisShooting;
    LockOnAim thisLockOn;
    public int kartHP;

    public LineRenderer lineRender;

    [SerializeField]
    stateType thisDriver;

    // Start is called before the first frame update
    void Awake()
    {

        this.AddComponent<Controller>();
        this.AddComponent<Shooting>();
        this.AddComponent<LockOnAim>();

        thisController = GetComponent<Controller>();
        thisShooting = GetComponent<Shooting>();
        thisLockOn = GetComponent<LockOnAim>();
        thisShooting.thisWeaponData = weaponData;
        thisLockOn.thisWeaponData = weaponData;
        thisShooting.lineRenderer = lineRender;
    }

    void LockOnAimAssignValues()
    {
        // thisLockOn.lockReticleUI =   ASSIGN LOCKONRETICLE
        // Need references to Lock, Target, Aim, Reticle Home & Rotation Point.
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
