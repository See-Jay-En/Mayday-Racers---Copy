using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spin : MonoBehaviour
{
    [Header("References")]
    public Camera cam;
    public GameObject player;
    public Controller controller;
    public GameObject empty;
    public GameObject cameraDecoy;

    float defaultSpeed, defaultMaxSpeed;

    [Header("etc")]
    public float spinTime;
    public float speedDecrease;
    public bool spill;

    void Start()
    {
        // gets speed from controller
        defaultMaxSpeed = this.gameObject.GetComponent<Controller>().maxSpeed;
        //defaultSpeed = this.gameObject.GetComponent<Controller>().accelerationForce;
    }

    void Update()
    {
        //empty stays where the player is but dosent rotate with it
        empty.transform.position = player.transform.position;
        // spill bool is activated by trigger script on the collider
        if (spill == true)
        {
            StartCoroutine(Move(cam, controller, empty, cameraDecoy));
            spill = false;
        }
    }

    IEnumerator Move(Camera cam, Controller controller, GameObject empty, GameObject cameraDecoy)
    {
		int count = 0;
		// camera is parented to empty so that it dosent rotate with the kart
		empty.transform.SetParent(null);
		cam.transform.parent = empty.transform;
		while (count < 72)
		{
			// slows down the kart
			this.gameObject.GetComponent<Controller>().maxSpeed /= (1 + speedDecrease);
			this.gameObject.GetComponent<Controller>().accelerationForce /= (1 + speedDecrease);
			// rotates the kart
			transform.Rotate(0f, 10f, 0f, Space.Self);
			count = count + 1;
			yield return new WaitForSeconds(0.01f);
		}
		// after done spinning camera and empty are reparented
		cam.transform.parent = transform;
		empty.transform.parent = transform;
		// to make sure camera is in the right place its position and rotation are set to a decoy camera empty which stays attached to the player
		cam.transform.position = cameraDecoy.transform.position;
		cam.transform.rotation = cameraDecoy.transform.rotation;
		this.gameObject.GetComponent<Controller>().maxSpeed = defaultMaxSpeed;
		this.gameObject.GetComponent<Controller>().accelerationForce = defaultSpeed;
	}
}
