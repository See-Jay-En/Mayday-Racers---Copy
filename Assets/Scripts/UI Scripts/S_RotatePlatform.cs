using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class S_RotatePlatform : MonoBehaviour
{

	[SerializeField]
	GameObject model;

	[SerializeField]
	float rotateSpeed, manualSpinSpeed;


	[Header("Car stuff")]
	[SerializeField]
	List<GameObject> cars = new List<GameObject>();
	[SerializeField]
	List<Vector3> carOffset = new List<Vector3>();
	[SerializeField]
	List<string> carNames = new List<string>();
	[SerializeField]
	TextMeshProUGUI carModelName;
	[SerializeField]
	List<string> carLore;
	[SerializeField]
	TextMeshProUGUI carLoreText;


	[Header("Character Stuff")]
	[SerializeField]
	List<GameObject> characters = new List<GameObject>();
	[SerializeField]
	List<string> characterNames = new List<string>();
	[SerializeField]
	TextMeshProUGUI charactersModelName;
	[SerializeField]
	List<string> characterLore;
	[SerializeField]
	TextMeshProUGUI characterLoreText;

	[Header("Ability Stuff")]
	[SerializeField]
	Texture[] abilityImages;
	[SerializeField]
	string[] abilityInfo;
	[SerializeField]
	TextMeshProUGUI abilityText;
	[SerializeField]
	RawImage abilityPic;


	[Header("Weapon Stuff")]
	[SerializeField]
	List<GameObject> lightWeapon, heavyWeapon = new List<GameObject>();
	[SerializeField]
	TextMeshProUGUI weaponModelName;

	[Header("Camera movement")]
	[SerializeField]
	List<Vector3> camPositions = new List<Vector3>();



	bool manualSpin = false;

	GameObject newModel;


	private void Awake()
	{
		//newModel = model.transform.GetChild(0).gameObject;



	}


	private void Update()
	{
		if (!manualSpin)
			transform.eulerAngles += new Vector3(0, rotateSpeed, 0) * Time.deltaTime;


		if (Input.GetKeyDown(KeyCode.Mouse0))
		{

			RaycastHit hit;
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out hit, 100))
			{
				if (hit.collider.gameObject == this.gameObject)
				{
					manualSpin = true;

				}

			}

		}

		else if (Input.GetKey(KeyCode.Mouse0) && manualSpin)
		{
			transform.eulerAngles += new Vector3(0, Input.GetAxis("Mouse X"), 0) * -manualSpinSpeed;

		}
		else if (Input.GetKeyUp(KeyCode.Mouse0))
		{
			manualSpin = false;
		}

	}

	/*
	public void ChangeCar()
	{
		Destroy(newModel);
		//Debug.Log("Change model");
		int butNum = EventSystem.current.currentSelectedGameObject.transform.GetSiblingIndex();
		//model.GetComponent<MeshFilter>().mesh = cars[butNum];
		newModel = Instantiate(cars[butNum], model.transform);
		carModelName.text = carNames[butNum];
		newModel.transform.position += carOffset[butNum];

		carLoreText.text = carLore[butNum];

	}

	public void ChangeCharacter()
	{
		Destroy(newModel);
		//Debug.Log("Change model");
		int butNum = EventSystem.current.currentSelectedGameObject.transform.GetSiblingIndex();

		//newModel = Instantiate(characters[butNum], model.transform);
		//newModel.SetActive(true);
		//charactersModelName.text = characterNames[butNum];
		//characterLoreText.text = characterLore[butNum];

		//with abilitys now
		newModel = Instantiate(characters[butNum % 2], model.transform);
		charactersModelName.text = characterNames[butNum % 2];
		characterLoreText.text = characterLore[butNum % 2];

		abilityText.text = abilityInfo[butNum / 2];
		abilityPic.texture = abilityImages[butNum / 2];




	}
	*/

	public void NextScene()
	{
		SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
	}


	//fix this stuff
	/*
	public void ChangeCam(int position)
	{

		StartCoroutine(CamMove(1, position));

	}

	IEnumerator CamMove(float moveTime, int camPos)
	{
		//carSelect.SetActive(!toWeapon);

		float timer = 0;

		Vector3 startPos = Camera.main.transform.position;


		while (timer < moveTime)
		{

			timer += Time.deltaTime;

			Camera.main.transform.position = Vector3.Lerp(startPos, camPositions[camPos], timer / moveTime);


			yield return null;
		}


		//weaponSelect.SetActive(toWeapon);
	}

	*/

}