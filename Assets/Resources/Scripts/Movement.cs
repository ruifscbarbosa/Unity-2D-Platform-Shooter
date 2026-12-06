using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Movement : MonoBehaviour {

	public Animator Anim;
	public float Speed = 5f;
	public float jumpSpeed = 8f;

	private GameObject a;
	private Rigidbody2D rigidBody;
	private Collider2D d;
	private Vector3 playerposition;
	private Vector3 playersize;
	private Vector3 platformposition;
	private Vector3 platformsize;
	public float xmovement = 0;
	private bool ignoringcollision = false;
	private bool isGrounded = false;
	private bool clickedW = false;
	private int jumpCount = 2;
	private int groundlayer,airdroplayer,bulletlayer,poweruplayer;
	public int weaponcode,prevweaponcode;
	public int airdropcode;
	public bool pickedpowerup;
	public int PowerUpCode;

	public GameObject p1,p2;
	public GameObject shield;
	public GameObject shot,lasershot;
	public GameObject shotSpawn;
	public GameObject rifle;
	public GameObject sniper;
	public GameObject minigun;
	public GameObject pistol;
	public GameObject lasergun;
	private GameObject x;
	private GameObject shotClone;
	private GameObject temp,usedflag;
	public float fireRate;
	private float nextFire;
	public bool haspistol;
	public int movementdirection;
	public int KnockbackForce,OpponentKnockbackForce;

	public string GameObjectName;
	private string HorizontalAxis, VerticalAxis, FireAxis;
	private bool JumpPressed, DownPressed = false;
	private bool KnockbackEvent = false;
	public float KnockbackCounterplay;
	private float BulletVelocity;
	private int KnockbackDirection;
	public int Bullets = 10;
	public int Lives;
	public Text LivesP1Text,LivesP2Text;
	private float shieldtime = 4f;
	private float speedtime = 12f;
    private float powerupshieldtime = 4f;
	private float blinkingtime = 2f;
	private float colorswitchtime = 0.2f;
    private bool flag = true;
	private bool CanFire = true;
	private bool weaponsoundflag = false;
	private float weaponsounddelay = 1f;
	private float ReloadTimer = 2f;
	private float ReloadTime = 2f;
	private float PickupTime = 0.4f;
	private bool readytofire = true;
	public Text TextObject;
	private bool riggedknockback = false;
	private int GameMode;
	private bool isBlinking;

    void Start() {

		groundlayer = StaticVariables.groundlayer;
		airdroplayer = StaticVariables.airdroplayer;
		bulletlayer = StaticVariables.bulletlayer;
		poweruplayer = StaticVariables.poweruplayer;

		GameMode = PlayerPrefs.GetInt ("GamemodeNumber");
        p1 = GameObject.Find("p1");
        p2 = GameObject.Find("p2");
        GameObjectName = name;
        rigidBody = GetComponent<Rigidbody2D>();
        Anim = GetComponent<Animator>();

		if (GameObjectName == "Player 1") {
			HorizontalAxis = "HorizontalP1";
			VerticalAxis = "VerticalP1";
			FireAxis = "FireP1";
			usedflag = p1;
		} else {
			HorizontalAxis = "HorizontalP2";
			VerticalAxis = "VerticalP2";
			FireAxis = "FireP2";
			usedflag = p2;
		}

		if (GameMode == 1) {
			temp = shot;
			x = Instantiate(pistol);
			x.transform.parent = transform;
			x.transform.localPosition = new Vector3(0f, -1.28f, 0);
			haspistol = true;
			fireRate = 0.3f;
			KnockbackForce = 15;
		} else {
			temp = lasershot;
			x = Instantiate(lasergun);
			x.transform.parent = transform;
			if (GameObjectName == "Player 2")
				x.transform.localPosition = new Vector3(-1.58f, -1.05f, 0);
			else
				x.transform.localPosition = new Vector3(1.58f, -1.05f, 0);
			haspistol = false;
			fireRate = 0.8f;
			KnockbackForce = 12;
		}
		if (GameObjectName == "Player 2")
		{ 
			xmovement = -1;
			x.transform.localScale = new Vector3(-Mathf.Abs(x.transform.localScale.x), x.transform.localScale.y, x.transform.localScale.z);
		}

		LivesP1Text = GameObject.Find ("Bottom_Wall").GetComponent<GroundLimit> ().LivesP1Text;
		LivesP2Text = GameObject.Find ("Bottom_Wall").GetComponent<GroundLimit> ().LivesP2Text;

	}

	void FixedUpdate ()
	{
		playerposition = transform.position;
		playersize = transform.lossyScale;

		Timers ();

		VisualIndicators ();

		movementdirection = GameObject.Find(GameObjectName).GetComponent<PlayerGlobalVariables>().movementdirection;

		// CHARACTER MOVEMENT
		PlayerMovement ();

		// SHOOTING MECHANICS
		Shoot();

	}

	void PlayerMovement() {

		if (Input.GetAxisRaw (HorizontalAxis) > 0) {
			xmovement = 1;
			x.transform.localScale = new Vector3(Mathf.Abs(x.transform.localScale.x),x.transform.localScale.y,x.transform.localScale.z);
			if (GameMode == 2) {
				x.transform.parent = transform;
				x.transform.localPosition = new Vector3(1.58f, -1.05f, 0);
			}
			if (weaponcode >= 5 && weaponcode <= 8) { // SNIPER ROTATION
				x.transform.parent = transform;
				x.transform.localPosition = new Vector3 (1f, -0.9f, 0);
			}

			if (KnockbackEvent == false) {
				rigidBody.velocity = new Vector2 (xmovement * Speed, rigidBody.velocity.y);
			} else {
				if (KnockbackDirection == 1) {
					if (rigidBody.velocity.x > 5) {
						rigidBody.velocity = new Vector2 (rigidBody.velocity.x - KnockbackCounterplay * 0.25f, rigidBody.velocity.y);
					} else
						KnockbackEvent = false;
				} else {
					if (rigidBody.velocity.x < -5) {
						rigidBody.velocity = new Vector2 (rigidBody.velocity.x + KnockbackCounterplay, rigidBody.velocity.y);
					} else
						KnockbackEvent = false;
				}
			}

		} else {

			if (Input.GetAxisRaw (HorizontalAxis) < 0) {
				xmovement = -1;
				x.transform.localScale = new Vector3(-Mathf.Abs(x.transform.localScale.x),x.transform.localScale.y,x.transform.localScale.z);
				if (GameMode == 2) {
					x.transform.parent = transform;
					x.transform.localPosition = new Vector3(-1.58f, -1.05f, 0);
				}
				if (weaponcode >= 5 && weaponcode <= 8) {
					x.transform.parent = transform;
					x.transform.localPosition = new Vector3 (-1f, -0.9f, 0);
				}
				if (KnockbackEvent == false) {
					rigidBody.velocity = new Vector2 (xmovement * Speed, rigidBody.velocity.y);
				} else {
					if (KnockbackDirection == 1) {
						if (rigidBody.velocity.x > 5) {
							rigidBody.velocity = new Vector2 (rigidBody.velocity.x - KnockbackCounterplay, rigidBody.velocity.y);
						} else
							KnockbackEvent = false;
					} else {
						if (rigidBody.velocity.x < -5) {
							rigidBody.velocity = new Vector2 (rigidBody.velocity.x + KnockbackCounterplay * 0.25f, rigidBody.velocity.y);
						} else
							KnockbackEvent = false;
					}
				}
			} else {

				if(KnockbackEvent == true)
				{
					if (KnockbackDirection > 0) {
						if (rigidBody.velocity.x - KnockbackCounterplay > 0) {
							rigidBody.velocity = new Vector2 (rigidBody.velocity.x - KnockbackCounterplay, rigidBody.velocity.y);
						} else {
							KnockbackEvent = false;
						}
					} else {
						if (rigidBody.velocity.x + KnockbackCounterplay < 0) {
							rigidBody.velocity = new Vector2 (rigidBody.velocity.x + KnockbackCounterplay, rigidBody.velocity.y);
						} else {
							KnockbackEvent = false;
						}
					}
				}
				if (KnockbackEvent == false)
					rigidBody.velocity = new Vector2 (0, rigidBody.velocity.y);
			}		
		}
		Anim.SetFloat ("Speed", xmovement);

		if (Input.GetAxisRaw (VerticalAxis) > 0) {
			if (JumpPressed == false) {
				clickedW = true;
				if (isGrounded) {
					jumpCount = jumpCount - 1;
					rigidBody.velocity = new Vector2 (rigidBody.velocity.x, jumpSpeed);
				} else {
					if (jumpCount > 0) {
						jumpCount = 0;
						rigidBody.velocity = new Vector2 (rigidBody.velocity.x, jumpSpeed);
					}
				}
				JumpPressed = true;
			}
		} else {
			JumpPressed = false;
		}    


		//PLATFORM MOVEMENT

		if (Input.GetAxisRaw (VerticalAxis) < 0) {
			if (DownPressed == false) {
				if (isGrounded) {
					ignoringcollision = true;
				}

				DownPressed = true;
			}
		} else {
			DownPressed = false;
		}


		if (ignoringcollision) {
			if (clickedW == false) { // NORMAL COLLISION
				if ((playerposition.y + (playersize.y / 2)) > (platformposition.y - (platformsize.y / 2))) {
					Physics2D.IgnoreCollision (d, GetComponent<Collider2D> ());
				} else {
					Physics2D.IgnoreCollision (d, GetComponent<Collider2D> (), false);		
					ignoringcollision = false;
				}
			} else { // COLLISION AFTER JUMP
				if ((playerposition.y - (playersize.y / 2)) < (platformposition.y + (platformsize.y / 2))) {
					Physics2D.IgnoreCollision (d, GetComponent<Collider2D> ());
				} else {
					Physics2D.IgnoreCollision (d, GetComponent<Collider2D> (), false);		
					ignoringcollision = false;
				}
			}
		} else
			clickedW = false;
		
	}

	void Shoot() {
		
		if (!CanFire && GameMode == 1) {
			ReloadTimer -= Time.deltaTime;
			if (ReloadTimer > 0)
				CanFire = false;
			else {
				CanFire = true;
				ReloadTimer = ReloadTime;
				Destroy (x);
				x = Instantiate (pistol);
				FindObjectOfType<AudioManager> ().Play ("Gun_Spawn");
				x.transform.parent = transform;
				x.transform.localPosition = new Vector3 (0, -1.28f, 0);
				if(movementdirection == -1)
					x.transform.localScale = new Vector3(-Mathf.Abs(x.transform.localScale.x), x.transform.localScale.y, x.transform.localScale.z);
				haspistol = true;
				fireRate = 0.3f;
				Bullets = 10;
			}
		} 

		if (Input.GetAxisRaw (FireAxis) > 0 && Time.time > nextFire && CanFire == true && readytofire == true) {

			if (Bullets > 0) {
				temp.transform.position = shotSpawn.transform.position;
				shotClone = Instantiate (temp) as GameObject;
				shotClone.tag = GameObjectName;
			}

			if (GameMode == 2 && Bullets>0) {
				FindObjectOfType<AudioManager> ().Play ("Laser_Shot");
				shotClone.transform.localScale = new Vector3 (1.2f, 0.25f, 1);
				shotClone.GetComponent<Mover> ().KnockbackForce = KnockbackForce;
			} else {
				if (haspistol) {
					FindObjectOfType<AudioManager> ().Play ("Pistol_Shot");
					KnockbackForce = 15;
					shotClone.transform.localScale = new Vector3 (0.6f, 0.4f, 1);
					shotClone.GetComponent<Mover> ().KnockbackForce = KnockbackForce;
				} else {
					switch (weaponcode) {
					case 1:case 2:case 3:case 4://RIFLE
						FindObjectOfType<AudioManager> ().Play ("Rifle_Shot");
						shotClone.transform.localScale = new Vector3 (0.6f, 0.4f, 1);
						shotClone.GetComponent<Mover> ().KnockbackForce = KnockbackForce;
						break;

					case 5:case 6:case 7:case 8://SNIPER
						FindObjectOfType<AudioManager> ().Play ("Sniper_Shot");
						shotClone.transform.localScale = new Vector3 (1.4f, 0.7f, 1);
						shotClone.GetComponent<Mover> ().KnockbackForce = KnockbackForce;
						break;

					case 9:case 10://MIMIGUN
						FindObjectOfType<AudioManager> ().Play ("Minigun_Shot");
						shotClone.transform.localScale = new Vector3 (0.6f, 0.4f, 1);
						shotClone.GetComponent<Mover> ().KnockbackForce = KnockbackForce;
						break;
					}
				}
			}

			if (Bullets > 1) {
				Bullets -= 1;
			} else {
				if (GameMode == 1) {
					if (haspistol) {
						CanFire = false;
					} else {
						Destroy (x);
						x = Instantiate (pistol);
						x.transform.parent = transform;
						x.transform.localPosition = new Vector3 (0f, -1.28f, 0);
						if (movementdirection == -1)
							x.transform.localScale = new Vector3 (-Mathf.Abs (x.transform.localScale.x), x.transform.localScale.y, x.transform.localScale.z);
						haspistol = true;
						fireRate = 0.3f;
						Bullets = 10;
					}
				} else {
					Bullets = 0;
				}
			}
			nextFire = Time.time + fireRate;﻿
		}    
	}

	void VisualIndicators() {

		if (playerposition.y > 7) {
			usedflag.SetActive (true);
			usedflag.transform.position = new Vector3 (playerposition.x, 6.2f, 0);
		} else
			usedflag.SetActive (false);
		
		if (CanFire == true) {
			TextObject.text = Bullets.ToString ();
		} else {
			TextObject.text = "RECARREGANDO";
		}

		if (isBlinking) {
			blinkingtime -= Time.deltaTime;
			if (blinkingtime < 0.0f) {
				GameObject.Find ("Bottom_Wall").GetComponent<GroundLimit> ().Respawn (gameObject);
			} else {
				colorswitchtime -= Time.deltaTime;
				if (colorswitchtime < 0.0f) {
					if (gameObject.GetComponent<SpriteRenderer> ().material.color == Color.white)
						gameObject.GetComponent<SpriteRenderer> ().material.color = Color.red;
					else
						gameObject.GetComponent<SpriteRenderer> ().material.color = Color.white;
					colorswitchtime = 0.2f;
				}

			}
		}
	}

	void Timers() {

		if (weaponsoundflag == false) {
			weaponsounddelay -= Time.deltaTime;
			if (weaponsounddelay < 0.0f) {
				FindObjectOfType<AudioManager> ().Play ("Gun_Spawn");
				weaponsoundflag = true;
			}
		}

		shieldtime -= Time.deltaTime;
		if ( shieldtime < 0.0f )
		{
			flag = false;
			shield.SetActive(false);
		}

		speedtime -= Time.deltaTime;
		if ( speedtime < 0.0f )
		{
			Speed = 5f;
			gameObject.GetComponent<TrailRenderer> ().enabled = false;
		}

		PickupTime -= Time.deltaTime;
		if ( PickupTime < 0.0f )
		{
			readytofire = true;
			PickupTime = 0.4f;
		}

	}

	void GotAirdrop (GameObject airdrop)
	{
		CanFire = true;
		readytofire = false;
		haspistol = false;
		prevweaponcode = weaponcode;
		weaponcode = Random.Range (1, 11);
		Destroy (airdrop);

		switch (weaponcode) {
		case 1:case 2:case 3:case 4://RIFLE
			if (prevweaponcode >= 1 && prevweaponcode < 4) {
				Bullets += 40;
			} else {
				Destroy (x);
				x = Instantiate (rifle);
				Bullets = 40;
				fireRate = 0.1f;
				x.transform.parent = transform;
				x.transform.localPosition = new Vector3 (0.1f, -1f, 0);
				KnockbackForce = 18;
			}
			break;

		case 5:case 6:case 7:case 8://SNIPER
			if (prevweaponcode >= 5 && prevweaponcode<= 8) {
				Bullets += 7;
			} else {
				Destroy (x);
				x = Instantiate (sniper);
				Bullets = 7;
				fireRate = 0.8f;
				x.transform.parent = transform;
				x.transform.localPosition = new Vector3 (1f, -0.9f, 0);
				KnockbackForce = 25;
			}
			break;

		case 9:case 10://MIMIGUN
			if (prevweaponcode >= 9) {
				Bullets += 100;
			} else {
				Destroy (x);
				x = Instantiate (minigun);	
				Bullets = 100;
				fireRate = 0.05f;
				x.transform.parent = transform;
				x.transform.localPosition = new Vector3 (0, -1.38f, 0);
				KnockbackForce = 14;
			}
			break;
		}

		if (movementdirection == -1) 
		{
            x.transform.localScale = new Vector3(-Mathf.Abs(x.transform.localScale.x), x.transform.localScale.y, x.transform.localScale.z);
            if (weaponcode >= 5 && weaponcode <= 8) 
			{
				x.transform.localPosition = new Vector3 (-1f, -0.9f, 0);
			}
		}

	}

	void GotPowerUp(GameObject powerup)
	{
		FindObjectOfType<AudioManager> ().Play ("Power_Up");
		Destroy (powerup);
		PowerUpCode = GameObject.Find("GameLogic").GetComponent<Airdrop>().PowerUpCode;
		if (GameObjectName == "Player 1") {
			Lives = GameObject.Find ("Bottom_Wall").GetComponent<GroundLimit> ().LivesP1;
			GameObject.Find ("GameLogic").GetComponent<Airdrop> ().pickedpowerup1 = true;
		} else {
			Lives = GameObject.Find ("Bottom_Wall").GetComponent<GroundLimit> ().LivesP2;
			GameObject.Find ("GameLogic").GetComponent<Airdrop> ().pickedpowerup2 = true;
		}
		switch (PowerUpCode) 
		{
		case 1:
			if (GameMode == 1) {
				if (haspistol)
					Bullets = Mathf.RoundToInt (Bullets + (10 * 0.5f));
				else {
					switch (weaponcode) {
					case 1:case 2:case 3:case 4://RIFLE
						Bullets = Mathf.RoundToInt (Bullets + (40 * 0.5f));
						break;

					case 5:case 6:case 7:case 8://SNIPER
						Bullets = Mathf.RoundToInt (Bullets + (7 * 0.5f));
						break;

					case 9:case 10://MIMIGUN
						Bullets = Mathf.RoundToInt (Bullets + (100 * 0.5f));
						break;
					}
				}
			} else
				Bullets += 10;
		    break;

		case 2:
			Lives += 1;
			if (GameObjectName == "Player 1") {
				LivesP1Text.text = string.Concat("x ",Lives.ToString());
				GameObject.Find ("Bottom_Wall").GetComponent<GroundLimit> ().LivesP1 = Lives;
			} else {
				LivesP2Text.text = string.Concat("x ",Lives.ToString());
				GameObject.Find ("Bottom_Wall").GetComponent<GroundLimit> ().LivesP2 = Lives;
			}
			break;

		case 3:
			Speed = 7;
			speedtime = 12f;
			gameObject.GetComponent<TrailRenderer> ().enabled = true;
			break;

        case 4:
            flag = true;
            shieldtime = powerupshieldtime;
            shield.SetActive(true);
            break;
		}
	}

	void Knockback(GameObject bullet) {

		if (riggedknockback == false) { // NORMAL KNOCKBACK
			BulletVelocity = bullet.gameObject.GetComponent<Rigidbody2D> ().velocity.x;
			if (BulletVelocity > 0)
				KnockbackDirection = 1;
			else
				KnockbackDirection = -1;
			OpponentKnockbackForce = bullet.GetComponent<Mover> ().KnockbackForce;
		} else {
			OpponentKnockbackForce = GameObject.Find (bullet.tag).GetComponent<Movement> ().KnockbackForce;
			KnockbackDirection = GameObject.Find (bullet.tag).GetComponent<Movement> ().movementdirection;
		}

		rigidBody.velocity = new Vector2 (OpponentKnockbackForce*KnockbackDirection, rigidBody.velocity.y);
		KnockbackEvent = true;
		riggedknockback = false;

		if (GameMode == 2) {
			isBlinking = true;
		}
	}

	void OnCollisionEnter2D(Collision2D c)
	{

		a = c.gameObject;

		if (a.layer == airdroplayer) 
			GotAirdrop(a);

		if (a.layer == groundlayer) {
			d = a.GetComponent<Collider2D> ();
			platformposition = d.gameObject.transform.position;
			platformsize = d.gameObject.transform.lossyScale;
			if (playerposition.y > platformposition.y) {
				isGrounded = true;
				jumpCount = 2;
			}
		}

	}

	void OnCollisionExit2D(Collision2D c)
	{
		a = c.gameObject;
		if (a.layer == groundlayer) {
			isGrounded = false;
		}

	}

	void OnTriggerEnter2D(Collider2D c) {

		a = c.gameObject;

		if (a.layer == poweruplayer) 
		{
			GotPowerUp(a);
			pickedpowerup = true;
		}	

		if (a.layer == bulletlayer && a.tag != GameObjectName) {
			if (a.GetComponent<Rigidbody2D> ().velocity.x == 0) { // objeto ainda nao instanciou
				riggedknockback = true;
			}
			Destroy (a);
			if (flag == false) //PROTECAO SHIELD
				Knockback (a);	
		}
	}

}