using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class Health : MonoBehaviour
{
    public float maxHealth = 10f;
    public float health = 10f;

    public bool destructableObject = false;
    public bool explosive = false;
    public bool boulders = false;

    private bool oneHit = true;

    public GameObject explosionPrefab;
    public GameObject smokePrefab;
    public LockOnAim lockOn;

    public float expForce = 500f;
    public float radius = 8f;

    private Collider collider;

    public SplineAnimate boulder;
    public SplineAnimate boulder2;
    public SplineAnimate boulder3;

    void Start()
    {
        health = maxHealth;
        collider = gameObject.GetComponent<Collider>();
    }

    void Update()
    {
        if (health <= 0)
        {
            Debug.Log("killed player");
            if (destructableObject == true)
            {
                if (explosive == true)
                {
                    GameObject smoke = Instantiate(smokePrefab, gameObject.transform.position, smokePrefab.transform.rotation);
                    GameObject explosion = Instantiate(explosionPrefab, gameObject.transform.position, explosionPrefab.transform.rotation);
                    StartCoroutine(Explode(explosion, smoke));
                }
                else
                {
                    gameObject.GetComponent<MeshRenderer>().enabled = false;
                    //gameObject.GetComponent<Collider>().enabled = false;
                    lockOn.EnemyRemove(gameObject.GetComponent<Collider>());
                    collider.isTrigger = true;
                    gameObject.tag = "Broken";
                    if (boulders == true)
                    {
                        boulder.Play();
                        boulder2.Play();
                        boulder3.Play();
                    }
                    else
                    {
						Renderer[] rs = GetComponentsInChildren<Renderer>();
						foreach (Renderer r in rs)
							r.enabled = false;

					}
                }
            }
            //insert respawn stuff here
            health = maxHealth;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // Log the name of the colliding object
        //Debug.Log("Colliding Object: " + collision.gameObject.name);
        // checks if collision was with a missile
        
        if ((collision.gameObject.tag == "Missile") && (oneHit == true))
        {
            // gets damage from missile script and subtracts it
            int damage = collision.gameObject.GetComponent<Missile>().damage;
            health -= damage;
            //Destroy(collision.gameObject);
        }

        StartCoroutine(OneHitBugfix(oneHit));
    }

    // Bug Fix where missile on enter happens multiple times
    IEnumerator OneHitBugfix(bool oneHit)
    {
        SetOneHitFalse();
        yield return new WaitForSeconds(1f);
        SetOneHitTrue();
    }

    void SetOneHitFalse()
    {
        oneHit = false;
    }
    void SetOneHitTrue()
    {
        oneHit = true;
    }
    //

    public IEnumerator Explode(GameObject explosion, GameObject smoke)
    {
        yield return new WaitForSeconds(2f);
        Destroy(smoke);
        gameObject.GetComponent<MeshRenderer>().enabled = false;
        gameObject.GetComponent<Collider>().enabled = false;
        lockOn.EnemyRemove(gameObject.GetComponent<Collider>());
        gameObject.tag = "Untagged";
        knockBack();
        int count = 0;
        while (count < 100)
        {
            count += 1;
            explosion.transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);
            yield return new WaitForSeconds(0.0001f);
        }
        Destroy(explosion);
    }

    void knockBack()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider nearby in colliders)
        {
            Rigidbody rb = nearby.GetComponent<Rigidbody>();
            if(rb != null)
            {
                rb.AddExplosionForce(expForce, transform.position,radius);
            }
        }
    }
}
