using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class KartSFX : MonoBehaviour
{

    [SerializeField] private AudioSource carHorn;
    
    [SerializeField] private AudioSource carEngine;

    [SerializeField] private GameObject kart;

    private  Controller controller;
    

    // Start is called before the first frame update
    void Start()
    {
        controller = kart.GetComponent<Controller>();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(controller.isMoving);
        if(controller.isMoving && !carEngine.isPlaying)
        {
            carEngine.Play();
        }

        else if(!controller.isMoving && carEngine.isPlaying)
        {
            carEngine.Stop();
        }

        if(Input.GetKeyDown(KeyCode.E))
        {
            carHorn.Play();
        }
    }
}
