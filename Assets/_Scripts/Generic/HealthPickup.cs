using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickup : MonoBehaviour {

	/*Public Properties*/
	public HingeJoint pivot;
	public ParticleSystem effect;
	public AudioSource sound;
	public float HPGain;

	/*Private Properties*/
	bool picked;

	// Use this for initialization
	void Start () {
		picked = false;
	}

	// Update is called once per frame
	void Update () {

	}

	//Functions
	void OnTriggerEnter(Collider other){
		//Gives arcana to the player in radius
		if (other.CompareTag ("Player") && !picked) {
			StatTracker stats = other.GetComponent<StatTracker>();
			if (stats != null && stats.GetHP() != stats.stats.maxHP) {
				stats.AffectHP (HPGain);
				pivot.useSpring = true;
				sound.Play ();
				picked = true;
			}
		}
	}
}
