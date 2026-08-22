using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System;
using JetBrains.Annotations;
using UnityEngine.Android;
using UnityEngine.Rendering;
using static UnityEngine.GraphicsBuffer;
using Unity.VisualScripting;
using static UnityEngine.ParticleSystem;

public class S_IngameUI : MonoBehaviour
{
	//Script references 
	public Shooting lightShooting;
	public ShootGameObject heavyShooting;
	public AbilityManager abilityManager;

	//Object references
	public TextMeshProUGUI speedometerT;
	public TextMeshProUGUI positionTracker;
	public TextMeshProUGUI countDownT;
	public TextMeshProUGUI timerT;
	public Rigidbody rb;

	//Menu references
	public GameObject pauseMenuC;
	public GameObject playerHudc;
	public GameObject aimingHudC;

	//Ammo counter
	public GameObject hvyAmmoCounter;
	public GameObject smlAmmoCounter;
	public GameObject[] heavyBulletImgs;
	public GameObject[] smallBulletImgs;
	public float heavyAmmoCount;
	public float smallAmmoCount;
	private float maxheavyAmmoCount = 8;
    private float maxsmallAmmoCount = 4;

	//Variables
	public float speed;
	public bool isPaused;

	float timer;
	Coroutine timerCoroutine;

	private void Start()
	{
		smallAmmoCount = lightShooting.maxAmmo;
		heavyAmmoCount = heavyShooting.maxMissiles;

		countDownT.enabled = true;
		aimingHudC.SetActive(false);
		StartCoroutine(StartCountdown(5));
	}

	public void Update()
	{
		ShootingHeavy();
		ShootingLight();
		speed = rb.velocity.magnitude;
		float newSpeed = (float)speed;
		newSpeed = Mathf.Round(newSpeed);
		speedometerT.text = newSpeed.ToString();


		if (Input.GetKeyDown(KeyCode.Escape))
		{
			isPaused = !isPaused;
			Debug.Log(isPaused);
			if (isPaused)
			{
				PauseGame();
			}
			else
			{
				ResumeGame();
			}
		}

	}


	public void AmmoResupply()
	{
		heavyAmmoCount = maxheavyAmmoCount;
		smallAmmoCount = maxsmallAmmoCount;
		
        heavyShooting.currentMissiles = heavyShooting.maxMissiles;
        lightShooting.currentAmmo = lightShooting.maxAmmo;

        for (int i = 0; i < heavyShooting.currentMissiles; i++)
		{
			Debug.LogWarning(heavyShooting.currentMissiles);
			heavyBulletImgs[i].gameObject.SetActive(true);
		}
		for (int i = 0; i < lightShooting.currentAmmo; i++)
		{
			smallBulletImgs[i].gameObject.SetActive(true);
		}


    }

	public void ShootingHeavy()
	{
		if (Input.GetKeyDown(KeyCode.E) && heavyShooting.currentMissiles > 0 && heavyShooting.coolDown == false)
		{
			heavyBulletImgs[(int)heavyShooting.currentMissiles - 1].SetActive(false);
			heavyAmmoCount--; 
		}
	}

	public void ShootingLight()
	{
		if (Input.GetKeyDown(KeyCode.F) && lightShooting.currentAmmo > 0)
		{
			lightShooting.Fire();
			lightShooting.shooting = true;
			smallBulletImgs[(int)lightShooting.currentAmmo - 1].SetActive(false);
			smallAmmoCount--;
		
		}
	}
	public void PauseGame()
	{
		pauseMenuC.SetActive(true);
		playerHudc.SetActive(false);
		Time.timeScale = 0;

	}

	public void ResumeGame()
	{
		Time.timeScale = 1;
		pauseMenuC.SetActive(false);
		playerHudc.SetActive(true);
	}



	IEnumerator StartCountdown(float count)
	{

		heavyShooting.enabled = false;

		S_GameManager.s_GM.Freeze(false);


		while (count >= 1f)
		{

			count -= Time.deltaTime;
			countDownT.text = ((int)count).ToString();


			yield return null;

		}

		countDownT.text = "GO";

		S_GameManager.s_GM.Freeze(true);

		abilityManager.Used();

		timerCoroutine = StartCoroutine(Timer());
		while (count > 0)
		{
			count -= Time.deltaTime;
			yield return null;
		}
		countDownT.enabled = false;
		aimingHudC.SetActive(true);

		heavyShooting.enabled = true;

	}

	IEnumerator Timer()
	{
		while (true)
		{
			timer += Time.deltaTime;
			TimeSpan timerText = TimeSpan.FromSeconds(timer);
			timerT.text = timerText.ToString(@"mm\:ss\:ff");
			yield return null;

		}
	}

}
