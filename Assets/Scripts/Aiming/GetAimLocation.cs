using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetAimLocation : MonoBehaviour
{

    float fireInput;
    Camera mainCam;
    public LayerMask RaycastLayers;
    public Vector3 hitLocation;

    public float raycastDistance;

    // Start is called before the first frame update
    void Start()
    {
        mainCam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
    }

    void FixedUpdate()
    {
        Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, raycastDistance, RaycastLayers))
            {
                Debug.Log("hit");
                hitLocation = hit.point;
            }
    }

}
