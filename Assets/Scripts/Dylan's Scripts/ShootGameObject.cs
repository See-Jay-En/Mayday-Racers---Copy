using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ShootGameObject : MonoBehaviour
{
    // game object prefabs
    [Header("Prefabs")]
    public GameObject missilePrefab;
    // prefabs made private as mortar and logbowler arent being used
    private GameObject logPrefab;
    private Rigidbody logBody;
    private GameObject explosionPrefab;
    public GameObject targetPrefab;

    // spawn positions for projectiles
    [Header("Spawn Positions")]
    public GameObject spawnPosition;
    public GameObject spawnPosition2;

    // targeting game objects
    [Header("Targeting")]
    public GameObject missileGoUpPosition;
    public GameObject noAimTarget;
    // game object made private as mortar not being used
    private GameObject mortarTargetPosition;

    private bool loaded = true;
    public bool coolDown = false;

    // replace variables with reference to scriptable object variables when done
    [Header("Stats")]
    public float speed = 50f;
    public int reloadTime = 500;
    // public float range;
    // public float damage;
    public float currentMissiles;
    public float maxMissiles = 3;

    // homingWeaponSpeed = 20 mortarSpeed = 50 logBowlerSpeed = 2000

    // these variables will be replaced with a reference to the name
    [Header("Weapon Type")]
    public bool homingWeapon = true;
    // bools made private as mortar and logbowler not being used
    private bool mortar = false;
    private bool logBowler = false;
    public bool turret = false;

    [Header("Misc")]
    // lock on system
    public LockOnAim weaponAimer;

    public bool shoot = false;

    void Start()
    {
        Debug.Log(transform.parent.root.name);
		//if (transform.parent.parent.parent.parent.parent.parent.name != "Player")
		if (transform.parent.root.name != "Player")
        {
			this.enabled = false;
			
        }

        currentMissiles = maxMissiles;
    }

    void Update()
    {
        // put ammo variable here
        if (currentMissiles > 0)
        {
            loaded = true;
        }
        else
        {
            loaded = false;
        }
        if (Input.GetButtonDown("Shoot1") && loaded == true && turret == false && coolDown == false)
        {
            shoot = true;
            currentMissiles = currentMissiles - 1;
        }

        if (shoot  == true)
        {
            coolDown = true;
            if (homingWeapon == true)
            {
                // spawn missile
                GameObject missile = Instantiate(missilePrefab, spawnPosition.transform.position, spawnPosition.transform.rotation);
                // spawns location for missile to got to
                GameObject missileGUP = Instantiate(targetPrefab, missileGoUpPosition.transform.position, targetPrefab.transform.rotation);
                StartCoroutine(MissileGoUp(missile, missileGUP));
                StartCoroutine(Reload(reloadTime));
                shoot = false;
            }

            if (mortar == true)
            {
                // spawn missile
                GameObject missile = Instantiate(missilePrefab, spawnPosition.transform.position, missilePrefab.transform.rotation);
                // spawn new target (stops missile from changing its end position)
                GameObject mortarTarget = Instantiate(targetPrefab, mortarTargetPosition.transform.position, targetPrefab.transform.rotation);
                StartCoroutine(SendMortar(missile, mortarTarget));
                StartCoroutine(Reload(reloadTime));
                shoot = false;
            }

            if (logBowler == true)
            {
                // spawn log
                GameObject log = Instantiate(logPrefab, spawnPosition2.transform.position, logPrefab.transform.rotation);
                // log look forward
                log.transform.LookAt(mortarTargetPosition.transform);
                log.transform.Rotate(0, 0, 90);
                logBody = log.GetComponent<Rigidbody>();
                logBody.AddForce(transform.forward * speed);
                StartCoroutine(SendLog(log));
                StartCoroutine(Reload(reloadTime));
                shoot = false;
            }
        }

        if (currentMissiles > maxMissiles)
        {
            currentMissiles = maxMissiles;
        }

    }
    
    // Homing Missile coroutines
    //

    public IEnumerator MissileGoUp(GameObject missile, GameObject target)
    {
        while (Vector3.Distance(target.transform.position, missile.transform.position) > 2f)
        {
            //moves towards target
            missile.transform.position += (target.transform.position - missile.transform.position).normalized * (speed/2) * Time.deltaTime;
            yield return null;
        }
        Destroy(target);
        SendMissile(missile);
    }

    // void used to determine how the missile acts, if it shoots forward or homes depends on whether the player has locked on to the target
    public void SendMissile(GameObject missile)
    {
        if (weaponAimer.lockStatus == true)
        {
            // missile look at target
            missile.transform.LookAt(weaponAimer.missileTarget.transform);
            StartCoroutine(SendHoming(missile, weaponAimer.missileTarget));
        }
        else
        {
            // missile looks a little bit down so it still has a chance of hitting someone
            missile.transform.LookAt(noAimTarget.transform);
            StartCoroutine(NoHoming(missile));
        }
    }

    public IEnumerator SendHoming(GameObject missile, GameObject target)
    {
        float acceleration = 0f;
        while (Vector3.Distance(target.transform.position, missile.transform.position) > 0.3f)
        {
            //send missile to lock on target
            if (missile != null)
            {
                missile.transform.position += (target.transform.position - missile.transform.position).normalized * (speed + acceleration) * Time.deltaTime;
                missile.transform.LookAt(target.transform);
                acceleration += 1f;
            }
            yield return null;
        }
        Destroy(missile);
    }

    public IEnumerator NoHoming(GameObject missile)
    {
        int count = 0;
        float acceleration = 0f;
        while (count < 500)
        {
            //send missile to forward 
            if (missile != null)
            {
                missile.transform.position += missile.transform.forward * (speed + acceleration) * Time.deltaTime;
                acceleration += 1f;
                count++;
            }
            yield return null;
        }
        Destroy(missile);

    }

    //
    //

    public IEnumerator SendMortar(GameObject missile, GameObject target)
    {
        float upwardVelocity = 0.05f;
        int count = 0;
        while (Vector3.Distance(target.transform.position, missile.transform.position) > 2f)
        {
            //moves towards target
            missile.transform.position += (target.transform.position - missile.transform.position).normalized * speed * Time.deltaTime;
            //moves up then down to simulate gravity
            missile.transform.position += new Vector3(0f, upwardVelocity, 0f);
            // 'gravity' effect
            upwardVelocity -= 0.0005f;
            //ocasionally mortar will miss its target this cleans it up
            // will probably change this with a ground collsion
            count++;
            if (count == 4000)
            {
                Debug.Log("misfire");
                break;
            }
            yield return null;
        }
        // cleans up
        GameObject explosion = Instantiate(explosionPrefab, missile.transform.position, explosionPrefab.transform.rotation);
        Destroy(missile);
        Destroy(target);
        yield return new WaitForSeconds(0.1f);
        Destroy (explosion);
    }

    public IEnumerator SendLog(GameObject log)
    {
        int count = 0;
        while (count < 4000)
        {
            count++;
            yield return null;
        }
        // cleans up
        Destroy(log);
    }

    // Waits for a period before allowing the player to fire again
    public IEnumerator Reload(int reloadTime)
    {
        bool reload = true;
        float targetTime = reloadTime;
        while (reload == true)
        {
            targetTime -= Time.deltaTime;
            if (targetTime <= 0.0f)
            {
                break;
            }
            yield return null;
        }
        coolDown = false;
        reload = false;
    }
}
