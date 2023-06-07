using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class controller : MonoBehaviour
{
	internal enum driveType
	{
		frontWheelDrive,
		rearWheelDrive,
		allWheelDrive
	}
	
	[SerializeField]private driveType drive;
	private inputManager IM;
	private Rigidbody rigidbody;
	public float KPH;
	public WheelCollider[] wheels = new WheelCollider[4];
	public GameObject[] wheelMesh = new GameObject[4];
	private GameObject centreOfMass;
	public float DownForceValue = 50;
	public float radius = 6;
	public float torque = 200;
	public float steeringMax = 4;
	public float brakePower;
	
	public float[] slip = new float[4];
	
	
	void Start()
	{
		getObjects();
	}
	
	void FixedUpdate()
	{
		addDownForce();
		animateWheels();
		moveVehicle();
		steervehicle();
		getFriction();
	}
	
	void moveVehicle()
	{
		float totalPower;
		
		if(drive == driveType.allWheelDrive)
		{
			for (int i = 0; i < wheels.Length; i++)
			{
				wheels[i].motorTorque = IM.vertical * (torque / 4);
			}
		}
		else if(drive == driveType.rearWheelDrive)
		{
			for (int i = 2; i < wheels.Length; i++)
			{
				wheels[i].motorTorque = IM.vertical * (torque / 2);
			}
		}
		else
		{
			for (int i = 0; i < wheels.Length - 2; i++)
			{
				wheels[i].motorTorque = IM.vertical * (torque / 2);
			}
		}
		KPH = rigidbody.velocity.magnitude * 3.6f;
		
		if(IM.handbrake)
		{
			wheels[3].brakeTorque = wheels[2].brakeTorque = brakePower;
		}
		else
		{
			wheels[3].brakeTorque = wheels[2].brakeTorque = 0;
		}
	}
	
	void getFriction()
	{
		for (int i = 0; i < wheels.Length; i++)
		{
			WheelHit wheelHit;
			wheels[i].GetGroundHit(out wheelHit);
			
			slip[i] = wheelHit.forwardSlip;
		}
	}
	
	void addDownForce()
	{
		rigidbody.AddForce(-transform.up * DownForceValue * rigidbody.velocity.magnitude);
	}
	
	void steervehicle()
	{
		if(IM.horizontal > 0)
		{
			wheels[0].steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius + (1.5f / 2))) * IM.horizontal;
			wheels[1].steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius - (1.5f / 2))) * IM.horizontal;
		}
		else if(IM.horizontal < 0)
		{
			wheels[0].steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius - (1.5f / 2))) * IM.horizontal;
			wheels[1].steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius + (1.5f / 2))) * IM.horizontal;
		}
		else
		{
			wheels[0].steerAngle = 0;
			wheels[1].steerAngle = 0;
		}
		
	}
	
	void animateWheels()
	{
		Vector3 wheelPosition = Vector3.zero;
		Quaternion wheelRotation = Quaternion.identity;
		
		for (int i = 0; i < 4; i++)
		{
			wheels[i].GetWorldPose(out wheelPosition, out wheelRotation);
			wheelMesh[i].transform.position = wheelPosition;
			wheelMesh[i].transform.rotation = wheelRotation;
		}
	}
	
	void getObjects()
	{
		IM = GetComponent<inputManager>();
		rigidbody = GetComponent<Rigidbody>();
		centreOfMass = GameObject.Find("mass");
		rigidbody.centerOfMass = centreOfMass.transform.localPosition;
	}
}
