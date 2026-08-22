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
using UnityEngine.UIElements;
using Unity.VisualScripting;
using static Unity.VisualScripting.Member;

public class Controller : MonoBehaviour
{

    #region Car Model
    [Space]
    [SerializeField] public Transform kartModel; // Some are public to work with the AI Controller script. Check overriden functions
    [SerializeField] public Transform kartNormal;
    [SerializeField] public Rigidbody carRigidbody;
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
    [SerializeField] private float driftForce;

    #endregion

    #region Accelerartion and Steering 
    [Space]
    [SerializeField] public float accelerationForce, reverse;
    [SerializeField] private float steering;
    //public float gravity = 10f;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] public float maxSpeed;
    //[SerializeField] private float motorTorque;
    //[SerializeField] private float brakeTorque;
    public GameObject[] wheelPrefabs;
    public float rotate, currentRotate;
    [HideInInspector]public bool isMoving;
    public bool isReversing;
    private float startAcceleration;
    private Vector3 velocity;
    private float magnitude;
    [SerializeField] public float currentSpeed;
    [SerializeField] private float brakeForce;
    private bool braking;
    //[SerializeField] private WheelCollider[] wheels;
    //private bool isAccelerating;
    #endregion

    #region Ground Check
    private Vector3 dir = new Vector3(0, -1);
    public bool isGrounded;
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
    [SerializeField] private float boostSpeed1, boostSpeed2, boostSpeed3;
    private Material boostMaterial;
    #endregion

    #region wheels
    //[SerializeField] WheelCollider frontRight, frontLeft, backRight, backLeft;
    //[SerializeField] Transform frontRightTransform, frontLeftTransfrom, backRightTransform, backLeftTransform;


    #endregion


    private void Awake()
    {
        //startAcceleration = accelerationForce;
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

        //UpdateWheels(frontLeft, frontLeftTransfrom);
        //UpdateWheels(frontRight, frontRightTransform);
        //UpdateWheels(backLeft, backLeftTransform);
        //UpdateWheels(backRight, backRightTransform);



        //Debug.Log(carRigidbody.velocity.magnitude);

    }

    private void FixedUpdate()
    {
        GroundCheck();
        Accelerate();
        RotateToTerrain();
        Steering();
        Boosting();



        //Gravity
        if (!isGrounded)
        {
            carRigidbody.AddForce(Vector3.down * (gravity * 20), ForceMode.Acceleration);
        }

        currentRotate = Mathf.Lerp(currentRotate, rotate, Time.fixedDeltaTime * 4f); rotate = 0f;
        transform.eulerAngles = Vector3.Lerp(transform.eulerAngles, new Vector3(0, transform.eulerAngles.y + currentRotate, 0), Time.deltaTime * 5f); //Steering

    }

    public void Steer(int direction, float amount) // handles the turning for steering and drifting
    {
        if(!drifting) 
        {
            rotate = (steering * direction) * amount;
        }

        else
        {
            rotate = (driftForce * direction) * amount;
        }
        
      
        

    }

    public void GroundCheck()
    {
        if (Physics.Raycast(transform.position, dir, out hit, distance))
        {
            isGrounded = true;
            
            if(hit.collider.tag == "Road")
            {
                onRoad = true;
                //Debug.Log("Road");
            }
        }
        else
        {
            
            isGrounded = false;
        }
    }

