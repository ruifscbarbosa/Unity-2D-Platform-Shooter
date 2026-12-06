using UnityEngine.Audio;
using System;
using UnityEngine;

public class AudioManager : MonoBehaviour {

	public static AudioManager Instance;
	public Sound[] sounds;

	void Start() {
		Play ("Main_Theme");
	}

	void Awake () {

		DontDestroyOnLoad (gameObject);

		if (Instance == null)
			Instance = this;
		else {
			Destroy (gameObject);
			return;
		}
		foreach (Sound a in sounds) 
		{
			a.source = gameObject.AddComponent<AudioSource> ();
			a.source.clip = a.clip;
			if(a.name.Contains("music") || a.name == "Main_Theme")
				a.source.volume = PlayerPrefs.GetFloat ("MusicVolume");
			else
				a.source.volume = PlayerPrefs.GetFloat ("SoundVolume");
			a.source.loop = a.loop;
		}
	}

	public void Play(string name)
	{
		Sound a = Array.Find (sounds, sound => sound.name == name);
		if(a==null)
			return;
		if(a.name.Contains("music") || a.name == "Main_Theme")
			a.source.Play();
		else
			a.source.PlayOneShot (a.clip);
	}

	public void Stop(string name) {
		Sound a = Array.Find (sounds, sound => sound.name == name);
		if (a == null) {
			return;
		}
		a.source.Stop();
	}

	public void SetMusicVolume(float number) {
		Sound a;
		int i;
		for (i = 1; i <= 4; i++) {
			a = Array.Find (sounds, sound => sound.name == String.Concat("music",i.ToString()));
			a.source.volume = number;
		}
		a = Array.Find (sounds, sound => sound.name == "Main_Theme");
		a.source.volume = number;
	}

	public void SetSoundVolume(float number) {
		foreach (Sound a in sounds) {
			if (a.clip.name.Contains ("Sound_Effect")) {
				a.source.volume = number;
			}
		}

	}
}