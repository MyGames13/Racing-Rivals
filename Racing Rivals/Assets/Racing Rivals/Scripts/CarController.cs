using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
	public WheelCollider frontLeftWheel, frontRightWheel;
	public WheelCollider rearLeftWheel, rearRightWheel;

	public float maxTorque = 200f;
	public float maxSteerAngle = 30f;
	public float maxBrakeTorque = 500f;

	public Transform frontLeftWheelTransform, frontRightWheelTransform;
	public Transform rearLeftWheelTransform, rearRightWheelTransform;

	public float currentSpeed;
	public float maxSpeed = 100f;

	private float currentBrakeTorque = 0f;

	public bool isBraking = false;
	
	public float driftForce = 50f;
	public float driftTimeThreshold = 1f;
	private float driftTimer = 0f;
	public bool isDrifting = false;
	
	public float antiRollForce = 5000f;
	public WheelFrictionCurve defaultSidewaysFriction;
	public WheelFrictionCurve driftSidewaysFriction;
	
	// Add this variable to control rotation speed during a drift
	public float driftRotationSpeed = 15f;

	
	private float steerSmoothing = 2f;  // Adjust this to change how quickly the steer angle changes during drift
	private float counterSteerAngle = 90f;  // Adjust this to change how much the car counter-steers before a drift
	private float driftEndForce = 1000f;  // Adjust this to change how quickly the car straightens after a drift

	private void Start()
	{
		defaultSidewaysFriction = frontLeftWheel.sidewaysFriction;
		driftSidewaysFriction = defaultSidewaysFriction;
		driftSidewaysFriction.stiffness *= 0.2f;
	}
	
	private void FixedUpdate()
	{
		Accelerate();
		Steer();
		UpdateWheelPoses();
		Braking();
		CheckDriftCondition();
    
		if (isDrifting)
		{
			ApplyDrift();
			ApplyAntiRollForce();
			rearLeftWheel.motorTorque *= 0.5f;
			rearRightWheel.motorTorque *= 0.5f;
		}
	}
	
	private void CheckDriftCondition()
	{
	 // Check if car is going fast enough to drift
		if (Mathf.Abs(Input.GetAxis("Horizontal")) > 0.5f && currentSpeed > maxSpeed * 0.5f)
		{
			driftTimer += Time.fixedDeltaTime;
		}
		else
		{
			//driftTimer = 0f;
			//	isDrifting = false;
		}
		
		if(Input.GetAxis("Horizontal") == 0)
		{
			driftTimer = 0f;
			isDrifting = false;
		}
    
		if (driftTimer > driftTimeThreshold)
		{
			isDrifting = true;
		}
		
		if (isDrifting)
		{
			frontLeftWheel.sidewaysFriction = driftSidewaysFriction;
			frontRightWheel.sidewaysFriction = driftSidewaysFriction;
			rearLeftWheel.sidewaysFriction = driftSidewaysFriction;
			rearRightWheel.sidewaysFriction = driftSidewaysFriction;
		}
		else
		{
			frontLeftWheel.sidewaysFriction = defaultSidewaysFriction;
			frontRightWheel.sidewaysFriction = defaultSidewaysFriction;
			rearLeftWheel.sidewaysFriction = defaultSidewaysFriction;
			rearRightWheel.sidewaysFriction = defaultSidewaysFriction;
		}

		// Apply a force to straighten the car when the player releases horizontal input
		if (!isDrifting && Mathf.Abs(Input.GetAxis("Horizontal")) < 0.1f)
		{
			Vector3 straightenDirection = -transform.right * Mathf.Sign(GetComponent<Rigidbody>().angularVelocity.y);
			GetComponent<Rigidbody>().AddForce(straightenDirection * driftEndForce, ForceMode.Force);
		}
	}

	private void ApplyDrift()
	{
		Vector3 driftDirection = transform.right * Input.GetAxis("Horizontal");
		rearLeftWheel.attachedRigidbody.AddForce(driftDirection * driftForce, ForceMode.Force);
		rearRightWheel.attachedRigidbody.AddForce(driftDirection * driftForce, ForceMode.Force);
    
		// Rotate the car in the drift direction
		Quaternion rotation = Quaternion.Euler(0, driftRotationSpeed * Input.GetAxis("Horizontal"), 0);
		transform.rotation = Quaternion.Slerp(transform.rotation, transform.rotation * rotation, Time.fixedDeltaTime);
	}

	private void ApplyAntiRollForce()
	{
		Vector3 antiRollDirection = -transform.right * Mathf.Sign(Input.GetAxis("Horizontal"));
		GetComponent<Rigidbody>().AddForceAtPosition(antiRollDirection * antiRollForce, transform.position);
	}

	private void Accelerate()
	{
		float speedFactor = Input.GetAxis("Vertical");

		if (Mathf.Abs(speedFactor) > 0 && Mathf.Abs(currentSpeed) < maxSpeed && !isBraking)
		{
			frontLeftWheel.motorTorque = maxTorque * speedFactor;
			frontRightWheel.motorTorque = maxTorque * speedFactor;
		}
		else
		{
			frontLeftWheel.motorTorque = 0;
			frontRightWheel.motorTorque = 0;
		}

		currentSpeed = 2 * Mathf.PI * frontLeftWheel.radius * frontLeftWheel.rpm * 60 / 1000;
	}

	private void Steer()
	{
		float steerAngle;
		if (isDrifting)
		{
			// Corrected: Countersteer during a drift
			steerAngle = maxSteerAngle * Input.GetAxis("Horizontal");
		}
		else
		{
			steerAngle = maxSteerAngle * Input.GetAxis("Horizontal");
		}
		frontLeftWheel.steerAngle = steerAngle;
		frontRightWheel.steerAngle = steerAngle;
	}

	
	private void UpdateWheelPoses()
	{
		UpdateWheelPose(frontLeftWheel, frontLeftWheelTransform);
		UpdateWheelPose(frontRightWheel, frontRightWheelTransform);
		UpdateWheelPose(rearLeftWheel, rearLeftWheelTransform);
		UpdateWheelPose(rearRightWheel, rearRightWheelTransform);
	}

	private void UpdateWheelPose(WheelCollider _collider, Transform _transform)
	{
		Vector3 _pos = _transform.position;
		Quaternion _quat = _transform.rotation;

		_collider.GetWorldPose(out _pos, out _quat);

		_transform.position = _pos;
		_transform.rotation = _quat;
	}

	private void Braking()
	{
		isBraking = Input.GetKey(KeyCode.Space);

		if (isBraking)
		{
			currentBrakeTorque = Mathf.Lerp(currentBrakeTorque, maxBrakeTorque, 0.2f);
		}
		else
		{
			currentBrakeTorque = Mathf.Lerp(currentBrakeTorque, 0, 0.2f);
		}

		if (isBraking)
		{
			ApplyBrakeTorque(currentBrakeTorque);
		}
		else
		{
			ApplyBrakeTorque(0);
		}
	}

	private void ApplyBrakeTorque(float brakeTorque)
	{
		frontRightWheel.brakeTorque = brakeTorque;
		frontLeftWheel.brakeTorque = brakeTorque;
		rearRightWheel.brakeTorque = brakeTorque;
		rearLeftWheel.brakeTorque = brakeTorque;
	}
}
