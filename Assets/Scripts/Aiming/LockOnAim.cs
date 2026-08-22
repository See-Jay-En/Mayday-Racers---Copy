using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//Notes:
//Currently only detects any player-tagged entities that enter the detection-range trigger in front of the vehicle, adds them to a list based on entry order. Will lock onto first player in list
//Can detect Self, since all vehicles are tagged with Player. Ensure detection trigger never touches own mesh, to prevent self-targetting.
//Future additions: actually get target-locking and time-delay working.  Current iteration is a basic test
//Each stand-in player has a single "Detection Collider" attached to it - only this object is tagged as Player. Maybe use car body-collider as detector?
//Detection-trigger is stand-in. Recommend replace with a mesh collider. Custom cone-shaped mesh?


public class LockOnAim : MonoBehaviour
{

	public bool mapTurret;

	public SO_WeaponData thisWeaponData;
	//The AI image used for the delayed target-lock - will be visible, aims and changes colour based on lock-time
	public GameObject lockReticleUI;

	//The UI image used for the target display - shows which player is currently being targeted before the lock has been established.
	public GameObject targetReticleUI;

	[SerializeField]
	RawImage lockImage;
	[SerializeField]
	List<Texture> lockTextures;


	//The gameobject used as an aiming reticle - this will get parented to the center of the vehicle being targetted.
	//Cuurrently a cube for debug, should be an Empty, will not be visible
	public GameObject aimReticle;

	//The "home point" of the reticle, used for re-parenting the aiming reticle if no target is found. Currently uses an Empty object just in front of the vehicle
	public GameObject reticleHome;

	//The rotation point of the weapon model - used for rotating the barrel of the weapon towards the targetted player
	public GameObject rotationPoint;

	//The list of detected players
	public List<GameObject> detectedPlayers = new List<GameObject>();

	//Lock-on timing variables
	int listInt; //Which list entry to select as target
	public float timeToLock = 45; // Number of frames to completely interpolate between reticle home and enmey position

	public float lockDistance; //distance from player where lock will be successful - margin of error, increase to make locking easier
	//Replaced with thisWeaponData


	float elapsedFrames = 0;
	GameObject lockedTarget;
	bool isLocked = false;
	GameObject currentTarget;

	//The variables sent to the Weapon-Fire and Missile Scripts
	public GameObject missileTarget;
	public bool lockStatus;


	//UI variables
	Camera mCamera;
	private RectTransform lrt; //RectTransform for the Lock-on Reticle UI
	private RectTransform trt; //RectTransform for the Target-Display reticle UI
	Vector2 pos;
	Color targetColor;

	public bool lockedOn;

	public Rebuild rebuild;



	//Initialisation
	void Start()
	{
		//Get Main Camera
		mCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();

		//get RectTransform of reticle and target UI
		lrt = lockReticleUI.GetComponent<RectTransform>();
		trt = targetReticleUI.GetComponent<RectTransform>();

		//Set Lock Reticle UI colour to default
		targetColor = Color.red;

		//Disable Target Reticle
		targetReticleUI.SetActive(false);

		aimReticle.transform.SetParent(reticleHome.transform);
		aimReticle.transform.localPosition = new Vector3(0, 0, 0);

	}

	//When Player enters detection trigger, add them to the list. When they leave, remove them from the list. Call Player Target Setter each time to update the current target
	void OnTriggerEnter(Collider enemy)
	{
		if (mapTurret == true)
		{
			if (enemy.gameObject.GetComponent<RespawnScript>())
			{

				lockedOn = true;
				detectedPlayers.Add(enemy.gameObject);
				Health health = enemy.GetComponent<Health>();
				health.lockOn = gameObject.GetComponent<LockOnAim>();

			}
		}
		else
		{
			if (enemy.gameObject.tag == "Car")
			{
				lockedOn = true;
				detectedPlayers.Add(enemy.gameObject);
				Health health = enemy.GetComponent<Health>();
				health.lockOn = gameObject.GetComponent<LockOnAim>();
			}
			else if (enemy.gameObject.tag == "Broken" && rebuild.fix == true)
			{
				lockedOn = true;
				detectedPlayers.Add(enemy.gameObject);
				Health health = enemy.GetComponent<Health>();
				health.lockOn = gameObject.GetComponent<LockOnAim>();
			}
		}
		SetTargettedPlayer(listInt);
	}

