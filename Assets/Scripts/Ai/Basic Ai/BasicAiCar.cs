using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;

public class BasicAiCar : MonoBehaviour
{

	public NavMeshAgent agent;

	Vector3 targetPos;
	//public Transform target;
	public GameObject checkpoint;
	public int aiCheckpointNum;
	public int aiLapNum;
	public GameObject checkpointParent;


	public SplineContainer spline;



	private void Awake()
	{
		//for testing
		//SpawnCheckpoints();

		targetPos = targetPos = checkpointParent.transform.GetChild(aiCheckpointNum).position;
		agent.SetDestination(targetPos);

		//NextCheckpoint();
	}


	public void NextCheckpoint()
	{
		aiCheckpointNum += 1;

		if (aiCheckpointNum >= checkpointParent.transform.childCount)
		{
			//Debug.Log("Completed a lap");
			aiCheckpointNum = 0;
			aiLapNum += 1;
		}


		//Debug.Log("Next checkpoint "+checkpointNum);
		//target.position = spline.Spline.ToArray()[checkpoint].Position;
		//Vector3 splinePos = new Vector3(spline.Spline.ToArray()[aiCheckpointNum].Position.x, spline.Spline.ToArray()[aiCheckpointNum].Position.y / 100, spline.Spline.ToArray()[aiCheckpointNum].Position.z);
		//targetPos = spline.Spline.ToArray()[aiCheckpointNum].Position;
		//targetPos = splinePos;


		targetPos = checkpointParent.transform.GetChild(aiCheckpointNum).position;

		agent.SetDestination(targetPos);


	}

	//no longer needed
	/*
	void SpawnCheckpoints()
	{

		for (int i = 0; i < spline.Spline.ToArray().Length; i++)
		{
			Vector3 splinePos = new Vector3(spline.Spline.ToArray()[i].Position.x, spline.Spline.ToArray()[i].Position.y/100, spline.Spline.ToArray()[i].Position.z);
			//Instantiate(checkpoint,splinePos, spline.Spline.ToArray()[i].Rotation, checkpointParent.transform);
			GameObject check = Instantiate(checkpoint,splinePos, spline.Spline.ToArray()[i].Rotation, checkpointParent.transform);
			check.transform.eulerAngles = new Vector3(0, check.transform.eulerAngles.y, 0);
			//check.transform.eulerAngles = new Vector3(0, spline.Spline.ToArray()[i].TangentOut.y, 0);
			


		}
	}

	*/

}