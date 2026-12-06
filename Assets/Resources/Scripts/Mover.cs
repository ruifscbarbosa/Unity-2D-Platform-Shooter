using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mover : MonoBehaviour {

	public Rigidbody2D rb;
	public float BulletSpeed;
	public float Speed;
	public int movementdirection;
	public int KnockbackForce;
	public string GameObjectTag;
	public int weaponcode;

	void Start () {

		GameObjectTag = gameObject.tag;
		rb = GetComponent<Rigidbody2D>();
		movementdirection = GameObject.Find(GameObjectTag).GetComponent<PlayerGlobalVariables>().movementdirection;

		weaponcode = GameObject.Find (GameObjectTag).GetComponent<Movement> ().weaponcode;
		if( weaponcode >= 5 && weaponcode <= 8)
			BulletSpeed = 22;

		if (movementdirection > 0) {
			rb.velocity = Vector3.right * BulletSpeed;
		} else {
			if (movementdirection < 0) {
                if (movementdirection == -1)
                    rb.transform.localScale = new Vector3(-Mathf.Abs(rb.transform.localScale.x), rb.transform.localScale.y, rb.transform.localScale.z);
                rb.velocity = Vector3.left * BulletSpeed;
			}
		}
	}
}