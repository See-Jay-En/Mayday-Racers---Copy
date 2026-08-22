using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PartSelecting : MonoBehaviour
{

	public float toKartTime;
	public GameObject kartCam;


	public GameObject characterView, kartView;
	public List<Model> characterModels,kartModels;	

	[Header("Abilitys")]
	//public List<string> abilityNames;
	public List<string> abilityDescriptions;


	[Header("Ui sections")]
	public TextMeshProUGUI characterName;
	public TextMeshProUGUI characterLore;
	public TextMeshProUGUI kartname,kartLore;
	public TextMeshProUGUI abilityName;
	public TextMeshProUGUI abilityInfo;


	public Transform model;

	GameObject cam;


	private void Awake()
	{
		model = characterView.transform.GetChild(0);

		cam = Camera.main.gameObject;

		S_CrossSave.boostAbility = true;

	}


	public void ChangeCharacter()
	{
		int butNum = EventSystem.current.currentSelectedGameObject.transform.GetSiblingIndex();

		Destroy(model.GetChild(0).gameObject);

		Instantiate(characterModels[butNum].model,model);

		characterName.text = characterModels[butNum].modelName;
		characterLore.text = characterModels[butNum].modelLore;

	}

	public void AbilityChange()
	{

		int butNum = EventSystem.current.currentSelectedGameObject.transform.GetSiblingIndex();
		//boost oil wall
		if (butNum == 0)
		{
			S_CrossSave.boostAbility = true;
			S_CrossSave.oilAbility = false;
			S_CrossSave.wallAbility = false;
		}
		else if (butNum == 1)
		{
			S_CrossSave.boostAbility = false;
			S_CrossSave.oilAbility = true;
			S_CrossSave.wallAbility = false;
		}
		else
		{
			S_CrossSave.boostAbility = false;
			S_CrossSave.oilAbility = false;
			S_CrossSave.wallAbility = true;
		}

		abilityName.text = EventSystem.current.currentSelectedGameObject.name+":";
		abilityInfo.text = abilityDescriptions[butNum];

	}


	public void ChangeKart()
	{
		int butNum = EventSystem.current.currentSelectedGameObject.transform.GetSiblingIndex();

		Destroy(model.GetChild(0).gameObject);

		Instantiate(kartModels[butNum].model, model);

		kartname.text = kartModels[butNum].modelName;
		kartLore.text = kartModels[butNum].modelLore;

	}


	public void ToKart()
	{
		StartCoroutine(MoveToKartPos());
		model = kartView.transform.GetChild(0);
		characterView.SetActive(false);
		kartView.SetActive(true);

		ChangeKart();
	}


	public IEnumerator MoveToKartPos()
	{
		Vector3 startPos = cam.transform.position;
		Vector3 endPos = kartCam.transform.position;
		Vector3 startAng = cam.transform.eulerAngles;
		Vector3 endAng = kartCam.transform.eulerAngles;

		float timer = 0;
		while (timer < toKartTime)
		{

			cam.transform.position = Vector3.Lerp(startPos, endPos, timer / toKartTime);
			cam.transform.eulerAngles = Vector3.Lerp(startAng, endAng, timer / toKartTime);

			timer += Time.deltaTime;

			yield return null;

		}

	}




}

[System.Serializable]
public class Model
{
	public GameObject model;
	public string modelName;
	public string modelLore;

}