    public virtual void Accelerate()//fucntion to accelerate and reverse the car
    {
        transform.position = carRigidbody.transform.position - new Vector3(0, 0.4f, 0); //Follow Collider


        //float verticalInput = Input.GetAxis("Vertical");
        ////Debug.Log(verticalInput);
        //float forwardSpeed = Vector3.Dot(transform.forward, carRigidbody.velocity);

        //float speedFactor = Mathf.InverseLerp(0, maxSpeed, Mathf.Abs(forwardSpeed));

        //float currentMotorTorque = Mathf.Lerp(motorTorque, 0, speedFactor);

        //if(Input.GetKeyDown(KeyCode.W))
        //{
        //    isAccelerating = true;
        //}

        //foreach (var wheel in wheels)
        //{ 

        //    if(isAccelerating)
        //    {
        //        //Debug.Log(currentMotorTorque);
        //        Debug.Log("Accelerate");
        //        wheel.motorTorque = verticalInput * currentMotorTorque;
        //        wheel.brakeTorque = 0f;
        //    }
        //    else
        //    {
        //        Debug.Log("Brake");
        //        wheel.motorTorque = 0f;
        //        wheel.brakeTorque = Mathf.Abs(verticalInput) * brakeTorque;
        //    }


        //carRigidbody.velocity = carRigidbody.velocity * ExtensionMethods.Remap(0, maxSpeed, 0, 1, currentSpeed); //trying to slow the velocity of the car with direct controll

        velocity = carRigidbody.velocity;
        magnitude = velocity.magnitude;

        if (isGrounded)
        {
            if (Input.GetKey(KeyCode.W) && !isBoosting)
            {
                currentSpeed = Mathf.SmoothStep(magnitude, maxSpeed, Time.fixedDeltaTime * accelerationForce);// maxSpeed = 80f;

                isMoving = true;
                if (!drifting)
                {
                    carRigidbody.AddForce(-kartModel.transform.right * currentSpeed, ForceMode.Force);

                }
                else
                {
                    carRigidbody.AddForce(transform.forward * currentSpeed, ForceMode.Force);
                }


            }
            else
            {
                if (currentSpeed >= 0)
                {
                    currentSpeed -= brakeForce / 2;
                    if (currentSpeed <= 0)
                        currentSpeed = 0;
                }
                else
                {
                    currentSpeed = 0;
                    isMoving = false;
                }
            }


            if (Input.GetKey(KeyCode.S))
            {
                if (currentSpeed > 0)
                {
                    braking = true;
                    currentSpeed -= brakeForce;
                }
                else if (!isMoving)
                {
                    carRigidbody.AddForce(-kartModel.transform.right * -reverse, ForceMode.Acceleration);

                }

            }

            if (isBoosting)
            {
                carRigidbody.AddForce(-kartModel.transform.right * currentSpeed, ForceMode.Acceleration);
            }
        }

        else if (carRigidbody.velocity.magnitude >= 0)
        {
            carRigidbody.AddForce(-kartModel.transform.right * currentSpeed, ForceMode.Acceleration);
        }

        if (currentSpeed > maxSpeed && !isBoosting)
        {

            currentSpeed = maxSpeed;


            //currentSpeed *= drag;
        }
    }
    

    public virtual void Boost()//function for when boost runs
    {
        drifting = false;


        kartModel.parent.DOLocalRotate(Vector3.zero, .5f).SetEase(Ease.OutBack);

        //timer = 2;

        if (timer > 0 && !isBoosting)
        {
            if (charge > driftTimes[0] && charge < driftTimes[1])
            {
                boostParticles.Play();
                currentSpeed += boostSpeed1;

                
                isBoosting = true;

            }

            else if (charge > driftTimes[1] && charge < driftTimes[2])
            {
                boostParticles.Play();
                currentSpeed += boostSpeed2;
                driftMaterial.color = Color.yellow;
                
                isBoosting = true;


            }

            else if (charge > driftTimes[2])
            {
                boostParticles.Play();
                currentSpeed += boostSpeed3;
                driftMaterial.color = Color.red;
                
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
                driftMaterial.color = Color.yellow;
            }
                
            else if (charge > driftTimes[2])
            {
                driftMaterial.color = Color.blue;
            }
                
        }
        else
        {
            charge = 0;

            particles.maxParticles = 0;



        }
    }

