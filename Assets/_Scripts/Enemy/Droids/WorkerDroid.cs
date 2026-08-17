using UnityEngine;
using System.Collections;

public class WorkerDroid : EnemyStateMachine {
	/*Private Properties*/
	private bool punching;

	public override void Attack(){
		//POST: attacks the enemy
		punching = true;
	}

	public override void Animate(){
		//POST: animates your enemy
		AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo (0);
		AnimatorStateInfo nextInfo = animator.GetNextAnimatorStateInfo (0);
		if (punching) {
			animator.SetTrigger ("Punch");
			punching = false;
		} else {
			animator.ResetTrigger ("Punch");
		}
		animator.SetFloat("Speed", navAgent.velocity.magnitude / navAgent.speed);
	}

	public override void DeathAnimation(){
		//POST: animate your enemy's death here
		animator.SetInteger("Random Death", Random.Range(0, 3));
		animator.SetTrigger ("Die");
	}
}
