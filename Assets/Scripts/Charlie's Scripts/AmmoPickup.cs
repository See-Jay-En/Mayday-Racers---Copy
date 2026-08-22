using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public GameObject lightGun;
    public GameObject heavyGun;
    public S_IngameUI gameUI;

    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.tag == "Start")
        {
            // lightGun.GetComponent<Shooting>().currentAmmo = lightGun.GetComponent<Shooting>().maxAmmo / 2;
            //heavyGun.GetComponent<ShootGameObject>.currentMissiles = heavyGun.GetComponent<ShootGameObject>.maxMissiles;
        }

        if (other.transform.tag == "Ammo")
        {
            Debug.LogWarning("Reload");
            gameUI.AmmoResupply();
        }
    }
}
