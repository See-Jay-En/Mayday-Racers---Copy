using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PIDTurning : MonoBehaviour
{
    public enum MeasureDerivative
    {
        Velocity,
        ErrorChange
    }

    [Tooltip(" Proportional Gain. It determines response time. Too high = overshoot. Too Low = slow response ")]
    public float propGain;
    [Tooltip(" Integral Gain. It basically takes into account error over time. If it's been *off* for too long, it corrects more aggresively. Keep it in check with integSaturation. If it's too high, it'll wobble a ton ")]
    public float integGain;
    [Tooltip(" Derivative Gain. It's the rate of change reaction regarding the error. It prevents overshoot, but a high value creates a bit of a sluggish effect ")]
    public float derivaGain;
    [Tooltip("This is read only. It shows the value of the current stored Integral Gain. It'll usually equal integSaturation or its inverse")]
    public float integStore;
    public float integSaturation;
    public float derivaValueMin;
    public float derivaValueMax;
    float lastDerivative = 0;

    float lastError;
    float lastValue;

    [SerializeField] int outputMin;
    [SerializeField] int outputMax;

    public bool derivaIntitialise; 
    MeasureDerivative derivativeMeasure;

    private void Awake()
    {
        integStore = 0;
    }

    float AngleDifference(float a, float b)
    {
        return (a - b + 540) % 360 - 180;  /// output = range of -180, 180 rather than 0 to 360. This was taken directly from the video, but I believe it is in regard to a 360 degree range, rather than a range for the turning? May need changes to the parameters
    }

    public float ValueUpdate(float dt, float currentValue, float targetValue)
    {
        if (dt <= 0) throw new ArgumentException(nameof(dt));
        float error = targetValue - currentValue;

        // Calculate Proportional Term
        float P = propGain * error;

        // Calculate Integral term
        integStore = Mathf.Clamp(integStore + (error * dt), -integSaturation, integSaturation);
        float I = integGain * integStore;

        // Calculate both Derivative terms 
        float errorChangeRate = (error - lastError) / dt;
        lastError = error;

        float valueChangeRate = (currentValue - lastValue) / dt;
        lastValue = currentValue;

        // Select derivative Method
        float derivaMeasure = 0;

        if (derivaIntitialise)
        {
            if (derivativeMeasure == MeasureDerivative.Velocity)
            {
                derivaMeasure = -valueChangeRate;
                derivaMeasure = Mathf.Clamp(derivaMeasure, derivaValueMin, derivaValueMax);
            }
            else
            {
                derivaMeasure = errorChangeRate;
                derivaMeasure = Mathf.Clamp(derivaMeasure, derivaValueMin, derivaValueMax);
            }
        }
        else
        {
            derivaIntitialise = true;
        }
        float smoothenDeriva = 0.1f * derivaMeasure + (1 - 0.1f) * lastDerivative;
        lastDerivative = smoothenDeriva;

        float D = derivaGain * smoothenDeriva;

        float PID = P + I + D;

        // Debug.Log("PID = " + P + I + D);
        Restart();
        return Mathf.Clamp(PID, outputMin, outputMax);
    }

    public float AngleUpdate (float dt, float currentAngle, float targetAngle)
    {
        if (dt <= 0) throw new ArgumentException(nameof(dt));

        float error = AngleDifference(targetAngle, currentAngle);


        float P = propGain * error;

        integStore = Mathf.Clamp(integStore + (error * dt), -integSaturation, integSaturation);
        float I = integGain * integStore;

        float errorChangeRate = AngleDifference(error, lastError) / dt;
        lastError = error;

        float valueChangeRate = AngleDifference(currentAngle, lastValue) / dt;
        lastValue = currentAngle;
        Debug.Log("Value Rate = " + valueChangeRate);
        float deriveMeasure = 0;

        // Select Derivative Method;

        if (derivaIntitialise)
        {
            if (derivativeMeasure == MeasureDerivative.Velocity)
            {
                deriveMeasure = -valueChangeRate;
                deriveMeasure = Mathf.Clamp(deriveMeasure, derivaValueMin, derivaValueMax);
            }

            else
            {
                deriveMeasure = errorChangeRate;
                deriveMeasure = Mathf.Clamp(deriveMeasure, derivaValueMin, derivaValueMax);
            }
        }

        else
        {
            derivaIntitialise = true;
        }
        float smoothenDeriva = 0.1f * deriveMeasure + (1 - 0.1f) * lastDerivative;
        lastDerivative = smoothenDeriva;

        float D = derivaGain * smoothenDeriva;  

        float PID = P + I + D;
        Restart();
        return Mathf.Clamp(PID, outputMin, outputMax);
    }

    void Restart() /// Called this because Reset conflicts with a Unity method. 
    {
        derivaIntitialise = false;
        lastDerivative = 0;
    }
}
