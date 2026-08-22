using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EffectsControlScript : MonoBehaviour
{
    public RenderPipelineAsset renderAsset;

    Camera cam;

    private void OnTriggerEnter(Collider other)
    {
        if(other != null && other.gameObject.GetComponent<Camera>() != null)
        {
            Debug.Log("Camera Entered");
            cam = other.GetComponent<Camera>();

            cam.GetUniversalAdditionalCameraData().SetRenderer(1);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other != null && other.gameObject.GetComponent<Camera>() != null)
        {
            Debug.Log("Camera Exited");
            cam = other.GetComponent<Camera>();

            cam.GetUniversalAdditionalCameraData().SetRenderer(0);
        }
    }
}
