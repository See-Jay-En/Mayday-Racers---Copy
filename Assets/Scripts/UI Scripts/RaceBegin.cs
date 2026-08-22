using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RaceBegin : MonoBehaviour
{
	[Header("info")]
	public List<Texture> abilityTextures;

	[Header("Components")]
	public RawImage abilityImg;

	
	public SpeedBoostAbility boostAbility;
	public OilSpill oilspillAbility;
	public Rebuild rebuildAbility;





	private void Awake()
	{



		//setting the abilities active or not
		if (S_CrossSave.boostAbility == true)
		{
			abilityImg.texture = abilityTextures[0];
			boostAbility.enabled = true;

		}
		else if (S_CrossSave.oilAbility == true)
		{
			abilityImg.texture = abilityTextures[1];
			oilspillAbility.enabled = true;
		}
		else
		{
			abilityImg.texture = abilityTextures[2];
			rebuildAbility.enabled = true;
		}

	}





}