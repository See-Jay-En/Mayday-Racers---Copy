using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{



	[System.Serializable]
	public class CamPosInfo
	{
		public Transform camPos;
		public GameObject canvas;
		public float moveSpeed;


	}

	public List<CamPosInfo> camInfos = new List<CamPosInfo>();


	GameObject cam;

	[Header("UI Parts")]
	public Image transition;
	


	

	private void Awake()
	{
		cam = Camera.main.gameObject;


	}


	
	public void ChangeCam(int camNum)
	{
		StartCoroutine(MoveCam(camInfos[camNum]));

	}


	public void Play(float transitionTime)
	{
		Debug.Log("Play start");

		StartCoroutine(TransitionSlider(transitionTime));

	}



	IEnumerator TransitionSlider(float endTime)
	{
		float timer = 0;
		//while audio is playing
		while (timer < endTime)
		{
			timer += Time.deltaTime;

			transition.fillAmount = timer / endTime;
			yield return null;
		}


		SceneManager.LoadSceneAsync(1);


	}

	IEnumerator MoveCam(CamPosInfo posinfo)
	{
		Vector3 startPos = cam.transform.position;
		Vector3 startEul = cam.transform.eulerAngles;
		
		Vector3 endPos = posinfo.camPos.position;
		Vector3 endEul = posinfo.camPos.eulerAngles;



		float timer = 0;
		while (timer < posinfo.moveSpeed)
		{
			timer += Time.deltaTime;

			cam.transform.position = Vector3.Lerp(startPos, endPos, timer / posinfo.moveSpeed);
			cam.transform.eulerAngles = Vector3.Lerp(startEul, endEul, timer / posinfo.moveSpeed);

			yield return null;

		}


		posinfo.canvas.SetActive(true);

		
	}

}
