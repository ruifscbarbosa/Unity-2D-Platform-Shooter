using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour {

	public Transform Target;
	public float smoothSpeed = 0.125f;
	public  Vector3 offset;
	public Vector3 smoothedPosition;
	public Camera BulletCamera;
	private int PlayerWon;

	void FixedUpdate () {
		if (Target == null) {
			PlayerWon = PlayerPrefs.GetInt ("PlayerWon");	
			Target = GameObject.Find (string.Concat("Player ",PlayerWon)).transform;
		} else {
			Camera.main.orthographicSize = 2;
			BulletCamera.orthographicSize = 2;
			smoothedPosition = Vector3.Lerp (transform.position, Target.position, smoothSpeed);
			smoothedPosition.z = -2;
			transform.position = smoothedPosition;
		}
	}
}
