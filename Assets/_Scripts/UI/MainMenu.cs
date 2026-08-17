using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour {

	/*Public Properties*/
	public int startIndex;
	public AudioClip clickSound;

	/*Components*/
	AudioSource source;

	//Use this for initialization
	void Start() {
		source = GetComponent<AudioSource> ();
	}

	//Functions
	public void LoadStartLevel(){
		//POST: loads the starting level
		SceneManager.LoadScene(startIndex);
	}

	public void QuitGame(){
		//POST: Quits the game
		Application.Quit();
	}

	public void PlayClickSound(){
		//POST: plays the click sound
		source.PlayOneShot(clickSound);
	}
}
