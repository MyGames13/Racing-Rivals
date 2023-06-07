using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMainController : MonoBehaviour
{
	public GameObject Player;
	private controller playerController;
	GameObject cameraConstraint;
	GameObject cameraLookAt;
	public float speed;
	
	void Awake()
	{
		Player = GameObject.FindGameObjectWithTag("Player");
		cameraConstraint = Player.transform.Find("Camera Constraint").gameObject;
		cameraLookAt = Player.transform.Find("Camera LookAt").gameObject;
		playerController = Player.GetComponent<controller>();
	}
	
	void FixedUpdate()
	{
		follow();
		
		speed = (playerController.KPH >= 50)? 20 : playerController.KPH/4;
	}
	
	void follow()
	{
		gameObject.transform.position =  Vector3.Lerp(gameObject.transform.position, cameraConstraint.transform.position, Time.deltaTime * speed);
		gameObject.transform.LookAt(cameraLookAt.transform.position);
	}
}
