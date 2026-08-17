using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour {

	/*Public Properties*/
	public int mainMenuIndex;

	/*Private Properties*/
	private Image image;
	private bool active;

	//Use this for initialization
	void Start() {
		//Getting components
		image = GetComponent<Image>();

		//Initializing
		Deactivate();
	}

	void Update() {
		if (Input.GetKeyDown (KeyCode.Escape)) {
			if (active) {
				Deactivate ();
			} else {
				Activate ();
			}
		}
	}

	public void Activate() {
		//POST: activates the menu
		image.enabled = true;
		for (int i = 0; i < transform.childCount; i++) {
			transform.GetChild (i).gameObject.SetActive (true);
		}
		Time.timeScale = 0;
		active = true;
	}

	public void Deactivate() {
		//POST: deactivates the menu
		image.enabled = false;
		for (int i = 0; i < transform.childCount; i++) {
			transform.GetChild (i).gameObject.SetActive (false);
		}
		Time.timeScale = 1;
		active = false;
	}

	public void LoadMainMenu(){
		//POST: loads the main menu
		Destroy(Camera.main);
		SceneManager.LoadScene(mainMenuIndex);
	}

	public void Quit(){
		//POST: Quits the game
		Application.Quit();
	}
}
