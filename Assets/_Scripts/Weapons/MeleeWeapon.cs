using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(AudioSource))]
public class MeleeWeapon : MonoBehaviour, IWeapon {
	/*Public Properties*/
	public MeleeWeaponStats stats;
	public HasWeapons wielder;

	/*Private Properties*/
	List<Collider> hitTargets;

	/*Components*/
	Collider trigger;
	AudioSource audio;

	// Use this for initialization
	void Start () {
		//Obtaining components
		trigger = GetComponent<Collider> ();
		audio = GetComponent<AudioSource> ();

		//Starting values
		hitTargets = new List<Collider> ();
		Deactivate ();
	}
	
	// Update is called once per frame
	void Update () {
	}

	public void Activate(){
		//POST: allows the weapon to hit enemies
		trigger.enabled = true;
	}

	public void Deactivate(){
		//POST: disallows the weapon from hitting enemies
		trigger.enabled = false;
		hitTargets.Clear ();
	}
		
	//When the weapon hits
	public void OnTriggerEnter(Collider other){
		//POST: checks if the target has been hit. If not, attempts to apply effect.
		if (!other.isTrigger && !hitTargets.Contains (other) && other.CompareTag (wielder.hostileTag)) {
			StatTracker otherStats = other.GetComponent<StatTracker> ();
			if (otherStats != null && !otherStats.invulnerable) {
				otherStats.hitPosition = wielder.transform.position;
				if (hitTargets.Count >= 1 && stats.cleave && !hitTargets.Contains(other)) {
					//If the weapon can cleave and it has already hit an enemy, it only has half the effect
					ReducedEffect (otherStats);
				} else if (hitTargets.Count < 1) {
					//If the weapon can't cleave or it hasn't hit an enemy, it does full damage
					Effect (otherStats);
				}
				hitTargets.Add (other);
			}
			EnemyStateMachine enemy = other.GetComponent<EnemyStateMachine> ();
			if (enemy != null) {
				enemy.ToChaseState (wielder.transform);
			}
		}
	}

	//For sustained weapons
	public void OnTriggerStay(Collider other){

	}

	//The weapon's effect
	public void Effect(StatTracker otherStats){
		//POST: applies the numerical effect to HP, MP, and EP
		otherStats.AffectHP (-stats.damageHP);
		otherStats.AffectEP (-stats.damageEP);
		audio.PlayOneShot (stats.hitSound);
	}

	//A reduced weapon effect for melee weapons
	public void ReducedEffect(StatTracker otherStats){
		//POST: applies the numerical effect to HP, MP, and EP
		otherStats.AffectHP (-stats.damageHP / 2);
		otherStats.AffectEP (-stats.damageEP / 2);
	}
}
