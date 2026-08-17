using UnityEngine;
using System.Collections;

public class Invincibility : StateMachineBehaviour {
	//Public properties
	public float startPercent;
	public float endPercent;

	//Private properties
	StatTracker stats;
	bool activated;
	bool deactivated;

	 // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
	override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
		stats = animator.GetComponent<StatTracker> ();
		activated = false;
		deactivated = false;
	}

	// OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
	override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) {
		if (stats == null) {
			return;
		}
		if (stateInfo.normalizedTime > startPercent / 100 && !activated) {
			stats.invulnerable = true;
			activated = true;
		}
		if (stateInfo.normalizedTime > endPercent / 100 && !deactivated) {
			stats.invulnerable = false;
			deactivated = true;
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
