using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Subsystems;
public class AIBase : MonoBehaviour
{
    int runningTotal = 1;
    int[] caseArray;
    stateType thisState;
    public AIController thisController;
    KartMain thisKart;

    // Start is called before the first frame update
    void Start()
    {
         thisState = stateType.raceStart; 
    }


    void StateConsider()
    {
        int listIndex = -1;
        float randomNumber = Random.Range(0, runningTotal);

        caseArray = caseArray.OrderBy(x => x).ToArray(); // Replace X with X.*example Variable*
        runningTotal = caseArray[0]; // Same with this

        for (int i = 0; i < caseArray.Length; i++)
        {
            runningTotal += caseArray[i]; // This'll create a "range" between the potential options. Using this for specifically the shooting state. 
            if (randomNumber <= runningTotal)
            {
                listIndex = i;
                break;
            }
        }
    }

    void StateConsiderTwo()
    {
        while (thisState == stateType.driving)
        {
            thisController.Accelerate(); 
        }

        if (thisKart.kartHP <= 0)
        {
            thisState = stateType.crashing;
        }

        while (thisState == stateType.crashing)
        {
            // Fill with stuff about respawning, spinning out of control, etc. Accelerate should not be called.
        }
    }
}
