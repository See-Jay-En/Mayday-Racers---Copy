using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretOld : MonoBehaviour
{
    // this is a recycled version of Charlie's RaycastShoot script tweaked for turrets
    [SerializeField]
    SO_WeaponData thisWeaponData;

    private LineRenderer lineRenderer;

    bool shooting = false;

    public int count;

    Vector3 endPosition;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.positionCount = 2;
    }

    void Update()
    {
        lineRenderer.SetPosition(0, gameObject.transform.position);

        count += 1;

        if (count > 1000)
        {
            StartCoroutine(Fire());
            lineRenderer.enabled = true;
            shooting = true;
            if (count > 1200)
            {
                StopCoroutine(Fire());
                lineRenderer.enabled = false;
                shooting = false;
                count = 0;
            }
        }
    }

    IEnumerator Fire()
    {
        lineRenderer.enabled = true;
        RaycastHit hit;
        for (int i = 0; i < thisWeaponData.burstSize; i++)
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
                    hit.transform.gameObject.GetComponent<Target>().health = hit.transform.gameObject.GetComponent<Target>().health - thisWeaponData.dmgPerBullet;
                }
            }
            lineRenderer.SetPosition(1, endPosition);
            yield return new WaitForSeconds(thisWeaponData.burstDelay);
        }
        lineRenderer.enabled = false;
        yield return new WaitForSeconds(thisWeaponData.fireDelay);
        //StartCoroutine(Cooldown());
        if (shooting)
        {
            //yield return new WaitForSeconds(thisWeaponData.fireDelay);
            StartCoroutine(Fire());
        }
        else
        {
            yield return null;
        }

    }

}
