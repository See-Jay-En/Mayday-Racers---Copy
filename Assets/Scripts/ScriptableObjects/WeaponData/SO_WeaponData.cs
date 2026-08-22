using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenuAttribute(fileName = "SO_Weapon_Data", menuName = "ScriptableObjects/WeaponData", order = 1)]


public class SO_WeaponData : ScriptableObject
{
    // Shooting script should pull base values from WeaponData to apply calculations without having the same value to every weapon

    [Tooltip("Weapon Spread")]
    public float verticalSpread, horizontalSpread;

    public float fireRate;
    [Tooltip("Time between shots in seconds")]
    public float fireDelay;
    [Tooltip("Weapon damage")]
    public float dmgPerBullet;
    [Tooltip("Weapon Range")]
    public float range;
    [Tooltip("How many bullets per shoot input")]
    public float burstSize;
    [Tooltip("Delay between each shot during a burst")]
    public float burstDelay;
    [Tooltip("Weapon Max Ammo")]
    public float ammoCount;
    [Tooltip("Refil Percentage (Between 0 - 1)")]
    public float refillPercentage;
    [Tooltip("")]
    public float lockOnDistance;
}
