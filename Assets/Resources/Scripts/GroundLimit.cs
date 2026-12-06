using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GroundLimit : MonoBehaviour {

	private GameObject temp;
	public GameObject Player1,Player2;
    public GameObject p1, p2;
    public string GameObjectName;
	public int Lives,LivesP1,LivesP2;
	public string P1Name,P2Name;
	public Text LivesP1Text,LivesP2Text;
	public Text NameP1Text,NameP2Text;
	public Image P1,P2;
	private float TimeLeft;
	public string PathP1, PathP2,P1PrefabName,P2PrefabName;
	public string P1SpriteName,P2SpriteName;
	public int P1PrefabNumber,P2PrefabNumber;
    public bool pickedpowerup1,pickedpowerup2;
    private bool gameRunning;
	public Camera BulletCamera;
	public GameObject x;

	void Start() {
        p1 = GameObject.Find("p1");
        p2 = GameObject.Find("p2");
        Lives = PlayerPrefs.GetInt ("Lives");
		LivesP1 = LivesP2 = Lives;
		P1Name = PlayerPrefs.GetString ("P1Name");
		P2Name = PlayerPrefs.GetString ("P2Name");
		LivesP1Text.text = string.Concat("x ",LivesP1.ToString());
		LivesP2Text.text = string.Concat("x ",LivesP2.ToString());
		NameP1Text.text = P1Name;
		NameP2Text.text = P2Name;
		TimeLeft = 3f;
		gameRunning = true;

		P1PrefabNumber=PlayerPrefs.GetInt ("P1PrefabNumber");
		P2PrefabNumber=PlayerPrefs.GetInt ("P2PrefabNumber");
		P1PrefabName = string.Concat ("Player",P1PrefabNumber,"R");
		P2PrefabName = string.Concat ("Player",P2PrefabNumber,"L");
		PathP1 = string.Concat("Prefabs/",P1PrefabName);
		Player1 = Resources.Load (PathP1) as GameObject;
		PathP2 = string.Concat("Prefabs/",P2PrefabName);
		Player2 = Resources.Load (PathP2) as GameObject;

		P1SpriteName = string.Concat ("Sprite",P1PrefabNumber,"R");
		PathP1 = string.Concat("Sprites/",P1SpriteName);
		P1.sprite = Resources.Load<Sprite> (PathP1);
		P2SpriteName = string.Concat ("Sprite",P2PrefabNumber,"L");
		PathP2 = string.Concat("Sprites/",P2SpriteName);
		P2.sprite = Resources.Load<Sprite> (PathP2);
	}
		
	void Update() {
        if (gameRunning == false) {
			TimeLeft -= Time.deltaTime;
			if (TimeLeft <= 0.0f)
				GameObject.Find ("GameLogic").GetComponent<PublicFunctions> ().LoadCustomize ();
		}

	}

	public void Respawn(GameObject c) {
		FindObjectOfType<AudioManager> ().Play ("Fall_Damage");
		GameObjectName = c.name;
		if (c.gameObject.name == "Player 1") {
			p1.SetActive (true);
			pickedpowerup1 = GameObject.Find ("Player 1").GetComponent<Movement> ().pickedpowerup;
			Destroy (c.gameObject);
			LivesP1 -= 1;
			LivesP1Text.text = string.Concat ("x ", LivesP1.ToString ());
			if (LivesP1 == 0) {
				PlayerPrefs.SetInt ("PlayerWon", 2);
				PlayerPrefs.Save ();
				Destroy (GameObject.Find ("p1"));
				Camera.main.GetComponent<CameraFollow> ().enabled = true;
				BulletCamera.GetComponent<CameraFollow> ().enabled = true;
				gameRunning = false;
				x.SetActive (true);
				x.transform.parent = GameObject.Find ("Player 2").transform;
				x.transform.localPosition = new Vector3 (0f, 5f, 0);
				LivesP1Text.text = LivesP2Text.text = NameP1Text.text = NameP2Text.text = "";
			} else {
				temp = Instantiate (Player1) as GameObject;
				temp.name = GameObjectName;
				temp.transform.position = new Vector3 (-1, 40, 0);
				if (pickedpowerup1 == true)
					temp.GetComponent<Movement> ().pickedpowerup = true;
			}
		} else {
			if (c.gameObject.name == "Player 2") {
				p2.SetActive (true);
				pickedpowerup2 = GameObject.Find ("Player 2").GetComponent<Movement> ().pickedpowerup;
				Destroy (c.gameObject);
				LivesP2 -= 1;
				LivesP2Text.text = string.Concat ("x ", LivesP2.ToString ());
				if (LivesP2 == 0) {
					PlayerPrefs.SetInt ("PlayerWon", 1);
					PlayerPrefs.Save ();
					Destroy (GameObject.Find ("p2"));
					Camera.main.GetComponent<CameraFollow> ().enabled = true;
					BulletCamera.GetComponent<CameraFollow> ().enabled = true;
					gameRunning = false;
					x.SetActive (true);
					x.transform.parent = GameObject.Find ("Player 1").transform;
					x.transform.localPosition = new Vector3 (0f, 5f, 0);
					LivesP1Text.text = LivesP2Text.text = NameP1Text.text = NameP2Text.text = "";
				} else {
					temp = Instantiate (Player2) as GameObject;
					temp.name = GameObjectName;
					temp.transform.position = new Vector3 (1, 40, 0);
					if (pickedpowerup2 == true)
						temp.GetComponent<Movement> ().pickedpowerup = true;
				}
			}
		}
	}

	void OnCollisionEnter2D(Collision2D c)
	{
		Respawn (c.gameObject);
	}
}