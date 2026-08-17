using UnityEngine;
using System.Collections;

public class RangedAttackAnim : StateMachineBehaviour {
	/*Private Variables*/
	Transform attackerTransform;
	RangedWeapon weapon;
	bool fired;
	int lastShot;

	/*Public Variables*/
	public float percentUntilFire;
	public bool burstFire;
	public int numberOfShots;
	public bool rapidFire;
	public int shotsPerAnimation;
	public bool shootImmediately;

	 // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
	override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
		//PRE: this weapon must be fired from an object that has a ranged weapon somewhere in its children
		//POST: obtains the root transform and the weapon
		fired = false;
		lastShot = 0;
		attackerTransform = animator.gameObject.transform.root.transform;
		weapon = animator.gameObject.GetComponentInChildren<RangedWeapon> ();
	}

	// OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
	override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
		//PRE: a weapon must be obtained from the above
		//POST: fires after the percentage until completion
		if (weapon == null) {
			return;
		}
		else if (!fired && stateInfo.normalizedTime * 100 >= percentUntilFire) {
			if (burstFire) {
				if (weapon.wielder.statTracker.GetEP () >= weapon.stats.energyUse * numberOfShots &&
				    weapon.wielder.statTracker.GetArcana () >= weapon.stats.arcanaUse * numberOfShots) {
					if (weapon.accurate) {
						for (int i = 0; i < numberOfShots; i++) {
							weapon.Fire (attackerTransform.forward);
						}
					} else {
						for (int i = 0; i < numberOfShots; i++) {
							weapon.Fire ();
						}
					}
				} else {
					weapon.audio.PlayOneShot (weapon.stats.rejectSound);
				}
			} else if (rapidFire) {
				if (stateInfo.normalizedTime > (1 / shotsPerAnimation) * lastShot) {
					if (weapon.accurate) {
						weapon.Fire (attackerTransform.forward);
					} else {
						weapon.Fire ();
					}
					lastShot += 1;
				}
			} else {
				if (weapon.accurate) { 

					//Moving a little to the left b/c of the cursor offset
					Vector3 direction = attackerTransform.forward;
					Vector3 leftVector = new Vector3 (-direction.z, -direction.y, direction.x);			
					direction = Vector3.RotateTowards (direction.normalized, leftVector, Mathf.Deg2Rad * 1f, Mathf.Infinity);
					weapon.Fire (direction);
				} else {
					weapon.Fire ();
				}
			}
			fired = true;
		}
	}

	// OnStateExit is called when a transition ends and the state machine finishes evaluating this state
//	override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
//		
//	}

	// OnStateMove is called right after Animator.OnAnimatorMove(). Code that processes and affects root motion should be implemented here
	//override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
	//
	//}

	// OnStateIK is called right after Animator.OnAnimatorIK(). Code that sets up animation IK (inverse kinematics) should be implemented here.
	//override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
	//
	//}
}
