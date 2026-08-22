using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class KartManager : MonoBehaviour
{

    [SerializeField]
    List<KartMain> kartList; //List of Players AND Ai

    public List<WeaponBase> weaponList; // Should contain *all* of the weapons in the game, which includes automatic assignment of the Shooting and LockOnAim scripts.


    bool choiceConfirm; // REPLACE ME WITH SCREENSELECTION METHOD/BUTTONS
    public static KartManager thisKartManager; // This is a singleton so all scripts can reference it without mentioning it in code. Look at Controller.CS line
    public GameObject chosenKart;
    int chosenKartIndex;


    void Start()
    {
        if (thisKartManager == null)
        {
            thisKartManager = this; // This is a singleton so all scripts can reference it without mentioning it in code. Look at Controller.CS line
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void PlayerKartChoice()
    {
        if (choiceConfirm == true) // Confirm as in "Are you sure you wanna choose this kart?"
        {
            // chosenKart = kartList[chosenKartIndex];
        }
    }



}
