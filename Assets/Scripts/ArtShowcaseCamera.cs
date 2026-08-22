using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ArtShowcaseCamera : MonoBehaviour
{
	public float moveSpeed, rotationSpeed;

	public GameObject pauseMenu;




	// Update is called once per frame
	void Update()
	{
		#region camera movement

		Vector3 move = Vector3.zero;
		move += transform.forward * Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
		move += transform.right * Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
		//move += Physics.gravity * Time.deltaTime;

		this.transform.localPosition += move;


		if (Input.GetKeyDown(KeyCode.Mouse1))
		{
			Cursor.visible = false;
		}
		else if (Input.GetKeyUp(KeyCode.Mouse1))
		{
			Cursor.visible = true;
		}


		if (Input.GetKey(KeyCode.Mouse1))
		{

			//camera rotation
			Camera.main.transform.eulerAngles += new Vector3(-Input.GetAxis("Mouse Y"), Input.GetAxis("Mouse X"), 0) * rotationSpeed; ;


			if (Input.GetKey(KeyCode.E))
			{
				Camera.main.transform.position += new Vector3(0, 1, 0) * moveSpeed * Time.deltaTime;
			}
			if (Input.GetKey(KeyCode.Q))
			{
				Camera.main.transform.position -= new Vector3(0, 1, 0) * moveSpeed * Time.deltaTime;
			}

		}

		//characterController.Move(move);


		#endregion


		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Debug.Log("HERE");
			pauseMenu.SetActive(true);

		}

	}


	public void BackToMenu()
	{
		SceneManager.LoadSceneAsync(0);


	}


}