using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionProjectile : Projectile {

	/*Public Properties*/
	public ParticleSystem explosion;
	public float explosionRadius;

	/*Private Properties*/

	//Effect
	public override void AdditionalEffects(){
		//POST: creates an explosion

		//Effecting nearby targets
		Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
		for (int i = 0; i < colliders.Length; i++) {
			if (colliders [i].CompareTag (weapon.wielder.hostileTag)) {
				StatTracker stats = colliders [i].gameObject.GetComponent<StatTracker> ();
				if (stats != null) {
					weapon.Effect (stats);
				}
			}
		}
	}

	public override void Activate(){
		//POST: muffles the explosion
		base.Activate();
		explosion.gameObject.SetActive (false);
	}

	public override void Deactivate(){
		//POST: plays the explosion on deactivation
		base.Deactivate();
		explosion.gameObject.SetActive(true);
		explosion.Play ();
	}
}
