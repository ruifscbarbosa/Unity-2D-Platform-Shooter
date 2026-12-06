using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallLimit : MonoBehaviour {

	private int BulletLayer;

	void Start() {
		BulletLayer = StaticVariables.bulletlayer;
	}

	void OnTriggerEnter2D(Collider2D c) {
		if (c.gameObject.layer == BulletLayer) 
		{
			Destroy (c.gameObject);
		}
	}

}