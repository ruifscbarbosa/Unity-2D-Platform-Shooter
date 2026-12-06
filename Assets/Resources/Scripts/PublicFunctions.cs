using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PublicFunctions : MonoBehaviour {

	public void SetToggleNumber(int number) {
		GameObject.Find ("GameLogic").GetComponent<GameGlobalVariables> ().RadioButtonNumber = number;
	}

	public void GetPlayersNames() {
		if (PlayerPrefs.HasKey ("P1Name") || PlayerPrefs.HasKey ("P2Name")) {
			GameObject.Find ("InputFieldP1").GetComponent<InputField> ().text = PlayerPrefs.GetString ("P1Name");
			GameObject.Find ("InputFieldP2").GetComponent<InputField> ().text = PlayerPrefs.GetString ("P2Name");
		}
	}

	//GET LOADED SCENE
	public Texture2D Crosshair;
	public Vector2 Hotspot;
	public int P1PrefabNumber,P2PrefabNumber;
	public string P1PrefabName,P2PrefabName,PathP1,PathP2;
	public GameObject P1Prefab,P2Prefab;
	public GameObject temp;
	private int rndmusic;
	private Scene scene;

	void OnEnable()
	{
		SceneManager.sceneLoaded += OnLevelFinishedLoading;
	}

	void OnDisable()
	{
		SceneManager.sceneLoaded -= OnLevelFinishedLoading;
	}

	void OnLevelFinishedLoading(Scene scene, LoadSceneMode mode)
	{
		Hotspot = new Vector2(Crosshair.width / 2, Crosshair.height / 2);
		if (scene.name.Contains ("Map_")) {
			FindObjectOfType<AudioManager> ().Stop ("Main_Theme");
			rndmusic = Random.Range (1,7);
			FindObjectOfType<AudioManager> ().Play (string.Concat("music",rndmusic));
			StaticVariables.musicplaying = rndmusic;

			Cursor.visible = false;
			P1PrefabNumber = PlayerPrefs.GetInt ("P1PrefabNumber");
			P2PrefabNumber = PlayerPrefs.GetInt ("P2PrefabNumber");
			P1PrefabName = string.Concat ("Player", P1PrefabNumber, "R");
			P2PrefabName = string.Concat ("Player", P2PrefabNumber, "L");

			PathP1 = string.Concat ("Prefabs/", P1PrefabName);
			P1Prefab = Resources.Load (PathP1) as GameObject;
			PathP2 = string.Concat ("Prefabs/", P2PrefabName);
			P2Prefab = Resources.Load (PathP2) as GameObject;

			temp = Instantiate (P1Prefab, new Vector3 (-6, 40, 0), Quaternion.identity);
			temp.name = "Player 1";
			temp = Instantiate (P2Prefab, new Vector3 (6, 40, 0), Quaternion.identity);
			temp.name = "Player 2";

			GameObject.Find ("GameLogic").GetComponent<Airdrop> ().scenenumber = int.Parse (scene.name.Substring (scene.name.Length - 1, 1));
		} else {
			Cursor.visible = true;
			if (scene.name == "Customize") {
				Cursor.SetCursor (null, Vector2.zero, CursorMode.Auto);
				GetPlayersNames ();
			} else
				Cursor.SetCursor (Crosshair, Hotspot, CursorMode.Auto);
		}
	}

	//LOAD SCENES

	public void LoadStartMenu()
	{
		Time.timeScale = 1f;
		FindObjectOfType<AudioManager> ().Stop (string.Concat("music",rndmusic));
		if (SceneManager.GetActiveScene ().name.Contains ("Map_")) {
			FindObjectOfType<AudioManager> ().Stop (string.Concat("music",StaticVariables.musicplaying));
			FindObjectOfType<AudioManager> ().Play ("Main_Theme");
		}
		SceneManager.LoadScene ("Start Menu",LoadSceneMode.Single);
	}

	public void LoadComoJogar()
	{
		SceneManager.LoadScene ("Como Jogar",LoadSceneMode.Single);
	}

	public void LoadArsenal()
	{
		SceneManager.LoadScene ("Arsenal",LoadSceneMode.Single);
	}

	public void LoadOpções()
	{
		SceneManager.LoadScene ("Opções",LoadSceneMode.Single);
	}

	public void LoadSair()
	{
		Application.Quit ();
	}

	public void LoadCustomize() {
		if (SceneManager.GetActiveScene ().name.Contains ("Map_")) {
			FindObjectOfType<AudioManager> ().Stop (string.Concat ("music", StaticVariables.musicplaying));
			FindObjectOfType<AudioManager> ().Play ("Main_Theme");
		}
		SceneManager.LoadScene ("Customize",LoadSceneMode.Single);
	}
}
