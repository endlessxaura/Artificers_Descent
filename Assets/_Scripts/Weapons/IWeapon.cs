using UnityEngine;
using System.Collections;

public interface IWeapon {
	//When the weapon hits
	void OnTriggerEnter(Collider other);

	//For sustained weapons
	void OnTriggerStay(Collider other);

	//The weapon's effect
	void Effect(StatTracker otherStats);
}
