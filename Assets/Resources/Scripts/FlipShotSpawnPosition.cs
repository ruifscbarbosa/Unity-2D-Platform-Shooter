using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlipShotSpawnPosition : MonoBehaviour {

	private Animator Anim;
	private float xposition,yposition,zposition;
	private int movementdirection;
	private int weaponcode;
	private float yshotposition;
	private float xshotposition;
	public bool haspistol;
	private int GameMode;

	public string ParentGameObjectName;

	void Start () {
		ParentGameObjectName = gameObject.transform.parent.name;
		GameMode = PlayerPrefs.GetInt ("GamemodeNumber");
	}

	// Update is called once per frame
	void Update () {

		movementdirection = GameObject.Find(ParentGameObjectName).GetComponent<PlayerGlobalVariables>().movementdirection;
		weaponcode = GameObject.Find(ParentGameObjectName).GetComponent<Movement>().weaponcode;
		haspistol = GameObject.Find(ParentGameObjectName).GetComponent<Movement>().haspistol;

		if (GameMode == 1) {
			if (!haspistol) {
				switch (weaponcode) {
				case 1:case 2:case 3:case 4://RIFLE
					yshotposition = -0.7f;
					xshotposition = 2.7f;
					break;

				case 5:case 6:case 7:case 8://SNIPER
					yshotposition = -0.9f;
					xshotposition = 5.7f;
					break;

				case 9:case 10://MIMIGUN
					yshotposition = -1.5f;
					xshotposition = 2.6f;
					break;
				}
			} else {
				xshotposition = 1.8f;
				yshotposition = -1f;
			}
		} else {
			xshotposition = 5.4f;
			yshotposition = -0.75f;
		}

		xposition = movementdirection * xshotposition;
		yposition = yshotposition;
		zposition = this.transform.localPosition.z;

		this.transform.localPosition = new Vector3(xposition,yposition,zposition); 

	}
}
