using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGlobalVariables : MonoBehaviour {

	public float xmovement;
	public int movementdirection;

	public string GameObjectName;

	void Start () {

		GameObjectName = gameObject.name;
		if(GameObjectName == "Player 1")
			movementdirection = 1;
		else
			movementdirection = -1;
	}

	void Update () {

		xmovement = GameObject.Find (GameObjectName).GetComponent<Animator> ().GetFloat ("Speed");
		if (xmovement > 0) {
			movementdirection = 1;
		} else {
			if (xmovement < 0) {
				movementdirection = -1;
			}
		}

	}
}
