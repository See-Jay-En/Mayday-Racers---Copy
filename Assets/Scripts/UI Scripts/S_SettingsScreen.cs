using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class S_SettingsScreen : MonoBehaviour
{

	public Slider volumeSlider;
	public AudioMixer mixer;


	private void OnEnable()
	{

		//load settinsg from crossSave

		volumeSlider.value = S_CrossSave.volumeValue;

		VolumeChange(volumeSlider);

	}



	public void VolumeChange(Slider slider)
	{
		S_CrossSave.volumeValue = slider.value;

		//change volume

		//AudioMixerGroup
		//mixer.v 
	}





}