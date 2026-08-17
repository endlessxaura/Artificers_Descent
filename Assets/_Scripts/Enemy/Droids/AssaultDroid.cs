using UnityEngine;
using System.Collections;

public class AssaultDroid : EnemyStateMachine {
	/*Private Properties*/
	private bool shooting;

	public override void Attack(){
		//POST: attacks the enemy
		shooting = true;
	}

	public override void Animate(){
		//POST: animates your enemy
		if (shooting) {
			animator.SetTrigger ("Shoot");
			shooting = false;
		} else {
			animator.ResetTrigger ("Shoot");
		}
		animator.SetFloat("Speed", navAgent.velocity.magnitude / navAgent.speed);
	}

	public override void DeathAnimation(){
		//POST: animate your enemy's death here
		animator.SetInteger("Random Death", Random.Range(0, 4));
		animator.SetTrigger ("Die");
	}
}
