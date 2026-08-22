using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class S_CarPosition : MonoBehaviour
{
    
    public TextMeshProUGUI lapCountT;
	public TextMeshProUGUI CheckpointCountT;
    public GameObject nextCheckPoint;

    public int checkpointNum;
    public int lapNum = 0;
    
    public GameObject checkpoints;

    //list of every checkpoint in map even shortcut ones
    public List<Checkpoint> checkpointList;

    public S_UIFunctionality uI;
    public RespawnScript respawn;

    [Header("changable")]
    public int maxLaps;

	private void Awake()
	{
        for (int i = 0; i < checkpointList.Count; i++)
        {
            checkpointList[i].GetComponent<MeshRenderer>().enabled = false;

		}
		checkpoints.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = true;
        nextCheckPoint = checkpoints.transform.GetChild(checkpointNum).gameObject;

        CheckpointCountT.text = checkpointNum + "/" + checkpoints.transform.childCount;
	}

	public void CheckpointReached(GameObject checkpoint)
    {

		//checkpoints.transform.GetChild(checkpointNum).GetComponent<MeshRenderer>().enabled = false;

		respawn.lastCheckpoint = checkpoint;
        checkpointNum += 1;

        
        //checkpoints.transform.GetChild(checkpointNum).GetComponent<MeshRenderer>().enabled = true;

        //CheckpointCountT.text = "Checkpoint "+ checkpointNum + "/" + checkpoints.transform.childCount;
        CheckpointCountT.text = checkpointNum + "/" + checkpoints.transform.childCount;

        //Debug.Log("reached");
        if (checkpointNum >= checkpoints.transform.childCount)
        {
            checkpointNum = 0;
            lapNum += 1;
            //lapCountT.text = "Lap " + (lapNum+1) +"/"+maxLaps;
            lapCountT.text = (lapNum+1) +"/"+maxLaps;


            if (lapNum >= maxLaps)
            {
                lapCountT.transform.parent.gameObject.SetActive(false);
                uI.winScreenC.SetActive(true);

            }

        }

        NextCheckpoint();

    }

    /// <summary>Makes next checkpoint visable including shortcut options </summary>
    void NextCheckpoint()
    {
        nextCheckPoint = checkpoints.transform.GetChild(checkpointNum).gameObject;
        for (int i = 0; i < checkpointList.Count; i++)
        {
            if (checkpointList[i].checkpointNum == checkpointNum)
            {
                checkpointList[i].GetComponent<MeshRenderer>().enabled = true;
            }
            else
            {
                checkpointList[i].GetComponent<MeshRenderer>().enabled = false;
            }

        }

    }
}
