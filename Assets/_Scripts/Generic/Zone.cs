using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zone : MonoBehaviour {

	/*Public Properties*/
	public float arcanaPerSecond;
	public float energyPerSecond;
	public float healthPerSecond;

	//Function
	void OnTriggerStay(Collider other){
		//Gives the player arcana
		if (other.CompareTag ("Player")) {
			StatTracker stats = other.gameObject.GetComponent<StatTracker> ();
			if (stats != null) {
				stats.AffectArcana (arcanaPerSecond * Time.deltaTime);
				stats.AffectEP (energyPerSecond * Time.deltaTime);
				stats.AffectHP (healthPerSecond * Time.deltaTime);
			}
		}
	}
}
