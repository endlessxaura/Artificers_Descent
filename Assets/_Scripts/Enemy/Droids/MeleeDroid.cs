using UnityEngine;
using System.Collections;

public class MeleeDroid : EnemyStateMachine {
	/*Private Properties*/
	private bool swinging;

	public override void Attack(){
		//POST: attacks the enemy
		swinging = true;
	}

	public override void Animate(){
		//POST: animates your enemy
		AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo (0);
		AnimatorStateInfo nextInfo = animator.GetNextAnimatorStateInfo (0);
		if (swinging) {
			if (!stateInfo.IsTag ("Attack") && !nextInfo.IsTag ("Attack")) {
				animator.SetInteger ("Random Attack", Random.Range (0, 2));
			}
			animator.SetTrigger ("Swing");
			swinging = false;
		} else {
			animator.ResetTrigger ("Swing");
		}
		animator.SetFloat("Speed", navAgent.velocity.magnitude / navAgent.speed);
	}

	public override void DeathAnimation(){
		//POST: animate your enemy's death here
		animator.SetInteger("Random Death", Random.Range(0, 3));
		animator.SetTrigger ("Die");
	}
}