    public virtual void Steering()//function for steering
    {

        //if (carRigidbody.velocity.magnitude <= 30 && carRigidbody.velocity.magnitude >= 20)
        //{
        //    steering = 120f;
        //}

        //else if(carRigidbody.velocity.magnitude <= 20)
        //{
        //    steering = 160f;
        //}
        //else
        //{
        //    steering = 80f;
        //}

        //Steering
        if (Input.GetAxis("Horizontal") != 0 && isMoving)
        {
            int dir = Input.GetAxis("Horizontal") > 0 ? 1 : -1; //player input 
            float amount = Mathf.Abs((Input.GetAxis("Horizontal")));
            Steer(dir, amount);


            
            for (int i = 0; i < 2; i++)//for loop that runs for the 2 front wheels
            {
                if (drifting)
                {

                    wheelPrefabs[i].transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + amount + dir * Time.fixedDeltaTime, 90); //rotates the wheel prefab according to the players input while drifting 

                    if (driftDirection == -1)
                    {
                        currentRotate = Mathf.Clamp(currentRotate, leftMaxDrift, leftMinDrift);
                        

                    }

                    if (driftDirection == 1)
                    {
                        currentRotate = Mathf.Clamp(currentRotate, maxDrift, minDrift);
                    }
                }

                else if (isReversing)
                {
                    wheelPrefabs[i].transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + dir * -30f * Time.fixedDeltaTime, 90); //rotates the wheel prefab according to the players input while reversing 
                }

                else
                {
                    wheelPrefabs[i].transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + dir * 45f, 90); //rotates the wheel prefab according to the players input 
                    //currentRotate = Mathf.Clamp(currentRotate, -30, 30);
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
        
            if (Input.GetButtonDown("Jump") && !drifting && Input.GetAxis("Horizontal") != 0 && isMoving && !isReversing && isGrounded)
            {

                driftDirection = Input.GetAxis("Horizontal") > 0 ? 1 : -1;

                Debug.Log(driftDirection);


                drifting = true;
                float control = (driftDirection == 1) ? ExtensionMethods.Remap(Input.GetAxis("Horizontal"), -1, 1, 0, 2) : ExtensionMethods.Remap(Input.GetAxis("Horizontal"), -1, 1, 2, 0);
                Steer(driftDirection, control);

                kartModel.parent.DOComplete();
                kartModel.parent.DOPunchPosition(transform.up * .2f, .3f, 5, 1); //makes car jump into the drift

                charge += Time.deltaTime;

                foreach (TrailRenderer T in normalTireMarks)
                {
                    T.emitting = true;
                }
            }

            if (!drifting)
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

            }
    }


    public virtual void Boosting()//function that runs while boosting
    {
        if (isBoosting)
        {
            //Accelerate();
            timer = timer - Time.deltaTime; //timer for boost
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 70f, Time.deltaTime * 10); //zooms the camera fov out for boost
            
        }

        else
        {
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, 60f, Time.deltaTime * 5);
        }

        if (timer < 0)
        {
            boostParticles.Stop();
            //accelerationForce = startAcceleration;

            
            timer = 2;
            isBoosting = false;
        }


    }

    public void Kart()//main function that runs all the other functions
    {
        //Debug.LogWarning("WARNING: Rod detected");

        DriftParticles(particlesLeft);
        DriftParticles(particlesRight);
        Drifting();

        //Follow Collider
        transform.position = carRigidbody.transform.position - new Vector3(0, 0.4f, 0);

    }

    public void RotateToTerrain()
    {
        RaycastHit hitOn;
        RaycastHit hitNear;

        Physics.Raycast(transform.position + (transform.up * .1f), Vector3.down, out hitOn, 1.1f, layerMask);
        Physics.Raycast(transform.position + (transform.up * .1f), Vector3.down, out hitNear, 2.0f, layerMask);

        //Normal Rotation
        kartNormal.up = Vector3.Lerp(kartNormal.up, hitNear.normal, Time.deltaTime * 8.0f);
        kartNormal.Rotate(0, transform.eulerAngles.y, 0);
    }

    //void UpdateWheels(WheelCollider collider, Transform transform)
    //{
    //    Vector3 position;
    //    Quaternion rotation;

    //    //Debug.Log(position);
    //    collider.GetWorldPose(out position, out rotation);
    //    Debug.Log(position);
    //    Debug.Log(rotation);

    //    //transform.position = position;
    //    transform.rotation = rotation;
    //}

   
}

