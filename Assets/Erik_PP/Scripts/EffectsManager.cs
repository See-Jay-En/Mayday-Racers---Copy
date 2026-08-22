using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;

public class EffectsManager : MonoBehaviour
{
    //Wheels of current vehicle
    [SerializeField] private GameObject[] wheelEmitterLocations;

    //Each of the current known particle effects
    [SerializeField] private ParticleSystem sandParticles;
    [SerializeField] private ParticleSystem splashParticles;
    [SerializeField] private ParticleSystem bubbleParticles;

    //Raycast Layer Lask
    [SerializeField] private LayerMask rayLayerMask;

    private List<ParticleSystem> sandList = new List<ParticleSystem>();
    private List<ParticleSystem> splashList = new List<ParticleSystem>();
    private List<ParticleSystem> bubbleList = new List<ParticleSystem>();

    private bool sandActive;
    private bool splashActive;
    private bool bubbleActive;

    [SerializeField] Controller controller;

    private void Start()
    {
        //Instantiate one of each emitter on each linked wheel, also creating lists so each emitter type can be modified together
        foreach(var loc in wheelEmitterLocations)
        {
            var sandEmitter = Instantiate(sandParticles, loc.transform);
            sandList.Add(sandEmitter);

            var splashEmitter = Instantiate(splashParticles, loc.transform);
            splashList.Add(splashEmitter);

            var bubbleEmitter = Instantiate(bubbleParticles, loc.transform);
            bubbleList.Add(bubbleEmitter);
        }
    }


    private void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.down), out hit, Mathf.Infinity, rayLayerMask) && controller.isGrounded == true)
        {
            var tag = hit.transform.tag;

            if(tag != null)
            {
                if(tag == "Sand")
                {
                    foreach (var emitter in sandList)
                    {
                        var emission = emitter.emission;
                        emission.enabled = true;
                    }
                    foreach (var emitter in splashList)
                    {
                        var emission = emitter.emission;
                        emission.enabled = false;
                    }
                    foreach (var emitter in bubbleList)
                    {
                        var emission = emitter.emission;
                        emission.enabled = false;
                    }
                }
                else if (tag == "WaterSurface")
                {
                    foreach (var emitter in sandList)
                    {
                        var emission = emitter.emission;
                        emission.enabled = false;
                    }
                    foreach (var emitter in splashList)
                    {
                        var emission = emitter.emission;
                        emission.enabled = true;
                    }
                    foreach (var emitter in bubbleList)
                    {
                        var emission = emitter.emission;
                        emission.enabled = false;
                    }
                }

                else if (tag == "Underwater")
                {
                    foreach (var emitter in sandList)
                    {
                        var emission = emitter.emission;
                        emission.enabled = false;
                    }
                    foreach (var emitter in splashList)
                    {
                        var emission = emitter.emission;
                        emission.enabled = false;
                    }
                    foreach (var emitter in bubbleList)
                    {
                        var emission = emitter.emission;
                        emission.enabled = true;
                    }
                }
            }
        }
        //If no tag or not grounded, disable all particle emitters
        else
        {
            foreach (var emitter in sandList)
            {
                var emission = emitter.emission;
                emission.enabled = false;
            }
            foreach (var emitter in splashList)
            {
                var emission = emitter.emission;
                emission.enabled = false;
            }
            foreach (var emitter in bubbleList)
            {
                var emission = emitter.emission;
                emission.enabled = false;
            }
        }
    }
}