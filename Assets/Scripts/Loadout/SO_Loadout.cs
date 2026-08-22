using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenuAttribute(fileName = "SO_Loadout_Data", menuName = "ScriptableObjects/Loadout", order = 1)]
public class SO_Loadout : ScriptableObject
// Start is called before the first frame update
{
    [SerializeField]
    SO_Kart thisKartModel;


    public WeaponBase thisMainWeapon; // Any of the weapons that inherit from WeaponBase can be used here. Go wild with the melee or burst weapons


}

