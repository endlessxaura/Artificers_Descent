using UnityEngine;
using System.Collections;

public class PlayerSpawner : ObjectSpawner {
	/// <summary>
	/// Set ready to true when you want to spawn
	/// </summary>

	/*Public Properties*/
	public ParticleSystem emitter;
	public AudioSource sound;
	public float cameraHeight;

	/*Private Properties*/
	GameObject loadingScreen;
	bool startSpawnSequence;
	float counter;

	// Use this for initialization
	public override void Start(){
		//Making camera look at the teleporter
		GameObject player = GameObject.FindGameObjectWithTag("Player");
		if (player != null) {
			spawn = player;
			spawn.transform.position = transform.position;
			spawn.SetActive (false);
			spawned = false;
		} else {
			base.Start ();
		}
		Camera.main.transform.position = transform.position + new Vector3 (0, cameraHeight, 0);
		Camera.main.transform.LookAt (transform);
		counter = 0;
		startSpawnSequence = false;

		//Getting loading screen
		loadingScreen = GameObject.FindGameObjectWithTag("Loading Screen");
	} 
	
	// Update is called once per frame
	public override void Update(){
		//POST: waits a second, then diverts to base's update
		if (ready || debug) {
			if (!startSpawnSequence) {

				//Disabling the loading screen
				loadingScreen = GameObject.FindGameObjectWithTag("Loading Screen");
				if (loadingScreen != null) {
					loadingScreen.SetActive (false);
				}

				//Playing the sequence
				emitter.Play ();
				sound.Play ();
				startSpawnSequence = true;
			}
			if (counter < 1) {
				counter += Time.deltaTime;
			} else {
				base.Update ();
			}
		}
	}

	//Functions
	public override void Spawn(){
		//POST: plays some effects then spawns the player

		//Spawning the player
		if (spawn != null) {
			PlayerController controller = spawn.GetComponent<PlayerController> ();
			controller.rangedWeapon.Calibrate ();
			spawn.SetActive (true);
			spawned = true;
		} else {
			base.Spawn();
		}
	}
}
