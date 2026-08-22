using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_Particles : MonoBehaviour
{

	public ParticleSystem particles;

	public bool isDrifting;

	public float[] driftTimes = new float[3];

	public float driftTime;


	Material material;

	private void Awake()
	{
		material = GetComponent<ParticleSystemRenderer>().material;
		particles.Play();
	}

	// Update is called once per frame
	[System.Obsolete]
	void Update()
	{
		if (isDrifting == true)
		{
			driftTime += Time.deltaTime;
			//changes colour based on what ranges its between
			//particles.Play();
			if (driftTime > driftTimes[0] && driftTime < driftTimes[1])
			{
				//particles.Play();
				material.color = Color.red;
				particles.maxParticles = 100;
			}
			else if (driftTime > driftTimes[1] && driftTime < driftTimes[2])
				material.color = Color.yellow;
			else if(driftTime > driftTimes[2])
				material.color = Color.blue;
			
		}
		else
		{
			driftTime = 0;
			//particles.Pause();
			//particles.Stop();
			particles.maxParticles = 0;
			//particles.


		}







	}
}
