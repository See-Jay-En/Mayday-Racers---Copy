using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnScript : MonoBehaviour
{

	public float respawnTime;

	public bool isPlayer;
	public GameObject car, carCollider;
	public GameObject lastCheckpoint;

	bool respawnedRecently;

	public void Update()
	{

		if (Input.GetKeyDown(KeyCode.R) && isPlayer && (respawnedRecently == false))
		{

			Respawn();

		}


	}

	/// <summary>Gets called when player needs to respawn</summary>
	public void Respawn()
	{
		respawnedRecently = true;
		//resets position, rotation and stops speed to 0
		carCollider.transform.position = lastCheckpoint.transform.position + new Vector3(0, 1, 0);
		car.transform.eulerAngles = new Vector3(0, lastCheckpoint.transform.eulerAngles.y, 0);// lastCheckpoint.transform.rotation;
		carCollider.GetComponent<Rigidbody>().velocity = new Vector3(0, 0, 0);
		StartCoroutine(Respawned());

	}

	IEnumerator Respawned()
	{
		//car.GetComponent<Controller>().enabled = false;
		GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;

		float timer = 0;
		while (timer < respawnTime)
		{
			timer += Time.deltaTime;
			yield return null;

		}

		//car.GetComponent<Controller>().enabled = true;
		GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;

		respawnedRecently = false;

	}



}