using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR;
using static UnityEngine.GraphicsBuffer;

public class AIController : Controller
{

    [SerializeField] int kartID;

    bool reverseCommand;
    int nextCheckpoint;
    int previousCheckpoint = 0;
    int aiLapNum;
    [SerializeField] float strength;
    float throttleX;
    float throttleZ;
    float currentAngle;
    float angle;
    public bool enteringCheckpoint = false;
    public int aiCheckpointNum;
    float aiRotation;
    [SerializeField] PIDTurning PID;
    Transform targetPos;
    [SerializeField] float minTurn;
    [SerializeField] float maxTurn;

    private void Start()
    {
        angle = 0f;
        targetPos = S_GameManager.s_GM.aiCheckpointList[0].gameObject.transform;
        isGrounded = true;
        Debug.Log ("Start Throttle = " + throttleX);
    }

    private void FixedUpdate()
    {
        throttleX = PID.ValueUpdate(Time.fixedDeltaTime, this.carRigidbody.position.x, targetPos.position.x); // This & throttleZ add force to the kart at an uneven rate due to the PIDvalues. 
        throttleZ = PID.ValueUpdate(Time.fixedDeltaTime, this.carRigidbody.position.z, targetPos.position.z);
        Vector3 directionForce = new Vector3(throttleX, 0, throttleZ).normalized * strength;
        Accelerate();
        RotateToTerrain();

        Debug.Log("Throttle * Strength = " + (throttleX * strength));
  //      currentRotate = Mathf.Lerp(currentRotate, rotate, Time.fixedDeltaTime * 4f); Debug.Log("Rotate = " + rotate);

        Debug.Log("Entering Checkpoint = " + enteringCheckpoint);

        // Below is the code that causes the car to drive wildly. Needs changes to the PID values.
        this.carRigidbody.AddForce(directionForce, ForceMode.Acceleration);
   //     this.carRigidbody.AddForce(new Vector3((this.transform.position.x + (throttleX * strength)), 0, (this.transform.position.z + (throttleZ * strength))));
        if (enteringCheckpoint == true)
        {
            Debug.Log("Wait in progress");
   //         this.transform.eulerAngles = Vector3.Lerp(transform.eulerAngles, new Vector3(0, this.transform.eulerAngles.y - (angle + (throttle * strength)), 0), Time.deltaTime * 5f); //Steering
            Steering();
            Debug.Log("Wait successful");
            
        }

        else if (enteringCheckpoint == false) // DILLAN KIERAN LOOK AT THIS BIT
        {
            
            Debug.Log("Angle total = " + angle + "Throttle * Strength = " + (throttleX * strength));



            // This bit handles the kart turning. I believe the issue is with aiRotation not being assigned properly because of PID bullshit. Feel free to change this as it shouldn't affect kart acceleration
            Quaternion targetRotation = Quaternion.Euler(0, this.transform.eulerAngles.y + aiRotation, 0); 
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
            Steering();
            
        }

        // this.carRigidbody.AddTorque(new Vector3(0, aiRotation * strength, 0));
        
        Debug.Log("Throttle = " + throttleX);
        Debug.DrawLine(this.transform.position, targetPos.transform.position, Color.red);
    }

    public override void Accelerate() // Needs a way to track and follow the spline. May refer to Dillan's basic AI?
    {
        transform.position = carRigidbody.transform.position - new Vector3(0, 0.4f, 0); //Follow Collider      
        isReversing = reverseCommand; //checks if the car is reversing

        float force = isReversing ? -reverse : accelerationForce;

        if (isGrounded)
        {

            //currentSpeed += accelerationForce + Time.deltaTime;
            //Debug.Log(carRigidbody.velocity.magnitude);
            //carRigidbody.AddForce(transform.forward * force, ForceMode.Acceleration);//adds the force to the rigidbody

            Vector3 aiDirection = new Vector3(throttleX, 0, throttleZ).normalized;

            carRigidbody.AddForce(aiDirection * force * strength, ForceMode.Acceleration);

            isMoving = true;
        }
        else
        {
            isMoving = false;
            //currentSpeed = 0;
        }

        if (carRigidbody.velocity.magnitude > maxSpeed)
        {
            carRigidbody.velocity = carRigidbody.velocity.normalized * maxSpeed;
        }
    }
    public void NextCheckpoint()
    {
        aiCheckpointNum += 1;
        if (aiCheckpointNum >= S_GameManager.s_GM.aiCheckpointList.Length)
        {
            //Debug.Log("Completed a lap");
            aiCheckpointNum = 0;
            aiLapNum += 1;
        }
        targetPos = S_GameManager.s_GM.aiCheckpointList[aiCheckpointNum].gameObject.transform;
    }

    void KartAngleUpdate()
    {
        var aiTargetDirection = (new Vector3(targetPos.position.x, targetPos.position.y, targetPos.position.z) - this.carRigidbody.position).normalized;
        var aiForwardDirection = this.carRigidbody.rotation * Vector3.forward;

        currentAngle = Vector3.SignedAngle(this.transform.forward, aiForwardDirection, targetPos.transform.position);
        angle = Vector3.SignedAngle(this.transform.forward, aiTargetDirection, targetPos.transform.position);
        angle = Mathf.Clamp(angle, -20f, 20f);
        Debug.Log("Current angle = " + currentAngle);
        //angle = Vector3.Angle(this.kartNormal.forward, targetPos.transform.position);

        Debug.Log("Angle = " + angle);
    }

    public IEnumerator WaitTurn()
    {
        float timer = 1;

        while (timer > 0)
        {
            Debug.Log("Timer = " + timer);
            timer += Time.deltaTime;
            yield return null;

        }
        
    }

    public override void Steering()
    {
        
        KartAngleUpdate();

        aiRotation = PID.AngleUpdate(Time.fixedDeltaTime, currentAngle, angle);
        if (enteringCheckpoint == true)
        {
            throttleX = PID.ValueUpdate(Time.fixedDeltaTime, this.carRigidbody.position.y, targetPos.position.y);
        }
        Debug.Log("Throttle = " + throttleX);

        float aiDirection = 0;
        //aiDirection = Mathf.MoveTowards(xAxis, 0, zAxis);     

        for (int i = 0; i < 2; i++) //for loop that runs for the 2 front wheels
        {
            if (isReversing)
            {
                wheelPrefabs[i].transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + aiDirection * -30f * Time.deltaTime, 90); //rotates the wheel prefab according to the players input while reversing 
            }

            else
            {
                wheelPrefabs[i].transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + aiDirection * 45f, 90); //rotates the wheel prefab according to the players input 

            }
        }

    }   
}