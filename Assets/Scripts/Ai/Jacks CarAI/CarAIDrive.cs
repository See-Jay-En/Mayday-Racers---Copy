using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
//using UnityEngine.Rendering.PostProcessing;
//using Cinemachine;
//using UnityEditor.Experimental.GraphView;
using System.Runtime.Serialization.Json;
using TMPro;
using UnityEngine.SceneManagement;

public class CarAIDrive : MonoBehaviour
{

    #region Car Model
    [Space]
    [SerializeField] private Transform kartModel;
    [SerializeField] private Transform kartNormal;
    [SerializeField] private Rigidbody carRigidbody;
    private float gravity = 9.81f;

    #endregion

    #region Drift
    private int driftDirection;
    [SerializeField] private float minDrift, maxDrift;
    private float leftMinDrift, leftMaxDrift;
    private bool drifting;
    private float charge;
    [SerializeField] private TrailRenderer[] normalTireMarks;
    [SerializeField] private float[] driftTimes = new float[3];
    [SerializeField] private ParticleSystem particlesLeft, particlesRight;
    private Material driftMaterial;
    #endregion

    #region Accelerartion and Steering 
    [Space]
    [SerializeField] private float accelerationForce, reverseForce;
    [SerializeField] private float steering;
    //public float gravity = 10f;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private float maxSpeed;
    [SerializeField] private GameObject[] wheelPrefabs;
    private float rotate, currentRotate;
    [HideInInspector] public bool isMoving;
    private bool isReversing;

    #endregion

    #region Ground Check
    private Vector3 dir = new Vector3(0, -1);
    private bool isGrounded;
    private float distance = 2f;
    private RaycastHit hit;
    private bool onRoad;
    #endregion

    #region Boost
    [Space]
    [SerializeField] private float timer;
    [SerializeField] private ParticleSystem boostParticles;
    [SerializeField] private Camera cam;
    [SerializeField] private bool isBoosting;
    private Material boostMaterial;
    #endregion

    private void Awake()
    {
        boostMaterial = boostParticles.GetComponent<ParticleSystemRenderer>().material;
        driftMaterial = particlesLeft.GetComponent<ParticleSystemRenderer>().material;
        particlesLeft.Play();
        particlesRight.Play();

        leftMinDrift = -maxDrift;
        leftMaxDrift = -minDrift;
    }

    void Start()
    {

    }

    void Update()
    {
        Kart();

        currentRotate = Mathf.Lerp(currentRotate, rotate, Time.deltaTime * 4f); rotate = 0f;

    }

    private void FixedUpdate()
    {
        //Gravity
        carRigidbody.AddForce(Vector3.down * gravity, ForceMode.Acceleration);


        transform.eulerAngles = Vector3.Lerp(transform.eulerAngles, new Vector3(0, transform.eulerAngles.y + currentRotate, 0), Time.deltaTime * 5f); //Steering

        RaycastHit hitNear;
        Physics.Raycast(transform.position + (transform.up * .1f), Vector3.down, out hitNear, 2.0f, layerMask);

        //Normal Rotation
        kartNormal.up = Vector3.Lerp(kartNormal.up, hitNear.normal, Time.deltaTime * 8.0f);
        kartNormal.Rotate(0, transform.eulerAngles.y, 0);
    }

    public void Steer(int direction, float amount) // handles the turning for steering and drifting
    {
        rotate = (steering * direction) * amount;

    }

    public void GroundCheck()
    {
        if (Physics.Raycast(transform.position, dir, out hit, distance))
        {
            isGrounded = true;

            if (hit.collider.tag == "Road")
            {
                onRoad = true;
                Debug.Log("Road");
            }
        }
        else
        {

            isGrounded = false;
        }
    }

