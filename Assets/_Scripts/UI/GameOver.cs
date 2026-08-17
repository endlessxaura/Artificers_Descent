using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour {

	/*Public Properties*/
	public Image image;
	public Text text;
	public int mainMenuIndex;

	/*Private Properties*/
	PlayerController player;
	float counter;

	/*Components*/
	AudioSource source;

	// Use this for initialization
	void Start () {
		//Obtaining player
		GameObject playerObject = GameObject.FindGameObjectWithTag ("Player");
		if (playerObject != null) {
			player = playerObject.GetComponent<PlayerController> ();
		}

		//Getting components
		source = GetComponent<AudioSource> ();
	}

	// Update is called once per frame
	void Update () {
		if (player != null) {
			if (player.statTracker.IsDead ()) {

				//Playing game over sound
				if (!source.isPlaying) {
					source.Play ();
				}

				//3 seconds to main menu
				if (counter < 5) {
					counter += Time.deltaTime;

					//Setting image alpha
					Color newAlpha = image.color;
					float alpha = newAlpha.a + (Time.deltaTime / 3);
					newAlpha.a = alpha < 1 ? alpha : 1;
					image.color = newAlpha;

					//Setting text alpha
					newAlpha = text.color;
					alpha = newAlpha.a + (Time.deltaTime / 3);
					newAlpha.a = alpha < 1 ? alpha : 1;
					text.color = newAlpha;
				} else {
					Destroy (Camera.main);
					SceneManager.LoadScene (mainMenuIndex);
				}
			}
		} else {
			GameObject playerObject = GameObject.FindGameObjectWithTag ("Player");		
			if (playerObject != null) {
				player = playerObject.GetComponent<PlayerController> ();
			}
		}
	}
}
