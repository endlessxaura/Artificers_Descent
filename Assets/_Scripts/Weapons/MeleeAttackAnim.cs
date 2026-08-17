using UnityEngine;
using System.Collections;

public class MeleeAttackAnim : StateMachineBehaviour {
	/*Public Properties*/
	public float percentUntilActive;

	/*Private Properties*/
	float counter;
	float decimalizedPercent;

	/*Components*/
	MeleeWeapon weapon;

	 // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
	override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
		//POST: prepared to activate weapon
		counter = 0;
		decimalizedPercent = percentUntilActive / 100;

		//Obtaining the weapon
		if (weapon == null) {
			weapon = animator.gameObject.GetComponent<MeleeWeapon> ();
			if (weapon == null) {
				weapon = animator.gameObject.GetComponentInChildren<MeleeWeapon> ();
			}
		}

		//Using energy
		weapon.wielder.statTracker.UseEP (weapon.stats.energyUse);
	}

	// OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
	override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
		//POST: activates the weapon after a percent of the animation has passed and uses the energy associated
		if (weapon != null) {
			counter = stateInfo.normalizedTime;
			if (counter > decimalizedPercent) {
				weapon.Activate ();
			}
		}
	}

	// OnStateExit is called when a transition ends and the state machine finishes evaluating this state
	override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
		//POST: deactivates the weapon
		if (weapon != null) {
			weapon.Deactivate ();
		}
	}

	// OnStateMove is called right after Animator.OnAnimatorMove(). Code that processes and affects root motion should be implemented here
	//override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
	//
	//}

	// OnStateIK is called right after Animator.OnAnimatorIK(). Code that sets up animation IK (inverse kinematics) should be implemented here.
	//override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
	//
	//}
}
