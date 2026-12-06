using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ItemSelection : MonoBehaviour {

	public Image P1Image,P2Image,MapImage;
	public List<Sprite> P1Sprites = new List<Sprite>();
	public List<Sprite> P2Sprites = new List<Sprite>();
	public List<Sprite> MapSprites = new List<Sprite>();
	public int itemSpotP1 = 0;
	public int itemSpotP2 = 0;
	public int itemSpotMap = 0;

	public void RightSelectionP1() {
		if (itemSpotP2 == 0 && itemSpotP1 == 9)
			itemSpotP1 = 1;
		else {
			if (itemSpotP1 + 1 != itemSpotP2) {
				if (itemSpotP1 < P1Sprites.Count - 1)
					itemSpotP1++;
				else
					itemSpotP1 = 0;
			} else {
				if (itemSpotP1 < P1Sprites.Count - 2)
					itemSpotP1 += 2;
				else
					itemSpotP1 = 0;
			}
		}
		P1Image.sprite = P1Sprites [itemSpotP1];
	}

	public void LeftSelectionP1() {
		if (itemSpotP2 == 9 && itemSpotP1 == 0)
			itemSpotP1 = 9;
		else {
			if (itemSpotP1 - 1 != itemSpotP2) {
				if (itemSpotP1 > 0)
					itemSpotP1--;
				else
					itemSpotP1 = P1Sprites.Count - 1;
				
			} else {
				if (itemSpotP1 > 1)
					itemSpotP1 -= 2;
				else
					itemSpotP1 = P1Sprites.Count - 1;
				
			}
		}
		P1Image.sprite = P1Sprites [itemSpotP1];
	}

	public void RightSelectionP2() {
		if (itemSpotP1 == 0 && itemSpotP2 == 9)
			itemSpotP2 = 1;
		else {
			if (itemSpotP2 + 1 != itemSpotP1) {
				if (itemSpotP2 < P2Sprites.Count - 1)
					itemSpotP2++;
				else
					itemSpotP2 = 0;
				
			} else {
				if (itemSpotP2 < P2Sprites.Count - 2)
					itemSpotP2 += 2;
				else
					itemSpotP2 = 0;
				
			}
		}
		P2Image.sprite = P2Sprites [itemSpotP2];
	}

	public void LeftSelectionP2() {
		if (itemSpotP1 == 9 && itemSpotP2 == 0)
			itemSpotP2 = 9;
		else {
			if (itemSpotP2 - 1 != itemSpotP1) {
				if (itemSpotP2 > 0)
					itemSpotP2--;
				else
					itemSpotP2 = P2Sprites.Count - 1;
				
			} else {
				if (itemSpotP2 > 1)
					itemSpotP2 -= 2;
				else
					itemSpotP2 = P2Sprites.Count - 1;
				
			}
		}
		P2Image.sprite = P2Sprites [itemSpotP2];
	}

	public void RightSelectionMap() {
		if (itemSpotMap < MapSprites.Count - 1)
			itemSpotMap++;
		else
			itemSpotMap = 0;
		MapImage.sprite = MapSprites [itemSpotMap];
	}

	public void LeftSelectionMap() {
		if (itemSpotMap > 0)
			itemSpotMap--;
		else
			itemSpotMap = MapSprites.Count - 1;
		MapImage.sprite = MapSprites [itemSpotMap];
	}

	public void LoadLevel() {
			SceneManager.LoadScene ((string.Concat("Map_",itemSpotMap + 1).ToString()),LoadSceneMode.Single);
	}

}
