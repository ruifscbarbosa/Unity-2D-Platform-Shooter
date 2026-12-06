using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStartMenu : MonoBehaviour {

	public float speed;
	private int movementdirection;
	public Transform crosshair;
	public Vector3 sizeIncrement;
	private int crosshairChange;

	void Start () {
		movementdirection = 1;
		crosshairChange = 1;
	}

	void FixedUpdate () {

		if (movementdirection > 0) {
			gameObject.transform.position = new Vector3 (gameObject.transform.position.x + speed, gameObject.transform.position.y, gameObject.transform.position.z);
			if (gameObject.transform.position.x >= -2.5f) {
				movementdirection = -1;
				gameObject.transform.rotation = Quaternion.AngleAxis (180, Vector3.up);
				crosshair.position = new Vector3(crosshair.position.x,crosshair.position.y,0f);;
			}
		} else {
			gameObject.transform.position = new Vector3 (gameObject.transform.position.x - speed, gameObject.transform.position.y, gameObject.transform.position.z);
			if (gameObject.transform.position.x <= -6.5f) {
				movementdirection = 1;
				gameObject.transform.rotation = Quaternion.AngleAxis (0, Vector3.up);
				crosshair.position = new Vector3(crosshair.position.x,crosshair.position.y,0f);
			}
		}
			
		if(crosshairChange > 0) {
			crosshair.localScale += sizeIncrement;
			if(crosshair.localScale.x >= 1.1f)
				crosshairChange = -1;
		} else {
			crosshair.localScale -= sizeIncrement;
			if (crosshair.localScale.x <= 0.9f)
				crosshairChange = 1;
		}
	}

	void OnMouseDown() {
		SceneManager.LoadScene ("Customize",LoadSceneMode.Single);
	}
}
