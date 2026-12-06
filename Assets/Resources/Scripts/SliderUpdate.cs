using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SliderUpdate : MonoBehaviour {

	private float SoundSliderValue,MusicSliderValue;
	private int SoundInputFieldValue,MusicInputFieldValue;
	public Slider SoundSlider,MusicSlider;
	public InputField SoundInputField,MusicInputField;
	public Dropdown m_Resolution,m_Quality;
	private List<string> m_ResOptions = new List<string>();
	private List<string> m_QualityOptions = new List<string>();
	private int IndexOption;
	private int i,j;
	private int SoundVolume,MusicVolume;

	void Start() {
		if (PlayerPrefs.HasKey ("SoundVolume") == false)
			SoundInputField.text = "100";
		else {
			SoundVolume = Mathf.RoundToInt(PlayerPrefs.GetFloat ("SoundVolume") * 100);
			SoundInputField.text = SoundVolume.ToString();
		}
		if (PlayerPrefs.HasKey ("MusicVolume") == false)
			MusicInputField.text = "100";
		else {
			MusicVolume = Mathf.RoundToInt(PlayerPrefs.GetFloat ("MusicVolume") * 100);
			MusicInputField.text = MusicVolume.ToString();
		}

		m_Resolution.ClearOptions ();
		Resolution[] resolutions = Screen.resolutions;
		i = -1;
		foreach (Resolution res in resolutions) {
			i++;
			m_ResOptions.Add (res.width + "x" + res.height);
			if (Screen.width == res.width && Screen.height == res.height)
				j = i;
		}
		m_Resolution.AddOptions(m_ResOptions);
		m_Resolution.value = j;

		m_Quality.ClearOptions ();
		i = -1;
		j = QualitySettings.GetQualityLevel ();
		foreach (string quality in QualitySettings.names) {
			i++;
			m_QualityOptions.Add (quality);
		}
		m_Quality.AddOptions(m_QualityOptions);
		m_Quality.value = j;
	}

	public void OnSoundSliderValueChanged() {
		SoundSliderValue = SoundSlider.value;
		SoundInputField.text = SoundSliderValue.ToString();
	}

	public void  OnSoundInputFieldValueChanged() {
		if(SoundInputField.text == "")
			SoundInputFieldValue = 0;
		else
			SoundInputFieldValue = int.Parse (SoundInputField.text);
		SoundSlider.value = SoundInputFieldValue;
	}

	public void OnMusicSliderValueChanged() {
		MusicSliderValue = MusicSlider.value;
		MusicInputField.text = MusicSliderValue.ToString();
	}

	public void OnMusicInputFieldValueChanged() {
		if(MusicInputField.text == "")
			MusicInputFieldValue = 0;
		else
			MusicInputFieldValue = int.Parse (MusicInputField.text);
		MusicSlider.value = MusicInputFieldValue;
	}

	public void OnResolutionOptionSelected() {
		IndexOption = m_Resolution.value;
		Screen.SetResolution (Screen.resolutions [IndexOption].width,Screen.resolutions [IndexOption].height,true);
	}

	public void OnQualityOptionSelected() {
		IndexOption = m_Quality.value;
		QualitySettings.SetQualityLevel (IndexOption,false);
	}

	public void SetSound() {
		PlayerPrefs.SetFloat ("SoundVolume",SoundInputFieldValue/100f);
		PlayerPrefs.SetFloat ("MusicVolume",MusicInputFieldValue/100f);
		PlayerPrefs.Save ();
		FindObjectOfType<AudioManager> ().SetMusicVolume (MusicInputFieldValue/100f);
		FindObjectOfType<AudioManager> ().SetSoundVolume (SoundInputFieldValue / 100f);
	}
}
