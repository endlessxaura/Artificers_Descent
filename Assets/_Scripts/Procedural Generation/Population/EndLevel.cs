using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndLevel : MonoBehaviour {
	/*Public Properties*/
	public int nextScene;
	public AudioSource sound;
	public ParticleSystem emitter;
	public bool spawnNewPlayer;

	/*Private Properties*/
	GameObject loadingScreen;
	bool loadLevel;
	float counter;

	// Use this for initialization
	void Start () {

		//Getting the loading screen
		loadingScreen = GameObject.FindGameObjectWithTag("Loading Screen");

		//Setting start variables
		loadLevel = false;
		counter = 0;
	}
	
	// Update is called once per frame
	void Update () {
		if (loadLevel) {
			if (counter < 1) {
				counter += Time.deltaTime;
			} else {

				//Enabling the loading screen
				if (loadingScreen != null) {
					loadingScreen.SetActive (true);
				}

				//Loading the scene
				SceneManager.LoadScene (nextScene);
			}
		}
	}

	void OnTriggerEnter(Collider other){
		//POST: ends the level when the player steps on it
		if (other.CompareTag ("Player")) {

			//Ensuring the camera and the player stay if specified
			if (spawnNewPlayer) {
				Destroy (other.gameObject);
			} else {
				DontDestroyOnLoad (other.gameObject);
				PlayerController controller = other.GetComponent<PlayerController> ();
			}
			DontDestroyOnLoad (Camera.main);

			//Incrementing level counter
			GameObject levelCounter = GameObject.FindGameObjectWithTag("Level Counter");
			if (levelCounter != null) {
				LevelCounter count = levelCounter.GetComponent<LevelCounter> ();
				count.levelCount++;
			}

			//Obfuscating the player and playing the sequence
			emitter.Play ();
			sound.Play ();

			//Loading the level
			loadLevel = true;
		}
	}
}
