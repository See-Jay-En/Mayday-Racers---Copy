using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    public SO_WeaponData thisWeaponData;  // Hey Designers if you wanna change the values of whatever weapon is using this script, make a new SO_WeaponData. Right click in the bottom area and go on Create -> ScriptableObjects -> SO_WeaponData. 
                                   // From there, just edit the values on your new weapon data and drag it onto the relevant GameObject with the RaycastShoot script attached
                                   



    //[Tooltip("Weapon Spread")]
    //public float vertical, horizontal = 0f;

    //[Tooltip("Time between shots in seconds")]
    //public float fireDelay = 0f;

    //[Tooltip("Weapon Range")]
    //public float range = 0f;

    //[Tooltip("How many bullets per shoot input")]
    //public float burstSize = 0f;

    //[Tooltip("Delay between each shot during a burst")]
    //public float burstDelay = 0f;                                // Transferred all these lines into the SO_WeaponData scriptable object. The below code has been edited to accommodate, but may need a once over

    private bool isCooldown = false;

    public LineRenderer lineRenderer;

    public bool shooting = false;

    public float currentAmmo = 4;
    public float maxAmmo;

    Coroutine shoot;

    Vector3 endPosition;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.positionCount = 2;

        maxAmmo = thisWeaponData.ammoCount;
        currentAmmo = thisWeaponData.ammoCount;
    }

    void Update()
    {
        lineRenderer.SetPosition(0, gameObject.transform.position);

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (currentAmmo > 0)
            {
                if (isCooldown == false)
                {
                    shoot = StartCoroutine(Fire());
                    StartCoroutine(Cooldown());
                    lineRenderer.enabled = true;
                    shooting = true;
                }
            }
        }

        if (Input.GetKeyUp(KeyCode.F))
        {
            //StopCoroutine(shoot);
            //lineRenderer.enabled = false;
            shooting = false;
        }

    }

    public IEnumerator Fire()
    {
        lineRenderer.enabled = true;
        RaycastHit hit;
        for (int i = 0; i < thisWeaponData.burstSize; i++)
        {
            if(currentAmmo > 0)
            {
                Vector3 rand = new Vector3(Random.Range(-thisWeaponData.verticalSpread, thisWeaponData.verticalSpread), Random.Range(-thisWeaponData.horizontalSpread, thisWeaponData.horizontalSpread), Random.Range(-thisWeaponData.verticalSpread, thisWeaponData.verticalSpread));
                Vector3 direction = Quaternion.Euler(rand) * this.transform.forward;
                //Gets the forward direction of object then rotates that slightly at random to create spread
                endPosition = transform.position + (thisWeaponData.range * direction);
                if (Physics.Raycast(transform.position, direction, out hit, thisWeaponData.range)) //Will eventually be used for hit location (probably through use of decals)
                {
                    endPosition = hit.point;
                    if (hit.transform.gameObject.tag == "Car")
                    {
                        hit.transform.gameObject.GetComponent<Health>().health = hit.transform.gameObject.GetComponent<Health>().health - thisWeaponData.dmgPerBullet;
                    }
                }
                lineRenderer.SetPosition(1, endPosition);
                currentAmmo -= 1;
                yield return new WaitForSeconds(thisWeaponData.burstDelay);
            }  
        }
        lineRenderer.enabled = false;
        yield return new WaitForSeconds(thisWeaponData.fireDelay);
        //StartCoroutine(Cooldown());
        if (shooting)
        {
            //yield return new WaitForSeconds(thisWeaponData.fireDelay);
            shoot = StartCoroutine(Fire());
        }
        else
        {
            yield return null;
        }
        
    }

    //Prevent the player from spamming the shoot button to fire as fast as they like
    public IEnumerator Cooldown()
    {
        isCooldown = true;
        yield return new WaitForSeconds(thisWeaponData.fireDelay);
        isCooldown = false;
    }
}