    void Accelerate()//fucntion to accelerate and reverse the car
    {
        transform.position = carRigidbody.transform.position - new Vector3(0, 0.4f, 0); //Follow Collider

        // Accelerate and reverse
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S))//Accelerate
        {
            isMoving = true;
            isReversing = Input.GetKey(KeyCode.S);//checks if the car is reversing


            float force = isReversing ? -reverseForce : accelerationForce;//sets the force to reverse force or acceleratration force accordingly 


            if (isGrounded)
            {
                carRigidbody.AddForce(transform.forward * force, ForceMode.Acceleration);//adds the force to the rigidbody
            }

        }

        else
        {
            isMoving = false;
        }



    }

    public void Boost()//function for when boost runs
    {
        drifting = false;

        kartModel.parent.DOLocalRotate(Vector3.zero, .5f).SetEase(Ease.OutBack);

        timer = 2;

        if (timer > 0 && !isBoosting)
        {
            if (charge > 1f && charge < 4f)
            {
                boostParticles.Play();
                accelerationForce = 12.5f;

                charge = 0f;
                isBoosting = true;

            }

            else if (charge > 4f && charge < 9f)
            {
                boostParticles.Play();
                accelerationForce = 15;
                //driftMaterial.color = Color.yellow;
                charge = 0f;
                isBoosting = true;


            }

            else if (charge > 9f)
            {
                boostParticles.Play();
                accelerationForce = 17.5f;
                //driftMaterial.color = Color.red;
                charge = 0f;
                isBoosting = true;


            }

        }

        charge = 0f;
    }

    [System.Obsolete]
    public void DriftParticles(ParticleSystem particles)//function for drift particles
    {
        if (drifting == true)
        {
            //fix for now
            driftMaterial = particles.GetComponent<ParticleSystemRenderer>().material;


            charge += Time.deltaTime;

            //changes colour based on what ranges its between
            if (charge > driftTimes[0] && charge < driftTimes[1])
            {
                driftMaterial.color = Color.red;
                particles.maxParticles = 100;
            }
            else if (charge > driftTimes[1] && charge < driftTimes[2])
            {
                driftMaterial.color = Color.Lerp(Color.red, Color.yellow, Time.deltaTime * 0.5f);
            }

            else if (charge > driftTimes[2])
            {
                driftMaterial.color = Color.Lerp(Color.blue, Color.yellow, Mathf.PingPong(Time.deltaTime * 0.1f, .5f));
            }

        }
        else
        {
            charge = 0;

            particles.maxParticles = 0;



        }
    }

    public void Steering()//function for steering
    {

        //Steering
        if (Input.GetAxis("Horizontal") != 0 && isMoving == true)
        {
            int dir = Input.GetAxis("Horizontal") > 0 ? 1 : -1; //player input 
            float amount = Mathf.Abs((Input.GetAxis("Horizontal")));

            Steer(dir, amount);





            for (int i = 0; i < 2; i++)//for loop that runs for the 2 front wheels
            {
                if (drifting)
                {
                    wheelPrefabs[i].transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + amount + dir * 60f, 90); //rotates the wheel prefab according to the players input while drifting 

                    if (driftDirection == -1)
                    {
                        currentRotate = Mathf.Clamp(currentRotate, leftMinDrift, leftMaxDrift);


                    }

                    if (driftDirection == 1)
                    {
                        currentRotate = Mathf.Clamp(currentRotate, minDrift, maxDrift);
                    }
                }

                else if (isReversing)
                {
                    wheelPrefabs[i].transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + dir * -30f, 90); //rotates the wheel prefab according to the players input while reversing 
                }

                else
                {
                    wheelPrefabs[i].transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + dir * 45f, 90); //rotates the wheel prefab according to the players input 
                    currentRotate = Mathf.Clamp(currentRotate, -30, 30);
                }


            }

        }

        else
        {
            for (int i = 0; i < 2; i++) //for loop that runs for the 2 front wheels
            {
                wheelPrefabs[i].transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, 90);
            }
        }

    }

    public void Drifting()//function for drifting
    {
        if (Input.GetButtonDown("Jump") && !drifting && Input.GetAxis("Horizontal") != 0 && isMoving && !isReversing && !isBoosting)
        {
            driftDirection = Input.GetAxis("Horizontal") > 0 ? 1 : -1;

            Debug.Log(driftDirection);


            drifting = true;
            float control = (driftDirection == 1) ? ExtensionMethods.Remap(Input.GetAxis("Horizontal"), -1, 1, 0, 2) : ExtensionMethods.Remap(Input.GetAxis("Horizontal"), -1, 1, 2, 0);
            Steer(driftDirection, control);
            //Steering();

            kartModel.parent.DOComplete();
            kartModel.parent.DOPunchPosition(transform.up * .2f, .3f, 5, 1); //makes car jump into the drift

            charge += Time.deltaTime;

            foreach (TrailRenderer T in normalTireMarks)
            {
                T.emitting = true;


            }
        }

        else if (!drifting)
        {
            foreach (TrailRenderer T in normalTireMarks)
            {
                T.emitting = false;
            }
            kartModel.localEulerAngles = Vector3.Lerp(kartModel.localEulerAngles, new Vector3(0, 90 + (Input.GetAxis("Horizontal") * 15), kartModel.localEulerAngles.z), .2f);
        }
        else
        {
            float powerControl = (driftDirection == 1) ? ExtensionMethods.Remap(Input.GetAxis("Horizontal"), -1, 1, .5f, 2) : ExtensionMethods.Remap(Input.GetAxis("Horizontal"), -1, 1, 2, .5f);
            kartModel.parent.localRotation = Quaternion.Euler(0, Mathf.LerpAngle(kartModel.parent.localEulerAngles.y, (powerControl * 10) * driftDirection, .2f), 0);
        }

        if (Input.GetButtonUp("Jump") && drifting)
        {
            Boost();
            Accelerate();
        }

    }

    public void Boosting()//function that runs while boosting
    {
        if (isBoosting)
        {
            timer = timer - Time.deltaTime; //timer for boost
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 80f, Time.deltaTime * 10); //zooms the camera fov out for boost

        }

        if (timer < 0)
        {
            boostParticles.Stop();
            accelerationForce = 7.5f;

            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 60f, Time.deltaTime * 5);

            isBoosting = false;
        }
    }

    public void Kart()//main function that runs all the other functions
    {
        Debug.LogWarning("WARNING: Rod detected");

        DriftParticles(particlesLeft);
        DriftParticles(particlesRight);
        GroundCheck();
        Accelerate();
        Drifting();
        Steering();
        Boosting();

    }


}

