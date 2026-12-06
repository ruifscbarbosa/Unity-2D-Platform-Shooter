using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageRandomizer : MonoBehaviour {

	public Canvas MainCanvas;
	public Image P1,P2;
	public int rndnumber1,rndnumber2;

	void Start () {
		rndnumber1 = Random.Range(0,10);
		MainCanvas.GetComponent<ItemSelection> ().itemSpotP1 = rndnumber1;
		P1.sprite = MainCanvas.GetComponent<ItemSelection> ().P1Sprites[rndnumber1];

		rndnumber2 = rndnumber1;
		while(rndnumber2==rndnumber1)
			rndnumber2 = Random.Range(0,10);
		MainCanvas.GetComponent<ItemSelection> ().itemSpotP2 = rndnumber2;
		P2.sprite = MainCanvas.GetComponent<ItemSelection> ().P2Sprites[rndnumber2];
	}

}
