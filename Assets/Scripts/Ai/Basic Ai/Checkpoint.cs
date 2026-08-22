using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{

	public int checkpointNum;

	public bool mainRoute;

	public Checkpoint comparePoint;

	void OnValidate()
	{
		//remove when add shortcuts

		if (mainRoute == true)
		{
			checkpointNum = transform.GetSiblingIndex();


			this.name = "Checkpoint (" + checkpointNum + ")";

		}
		else
		{
			checkpointNum = comparePoint.checkpointNum;
			this.name = "Shortcut (" + checkpointNum + ")";

		}

	}

	void OnTriggerEnter(Collider other)
	{

		if (other.gameObject.CompareTag("Car")) // Needs testing. Works for player controller rn. 
		{

			//if ai
			if (other.transform.parent.GetChild(0).GetComponent<AIController>())
			{
				AIController controller = other.transform.parent.GetChild(0).GetComponent<AIController>();
				if (controller.aiCheckpointNum == checkpointNum)
				{
					controller.enteringCheckpoint = true;
                    controller.NextCheckpoint();
				}
			}
			//if player (maybe ai too)
			if (other.GetComponent<S_CarPosition>())
			{
				if (other.GetComponent<S_CarPosition>().checkpointNum == checkpointNum)
				{
					other.GetComponent<S_CarPosition>().CheckpointReached(this.gameObject);
				}
			}

		}

	}
	void OnTriggerExit(Collider other)
	{
		if (other.gameObject.CompareTag("Car")) // Needs testing. Works for player controller rn. 
		{

			//if ai
			if (other.transform.parent.GetChild(0).GetComponent<AIController>())
			{
				AIController controller = other.transform.parent.GetChild(0).GetComponent<AIController>();
                controller.StartCoroutine(controller.WaitTurn());
                controller.enteringCheckpoint = false;
			}
		}
	}
}