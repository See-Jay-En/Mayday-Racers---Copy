using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class OilSpill : MonoBehaviour
{
    // scene variables
    public GameObject spawnObjectPrefab;
    public GameObject spawnPosition;

    AbilityManager abilityManager;

    //cooldown variables
    public float maxCooldown = 15f;
    public float cooldown = 15f;
    public bool ready = true;
    public float destroyCooldown = 100f;

	private void Awake()
	{
        abilityManager = GetComponent<AbilityManager>();
        abilityManager.chargeTime = maxCooldown;



	}

	void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (abilityManager.ready == true)
            {
                // spawns game object
                GameObject oil = Instantiate(spawnObjectPrefab, spawnPosition.transform.position, spawnPosition.transform.rotation);
                cooldown = 0;
                //StartCoroutine(Cooldown());
                abilityManager.Used();
                StartCoroutine(WaitDestroy(oil));
            }
        }
    }

    IEnumerator Cooldown()
    {
        ready = false;
        while (cooldown < maxCooldown)
        {
            yield return new WaitForSeconds(0.1f);
            cooldown += 0.1f;
        }
        ready = true;
    }

    IEnumerator WaitDestroy(GameObject oil)
    {
        yield return new WaitForSeconds(destroyCooldown);
        Destroy(oil);
    }
}
