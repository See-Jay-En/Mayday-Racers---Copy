using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Crashable : MonoBehaviour
{
    public bool flyAway;
    private bool dead;

    void Update()
    {
        // fly away is activated by trigger script
        if (flyAway == true && dead == false)
        {
            StartCoroutine(FlyAway());
            flyAway = false;
            // dead variable prevents coroutine from being triggered multiple times
            dead = true;
        }
    }

    IEnumerator FlyAway()
    {
        int count = 0;
        while (count < 500)
        {
            // object rotates and moves up
            transform.Rotate(0f, 0f, 15f, Space.Self);
            transform.position += new Vector3(0.4f,0.2f,0.4f);
            count = count + 1;
            yield return new WaitForSeconds(0.01f);
        }
        Destroy(gameObject);
    }
}
