using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_GameBegin : MonoBehaviour
{
	private void Awake()
	{
		S_CrossSave.volumeValue = 0.75f;
		S_CrossSave.res = Screen.currentResolution;
	}
}