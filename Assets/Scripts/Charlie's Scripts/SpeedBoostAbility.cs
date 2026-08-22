using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedBoostAbility : MonoBehaviour
{
    public float cooldown, duration;

    [Tooltip("Percentage increase  0 - 1  (e.g 0.2 = 20%)")]
    public float speedIncrease;


    AbilityManager abilityManager;

    bool isCooldown;

    float defaultSpeed, defaultMaxSpeed;


	private void Awake()
	{
        abilityManager = GetComponent<AbilityManager>();
        abilityManager.chargeTime = cooldown;


	}

	private void Start()
    {
        defaultMaxSpeed = this.gameObject.GetComponent<Controller>().maxSpeed;
        //defaultSpeed = this.gameObject.GetComponent<Controller>().accelerationForce;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && abilityManager.ready)
        {
            abilityManager.ready = false;
            abilityManager.abilityBar.fillAmount = 0;
            StartCoroutine(SpeedBoost());
            
        }
    }

    IEnumerator SpeedBoost()
    {

        this.gameObject.GetComponent<Controller>().maxSpeed *= (1 + speedIncrease);
        //this.gameObject.GetComponent<Controller>().accelerationForce *= (1 + speedIncrease);
        isCooldown = true;
        //StartCoroutine(Cooldown());
        yield return new WaitForSeconds(duration);
        this.gameObject.GetComponent<Controller>().maxSpeed = defaultMaxSpeed;
        //this.gameObject.GetComponent<Controller>().accelerationForce = defaultSpeed;
        yield return null;
        abilityManager.Used();
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(cooldown + duration);
        isCooldown = false;
    }
}
