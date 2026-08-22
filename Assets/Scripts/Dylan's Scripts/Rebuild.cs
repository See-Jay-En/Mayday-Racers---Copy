using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rebuild : MonoBehaviour
{
    public bool fix = true;
    public GameObject curWall;
    private Collider curCollider;

    // line renderer variables
    private LineRenderer lr;
    public LockOnAim aimer;
    public Transform gunTip;

    AbilityManager abilityManager;

    // gets the objects line renderer
    private void Awake()
    {
        abilityManager = GetComponent<AbilityManager>();
        lr = GetComponent<LineRenderer>();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Q))
        {
            if (curWall != null)
            {
                // reinstates the object and everything attached to it
                curWall.GetComponent<MeshRenderer>().enabled = true;
                Renderer[] rs = curWall.GetComponentsInChildren<Renderer>();
                foreach (Renderer r in rs)
                    r.enabled = true;
                curCollider = curWall.GetComponent<Collider>();
                curCollider.isTrigger = false;
                curWall.tag = "Car";
                curWall = null;
            }
            else if (curWall == null && aimer.missileTarget != null)
            {
                if (aimer.missileTarget.tag == "Broken")
                {
                    RaycastHit hit;
                    // sets the beginning and end positions of the laser
                    lr.SetPosition(0, gunTip.position);
                    lr.SetPosition(1, aimer.missileTarget.transform.position);
                    lr.widthMultiplier = 0.5f;
                    StartCoroutine(ShootLaser());
                    // sets the current fixable wall as the hit object
                    curWall = aimer.missileTarget;
                }
            }
        }
    }

    // Activates the laser
    IEnumerator ShootLaser()
    {
        lr.enabled = true;
        yield return new WaitForSeconds(0.5f);
        lr.enabled = false;
    }

    /*
    void OnTriggerEnter(Collider broken)
    {
        if (broken.gameObject.tag == "Broken")
        {
            curWall = broken.gameObject;
        }
    }
    */
}
