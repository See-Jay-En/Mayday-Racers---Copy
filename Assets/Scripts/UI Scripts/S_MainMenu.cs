using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class S_MainMenu : MonoBehaviour
{


	[SerializeField]
	GameObject cam;


	[SerializeField]
	float swapTime;


	[SerializeField]
	List<Vector3> locations = new List<Vector3>();
	
	[SerializeField]
	List<Vector3> angles = new List<Vector3>();


	[SerializeField]
	GameObject settingsScreen,mainScreen;
	[SerializeField]
	Image transitionImage;


	[Header("Car leaving")]
	[SerializeField]
	GameObject car;
	[SerializeField]
	Vector3 carpos, carangle;
	bool leave;
	int camPos;



	private void Awake()
	{
		cam.transform.position = locations[0];
		cam.transform.eulerAngles = angles[0];

		//car.GetComponent<Animation>().;
		camPos = 0;

	}




	public void ChangeCamSpeed(float speed)
	{
		swapTime = speed;
	}

	public void SwapCamPos(int pos)
	{
		camPos = pos;
		StartCoroutine(MoveTo(locations[pos], angles[pos]));
		Debug.Log("Started");
		


	}

	public void Play()
	{
		camPos = -1;
		//car.GetComponent<Animation>().Play();
		swapTime = 1f;
		StartCoroutine(MoveTo(carpos,carangle));
		leave = true;

	}

	public void Quit()
	{
		Application.Quit();
	}

	IEnumerator MoveTo(Vector3 endPos, Vector3 endAngle)
	{

		float timer = 0;

		Vector3 startPos = cam.transform.position;
		Vector3 startAngle = cam.transform.eulerAngles;

		
		while (timer < swapTime)
		{
			timer += Time.deltaTime;

			cam.transform.position = Vector3.Lerp(startPos, endPos, timer / swapTime);
			cam.transform.eulerAngles = Vector3.Lerp(startAngle, endAngle, timer / swapTime);

			yield return null;

		}
		
		if (camPos == -1)
		{
			StartCoroutine(TransitionSlide());
		}
		else if (camPos == 0)
			mainScreen.SetActive(true);
		else if (camPos == 1)
			settingsScreen.SetActive(true);


		if (leave)
		{
			cam.transform.parent = car.transform;
			//car.GetComponent<Animation>().Play();
			Debug.Log("HERE");
		}


	}




	IEnumerator TransitionSlide()
	{
		float timer = 0;

		while (timer < 1.25f)
		{
			timer += Time.deltaTime;

			transitionImage.fillAmount = (timer / 1.25f);

			yield return null;
		}

		SceneManager.LoadSceneAsync(1);
		//Debug.Log("Next scene");
	}




}