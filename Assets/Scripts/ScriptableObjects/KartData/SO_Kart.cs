using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CreateAssetMenuAttribute(fileName = "SO_KartData", menuName = "ScriptableObjects/KartData", order = 3)]

public class SO_Kart : ScriptableObject
{
    public GameObject kartFrame;
    public GameObject wheel; // Feel free to add more or duplicate this
    public Transform kartTransform;
    int kartIndex; // For Kart Selection 

    public float maxSpeed;
    public float baseAccelerationForce, reverseForce; // Consider this to be the acceleration stat


    void Start()
    {

    }
}
