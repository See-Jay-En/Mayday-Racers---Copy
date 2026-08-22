using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_GameManager : MonoBehaviour
{
	public S_IngameUI inGameUI;
	public S_CarPosition carPosition;
	public static S_GameManager s_GM;

	public S_UIFunctionality ui;
	public S_CarPosition playerCarPosition;
	public Checkpoint[] aiCheckpointList; // Maybe doesn't need to be a list? Check again later

	public List<BasicAiCar> aiOpps = new List<BasicAiCar>(); 
	//public GameObject[] checkpoints;

	public float playerPos;
	public GameObject Player;
	public List<GameObject> aiCars = new List<GameObject>();


    public void Awake()
    {
		s_GM = this; /// This is now a singleton don't remove this k tnx need this for AI checkpoint tracking 

		// needs to load/reload singleton for each scene load. instantiate + destroy blah blah 
	}

	//Updating player tracker
	public void UpdatePosition()
	{
		/* Rod's code (didnt want to delete it) reimplement as needed
		Debug.Log(aiOpps.Count);
		playerPos  = aiOpps.Count + 1;
		for (int i = 0; i < aiOpps.Count; i++)
		{
			if (carPosition.lapNum > aiOpps[i].aiLapNum)
			{
				playerPos += 1;
				//inGameUI.positionTracker.text = "1st";
				//Player is first

			}
			else if(carPosition.lapNum == aiOpps[i].aiLapNum)
			{
				if (carPosition.checkpointNum > aiOpps[i].aiCheckpointNum)
				{
					playerPos = +1;
					//inGameUI.positionTracker.text = "1st";
                    //Player is first

                }
                else if (carPosition.checkpointNum < aiOpps[i].aiCheckpointNum)
				{
					//Player is second
					//inGameUI.positionTracker.text = "2nd";

				}

				else if (carPosition.checkpointNum == aiOpps[i].aiCheckpointNum && carPosition.lapNum == aiOpps[i].aiLapNum)
				{
					GameObject nextChecpoint = carPosition.nextCheckPoint;

					float playDist = Vector3.Distance(carPosition.transform.position, nextChecpoint.transform.position);
					float botDist = Vector3.Distance(aiOpps[i].transform.position, nextChecpoint.transform.position);

					if (playDist < botDist)
					{
						playerPos += 1;

					}


				}
				//Add a function that if they are the same checkpoint lap, see who is closest to the next lap
			}

		}


        inGameUI.positionTracker.text = playerPos+"";
		*/

		//Charles' code
		// playerPos = aiOpps[] + 1;
		for (int i = 0; i < aiOpps.Count; i++)
		{
			if (playerCarPosition.lapNum > aiOpps[i].aiLapNum)
			{
				playerPos += 1;
			}
			else if (playerCarPosition.lapNum == aiOpps[i].aiLapNum)
			{
				if (playerCarPosition.checkpointNum > aiOpps[i].aiCheckpointNum)
				{
					playerPos = +1;


				}
				else if (playerCarPosition.checkpointNum == aiOpps[i].aiCheckpointNum)
				{
					//Vector 3 to check who's the closest to the next checkpoint and update it

				}
			}
		}

	}

	public void Freeze(bool active)
	{
		//Player.transform.GetChild(1).GetComponent<Rigidbody>().constraints = constraints;
		Player.transform.GetChild(0).GetComponent<Controller>().enabled = active;

		for (int i = 0; i < aiCars.Count; i++)
		{
			aiCars[i].transform.GetChild(0).GetComponent<Controller>().enabled = active;

		}

	}




}
