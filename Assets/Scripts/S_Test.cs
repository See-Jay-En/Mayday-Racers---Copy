using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_Test : MonoBehaviour
{

	public bool now;

	public List<GameObject> checkpoints;

	public GameObject currentTarget;


	
	private void Update()
	{
		if(now)
		{
			now = false;
			Move();

		}
	}


	private void Move()
	{

		Vector3 forward = transform.TransformDirection(Vector3.forward);
		Vector3 toOther = Vector3.Normalize(currentTarget.transform.position - transform.position);

		if (Vector3.Dot(forward, toOther) < 0)
		{


		}

		Vector3 right = transform.TransformDirection(Vector3.right);

		if (Vector3.Dot(right, toOther) < 0)
		{


		}

		Vector3 final = transform.position + new Vector3(Vector3.Dot(right, toOther),0, Vector3.Dot(forward, toOther))*5;

		Debug.DrawLine(transform.position, final, Color.red);

	}

}
