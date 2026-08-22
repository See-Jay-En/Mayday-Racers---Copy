using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AbilityManager : MonoBehaviour
{

	public Image abilityBar;

	public float chargeTime;

	public bool ready;

	

	public void Used()
	{
		abilityBar.fillAmount = 0;
		StartCoroutine(Charge());

	}





	IEnumerator Charge()
	{
		ready = false;
		float timer = 0;
		while (timer < chargeTime)
		{
			timer += Time.deltaTime;

			abilityBar.fillAmount = timer / chargeTime;

			yield return null;
		}
		ready = true;
	}



}