	void OnTriggerExit(Collider enemy)
	{
		EnemyRemove(enemy);
	}

	public void EnemyRemove(Collider enemy)
	{
		if (enemy.gameObject.tag == "Car")
		{
			lockedOn = false;
			detectedPlayers.Remove(enemy.gameObject);
		}
		else if (enemy.gameObject.tag == "Broken")
		{
			lockedOn = false;
			detectedPlayers.Remove(enemy.gameObject);
		}
		SetTargettedPlayer(listInt);
	}

	//Used for setting which player is targetted - always target first player in list, return reticle to "home" location if no target found
	void SetTargettedPlayer(int player)
	{
		if (detectedPlayers.Count != 0)
		{
			currentTarget = detectedPlayers[player];
		}
		else
		{
			currentTarget = reticleHome;
		}
	}

	void NextTarget()
	{
		if (listInt < detectedPlayers.Count-1)
		{
			listInt += 1;
			Debug.Log("Now Targetting " + listInt.ToString());
		}
		else if (listInt == detectedPlayers.Count-1)
		{
			listInt = 0;
			Debug.Log("Now Targetting " + listInt.ToString());
		}
	}


	void Update()
	{
		//Lock UI reticle to aim position
		pos = RectTransformUtility.WorldToScreenPoint(mCamera, aimReticle.transform.position);
		lrt.position = pos;

		rotationPoint.transform.LookAt(aimReticle.transform); //rotate the weapon barrel towards the aim reticle


		if (isLocked == true && currentTarget != lockedTarget) //If target is locked, but current target has changed, immediately un-lock and reset to the locking state to begin locking to the new target
		{
			Debug.LogWarning("Resetting Target");
			isLocked = false;
			elapsedFrames = 0.0f;
		}

		if (currentTarget != null && isLocked != true) //aim reticle towards enemy
		{
			Debug.Log("Aiming");
			float interpolationRatio = (float)elapsedFrames / timeToLock;
			aimReticle.transform.SetParent(null);
			aimReticle.transform.position = Vector3.Lerp(reticleHome.transform.position, currentTarget.transform.position, interpolationRatio);
			elapsedFrames += Time.deltaTime;


			if (Vector3.Distance(aimReticle.transform.position, currentTarget.transform.position) <= thisWeaponData.lockOnDistance) //If reticle is within a set distance of the player, set to the "target locked" state
			{
				isLocked = true;
				aimReticle.transform.parent = currentTarget.transform;
				aimReticle.transform.localPosition = Vector3.zero;
				Debug.LogWarning("Locked");
				lockedTarget = currentTarget;
				elapsedFrames = 0.0f;
			}
		}

		if (Input.GetKeyDown(KeyCode.B)) //Target Cycle, switch to next target - temporary input, please change
		{
			NextTarget();
			isLocked = false;
			elapsedFrames = 0;
			SetTargettedPlayer(listInt);
		}

		//UI controls - Check if there's a current target, if there is then show the target-display and lock it to the current target, if not hide the target display
		if(currentTarget != null)
		{
			targetReticleUI.SetActive(true);
			pos = RectTransformUtility.WorldToScreenPoint(mCamera, currentTarget.transform.position);
			trt.position = pos;
		}
		else
		{
			targetReticleUI.SetActive(false);
		}

		SetSendVariables();
		SetColour();

	}

	void SetSendVariables()
	{
		//Set the send-variables which can be grabbed by the weapons - used to ensure player does not lock to their own weapon if there is no available target
		if (currentTarget != null && currentTarget != reticleHome)
		{
			missileTarget = currentTarget;
		}
		else
		{
			missileTarget = null;
		}

		if (isLocked == true && currentTarget != reticleHome && currentTarget != null)
		{
			lockStatus = isLocked;
		}
		else
		{
			lockStatus = false;
		}
	}

	void SetColour()
	{
		if (isLocked == true && currentTarget != reticleHome)
		{
			lockImage.texture = lockTextures[2];
			targetColor = Color.green;
		}
		else if (currentTarget != null && currentTarget != reticleHome)
		{
			lockImage.texture = lockTextures[1];
			targetColor = Color.yellow;
		}
		else
		{
			lockImage.texture = lockTextures[0];
			targetColor = Color.red;
		}
		lockReticleUI.GetComponent<Image>().color = targetColor;
	}
}