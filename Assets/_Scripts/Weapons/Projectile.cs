using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class Projectile : Temporary {
	/*Private Properties*/
	private Vector3 direction;

	//Open

	//Hidden
	[HideInInspector] public RangedWeapon weapon;
	[HideInInspector] public bool destroyed;

	/*Components*/
	AudioSource audio;

	public override void Awake(){
		//Obtaining components
		audio = GetComponent<AudioSource> ();
		base.Awake();

		//Deactivating
		Deactivate();
	}

	// Use this for initialization
	void Start () {
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	public override void Deactivate(){
		//POST: sets all the components of this object as inactive and stops travelling
		base.Deactivate ();
		StopCoroutine ("Travel");
		if (destroyed) {
			Destroy (gameObject);
		}
	}

	public void Fire(Vector3 startPosition, Vector3 direction){
		//POST: shoots the projectile from starting position in the specified direction
		StopCoroutine ("Travel");
		transform.position = startPosition;
		this.direction = direction.normalized;
		transform.rotation.SetLookRotation (direction);
		Activate ();
		StartCoroutine ("Travel");
	}

	IEnumerator Travel(){
		//PRE: a direction must be set and the projectile must be made active
		//POST: travels the projectile a certain distance per frame

		//Temporary variables
		float distanceTraveled = 0f;

		//Travelling...
		while (distanceTraveled < weapon.stats.maxDistance) {
			transform.Translate (direction * weapon.stats.projectileSpeed * Time.deltaTime);
			distanceTraveled += weapon.stats.projectileSpeed * Time.deltaTime;
			yield return null;
		}
		Deactivate ();
	}

	void OnTriggerEnter(Collider other){
		//PRE: this projectile colliders with another collider
		//POST: calls the weapon's effect and deactivates if necessary
		if (other.isTrigger) {
			return;
		}
		StatTracker otherStats = other.GetComponent<StatTracker> ();
		if (other.CompareTag(weapon.wielder.hostileTag) && otherStats != null && !otherStats.invulnerable) {
			otherStats.hitPosition = weapon.wielder.transform.position;
			weapon.Effect (otherStats);
			AdditionalEffects ();
		}
		EnemyStateMachine enemy = other.GetComponent<EnemyStateMachine> ();
		if (enemy != null && enemy.CompareTag(weapon.wielder.hostileTag) && weapon.wielder.CompareTag(enemy.hostileTag)) {
			enemy.ToAlertState (weapon.wielder.transform.position);
		}
		if (weapon.stats.destroyOnHit) {
			this.Deactivate ();
		}
		audio.PlayOneShot (weapon.stats.hitSound);
	}

	public virtual void AdditionalEffects(){
		//YOUR CODE GOES HERE
	}
}
