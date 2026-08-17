using UnityEngine;
using System.Collections;

public class AttackState : IEnemyState {
	/*Public Properties*/

	/*Private Properties*/
	readonly EnemyStateMachine machine;

	/*Constants*/
	private const float ALLOWEDERROR = .1f;

	//Constructor
	public AttackState(EnemyStateMachine caller){
		machine = caller;
	}

	public void Run(){
		//POST: performs attacks at the closest target

		//If the target is no longer an enemy, go to patrol
		if (!machine.CheckIfEnemy (machine.target.gameObject)) {
			machine.ToPatrolState ();
		}

		//If the target is out of range, begin chasing again
		float differenceY;
		if (machine.isSignificantHeightDifference (machine.target.position, out differenceY)) {
			if (Vector3.Distance (machine.target.position, machine.transform.position) > machine.information.attackDistance + machine.navAgent.radius) {
				machine.ToChaseState (machine.target);
				return;
			}
		} else {
			if (Vector3.Distance (machine.target.position, machine.transform.position) > machine.information.attackDistance + machine.navAgent.radius + differenceY) {
				machine.ToChaseState (machine.target);
				return;
			}
		}

		//If we can't see the target, go to alert
		if (!machine.Look(machine.target.position) && Vector3.Distance(machine.transform.position, machine.target.position) > machine.information.alertRange) {
			machine.ToAlertState (machine.target.position);
		}

		//Otherwise, attack
		Attack();
	}

	public void OnTriggerStay(Collider other){
		//POST: ensures we are attacking the closest target that we can see
		if (machine.CheckIfEnemy(other.gameObject)) {
			if (machine.target != other.transform &&
			    machine.Look (other.transform.position) &&
			    Vector3.Distance (other.transform.position, machine.transform.position) > Vector3.Distance (machine.target.position, machine.transform.position)) {
				machine.target = other.transform;
			}
		}
	}

	void Attack(){
		//POST: rotates towards the target and runs the attack action

		//Rotating towards the target
		Vector3 vectorToTarget = machine.target.position - machine.transform.position;
		vectorToTarget.y = 0;
		Vector3 lookDirection = Vector3.RotateTowards (machine.transform.forward.normalized, vectorToTarget.normalized, (machine.navAgent.angularSpeed / 60) * Time.deltaTime, 0.0F);
		machine.transform.rotation = Quaternion.LookRotation (lookDirection);

		//Performing attack
		if (Vector3.Distance(machine.transform.forward.normalized, vectorToTarget.normalized) < ALLOWEDERROR) {
			machine.Attack ();
		}
	}
}
