using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Turret : MonoBehaviour
{
	public LockOnAim aimer;
	public ShootGameObject shootGO;
	public Shooting shootRS;

	private Coroutine delayCo = null;
	private bool waiting = false;

	// 2 time delays so that it waits for a shorter time on its first shoot, the second is public so that designers can tweak it if they like
	private float actualTimeDelay = 0.1f;
	public float timeDelay = 0.5f;

	public bool active = false;

	// time it takes for the turret to become inactive
	public float deactivateCooldown = 30f;
	private bool cooldown = false;



	private void OnEnable()
	{
		//if (cooldown == false && active == true)
		if (cooldown == false)
		{
			StartCoroutine(DeactivateCooldown());
		}

	}

	void Update()
	{
		if (active == true)
		{
			if (aimer.lockedOn == true && waiting == false)
			{
				delayCo = StartCoroutine(DelayedShooting());
				waiting = true;
			}
			if (delayCo == null && waiting == true)
			{
				shootGO.shoot = true;
				waiting = false;
			}
		}

	}

	public IEnumerator DelayedShooting()
	{
		yield return new WaitForSeconds(actualTimeDelay);
		actualTimeDelay = timeDelay;
		delayCo = null;
	}

	public IEnumerator DeactivateCooldown()
	{
		cooldown = true;
		yield return new WaitForSeconds(deactivateCooldown);
		active = false;
		cooldown = false;
	}
}
