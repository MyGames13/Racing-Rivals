using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarControllerr : MonoBehaviour
{
	public float maxMotorTorque = 500f; 
	public float maxSteeringAngle = 30f; 
	public float maxBrakeTorque = 500f; 
	public float highSpeedSteerAngle = 15f; // Steer angle at high speed
	public float highSpeedThreshold = 50f; // Speed above which highSpeedSteerAngle is used

	public WheelCollider wheelColliderFrontLeft;
	public WheelCollider wheelColliderFrontRight;
	public WheelCollider wheelColliderRearLeft;
	public WheelCollider wheelColliderRearRight;

	public Transform frontLeftWheel;
	public Transform frontRightWheel;
	public Transform rearLeftWheel;
	public Transform rearRightWheel;

	private Rigidbody rb;

	void Start()
	{
		rb = GetComponent<Rigidbody>();
		rb.centerOfMass = new Vector3(0, 0, 0);
	}

	private void FixedUpdate()
	{
		float motor = maxMotorTorque * Input.GetAxis("Vertical");
		float steering = GetSteeringAngle() * Input.GetAxis("Horizontal");
		float brake = Input.GetKey(KeyCode.Space) ? maxBrakeTorque : 0f;

		wheelColliderFrontLeft.steerAngle = steering;
		wheelColliderFrontRight.steerAngle = steering;

		ApplyTorque(motor, brake);
		RotateWheels();
	}

	// Calculate steering angle based on current speed
	private float GetSteeringAngle()
	{
		if (rb.velocity.magnitude > highSpeedThreshold)
		{
			return highSpeedSteerAngle;
		}
		else
		{
			return maxSteeringAngle;
		}
	}

	void RotateWheels()
	{
		RotateWheel(frontLeftWheel, wheelColliderFrontLeft);
		RotateWheel(frontRightWheel, wheelColliderFrontRight);
		RotateWheel(rearLeftWheel, wheelColliderRearLeft);
		RotateWheel(rearRightWheel, wheelColliderRearRight);
	}

	void RotateWheel(Transform wheelModel, WheelCollider wheelCollider)
	{
		Vector3 position;
		Quaternion rotation;
		wheelCollider.GetWorldPose(out position, out rotation);

		wheelModel.position = position;
		wheelModel.rotation = rotation;
	}

	private void ApplyTorque(float motor, float brake)
	{
		ApplyMotorTorque(wheelColliderFrontLeft, motor, brake);
		ApplyMotorTorque(wheelColliderFrontRight, motor, brake);
		ApplyMotorTorque(wheelColliderRearLeft, motor, brake);
		ApplyMotorTorque(wheelColliderRearRight, motor, brake);
	}

	private void ApplyMotorTorque(WheelCollider wheel, float motor, float brake)
	{
		if (motor == 0f)
		{
			wheel.brakeTorque = brake;
		}
		else
		{
			wheel.brakeTorque = 0f;
		}

		wheel.motorTorque = motor;
	}
}
