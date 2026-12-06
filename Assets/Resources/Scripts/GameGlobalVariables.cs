using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class GameGlobalVariables : MonoBehaviour {

	public InputField GlobalLives;
	public InputField P1IB,P2IB;
	private int Lives;
	private string P1Name;
	private string P2Name;
	public int P1PrefabNumber,P2PrefabNumber;
	public ToggleGroup ToggleGroup;
	public int RadioButtonNumber;

	public GameObject Canvas;
	private Object prefab;

	public void SetGlobalVariables() {
		if (GlobalLives.text == "")
			Lives = 10;
		else
			Lives = int.Parse (GlobalLives.text);
		if(P1IB.text=="")
			P1Name = "Player 1";
		else
			P1Name = P1IB.text;
		if(P2IB.text=="")
			P2Name = "Player 2";
		else
			P2Name = P2IB.text;
		P1PrefabNumber = Canvas.GetComponent<ItemSelection> ().itemSpotP1;
		P2PrefabNumber = Canvas.GetComponent<ItemSelection> ().itemSpotP2;
		RadioButtonNumber = int.Parse(ToggleGroup.ActiveToggles().FirstOrDefault().name);

		PlayerPrefs.SetInt("Lives",Lives);
		PlayerPrefs.SetString ("P1Name", P1Name);
		PlayerPrefs.SetString ("P2Name", P2Name);
		PlayerPrefs.SetInt ("P1PrefabNumber",P1PrefabNumber);
		PlayerPrefs.SetInt ("P2PrefabNumber",P2PrefabNumber);
		PlayerPrefs.SetInt ("GamemodeNumber",RadioButtonNumber);
		PlayerPrefs.Save ();
	}
		
}
