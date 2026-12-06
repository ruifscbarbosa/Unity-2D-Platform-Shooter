using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Airdrop : MonoBehaviour {

	public Transform airdropobject;
	public Transform ammo;
	public Transform medkit;
	public Transform speed;
	public Transform shield;
	public int PowerUpCode;
	public bool pickedpowerup1 = false;
	public bool pickedpowerup2 = false;
	private float xpowerup,ypowerup;
	public int scenenumber;

	private float timeleftdrop = 5.0f;
	private float timeleftpowerup = 7.0f;

	private float xDropPosition = 0;

	private Transform airdropspawn;
	private Transform powerupspawn;

	private int i = 0;
	public bool check = false;
	public int temp;
	private int GameMode;

	void Start() {
		GameMode = PlayerPrefs.GetInt ("GamemodeNumber");
	}

	void Update () {

		if (GameMode == 1) {
			//AIRDROP
			timeleftdrop -= Time.deltaTime;
			if (timeleftdrop <= 0.0f) { 
				xDropPosition = Random.Range (-10f, 10f);
				if (xDropPosition < -1 || xDropPosition > 1) {
					airdropspawn = Instantiate (airdropobject, new Vector3 (xDropPosition, 10, 0), Quaternion.identity);
					i++;
					airdropspawn.name = string.Concat ("airdrop", i);
					timeleftdrop = 15.0f;
				}
			}
		}
			
		timeleftpowerup -= Time.deltaTime;
		if ( timeleftpowerup <= 0.0f )
		{
			PowerUpCode = Random.Range(1,5);
			pickedpowerup1 = GameObject.Find("Player 1").GetComponent<Movement>().pickedpowerup;
			pickedpowerup2 = GameObject.Find("Player 2").GetComponent<Movement>().pickedpowerup;

			if ((check == true) && (pickedpowerup1 == false) && (pickedpowerup2 == false))
				Destroy ((powerupspawn as Transform).gameObject);
			else if(check==false)
				check = true;

			switch (PowerUpCode) 
			{
			case 1:
				switch (scenenumber) {
				case 1:
					powerupspawn = Instantiate (ammo, new Vector3 (0, 1.6f, 0), Quaternion.identity);
					break;
				case 2:case 4:
					powerupspawn = Instantiate (ammo, new Vector3 (0, 0.2f, 0), Quaternion.identity);
					break;
				case 3:
					powerupspawn = Instantiate (ammo, new Vector3 (0, -1.5f, 0), Quaternion.identity);
					break;
				case 5:
					powerupspawn = Instantiate (ammo, new Vector3 (0, 1f, 0), Quaternion.identity);
					break;
				case 6:
					powerupspawn = Instantiate (ammo, new Vector3 (0, -1f, 0), Quaternion.identity);
					break;
				}
				powerupspawn.transform.rotation = Quaternion.AngleAxis (-50, new Vector3 (0, 0, 1));
				break;

			case 2:
				switch (scenenumber) {
				case 1:
					powerupspawn = Instantiate (medkit, new Vector3 (0, 1.6f, 0), Quaternion.identity);
					break;
				case 2:case 4:
					powerupspawn = Instantiate(medkit, new Vector3(0, 0.2f, 0), Quaternion.identity);
					break;
				case 3:
					powerupspawn = Instantiate(medkit, new Vector3(0, -1.5f, 0), Quaternion.identity);
					break;
				case 5:
					powerupspawn = Instantiate(medkit, new Vector3(0, 1f, 0), Quaternion.identity);
					break;
				case 6:
					powerupspawn = Instantiate(medkit, new Vector3(0, -1f, 0), Quaternion.identity);
					break;
				}
				powerupspawn.transform.rotation = Quaternion.AngleAxis (-45, new Vector3(0,0,1));
				break;

			case 3:
				switch (scenenumber) {
				case 1:
					powerupspawn = Instantiate (speed, new Vector3 (0, 1.6f, 0), Quaternion.identity);
					break;
				case 2:case 4:
					powerupspawn = Instantiate(speed, new Vector3(0, 0.2f, 0), Quaternion.identity);
					break;
				case 3:
					powerupspawn = Instantiate(speed, new Vector3(0, -1.5f, 0), Quaternion.identity);
					break;
				case 5:
					powerupspawn = Instantiate(speed, new Vector3(0, 1f, 0), Quaternion.identity);
					break;
				case 6:
					powerupspawn = Instantiate(speed, new Vector3(0, -1f, 0), Quaternion.identity);
					break;
				}
				break;
			case 4:
				switch (scenenumber) {
				case 1:
					powerupspawn = Instantiate (shield, new Vector3 (0, 1.6f, 0), Quaternion.identity);
					break;
				case 2:case 4:
					powerupspawn = Instantiate(shield, new Vector3(0, 0.2f, 0), Quaternion.identity);
					break;
				case 3:
					powerupspawn = Instantiate(shield, new Vector3(0, -1.5f, 0), Quaternion.identity);
					break;
				case 5:
					powerupspawn = Instantiate(shield, new Vector3(0, 1f, 0), Quaternion.identity);
					break;
				case 6:
					powerupspawn = Instantiate(shield, new Vector3(0, -1f, 0), Quaternion.identity);
					break;
				}
				break;
			}
			GameObject.Find ("Player 1").GetComponent<Movement> ().pickedpowerup = false;
			GameObject.Find ("Player 2").GetComponent<Movement> ().pickedpowerup = false;
			timeleftpowerup = 20.0f;
		}
	}
}
