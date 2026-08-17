using UnityEngine;
using System.Collections;

public class ChaseState : IEnemyState {
	/*Public Properties*/

	/*Private Properties*/
	readonly EnemyStateMachine machine;
	Vector3 previousPosition;

	//Constructor
	public ChaseState(EnemyStateMachine caller){
		machine = caller;
	}

	public void Run(){
		//POST: chases the target and attempts to attack

		//If the target is no longer an enemy, drop to patrol state
		if (!machine.CheckIfEnemy (machine.target.gameObject)) {
			machine.ToPatrolState ();
		}

		//Ensuring a line can be drawn to the target
		Vector3 directionToTarget = machine.target.position - machine.eyes.position;

		//Adjusting for small height differences
		if (!machine.isSignificantHeightDifference (machine.target.position)) {
			directionToTarget.y = 0;
		}

		//Casting the line
		RaycastHit hit;
		Ray raycast = new Ray (machine.eyes.position, directionToTarget);
		if (Physics.Raycast (raycast, out hit)) {
			if (hit.transform == machine.target) {
				previousPosition = hit.transform.position;
			} else {
				machine.ToAlertState (previousPosition);
			}
		}

		//Chase the target
		Chase();
	}

	public void OnTriggerStay(Collider other){
		//POST: continues looking for a target, choosing the closest one
		//UNLIKE NORMAL, DOES NOT USE LOOK

		if (machine.CheckIfEnemy(other.gameObject)) {		
			//Creating a vector that is the direction from the eyes to the position
			Vector3 directionToPosition = other.transform.position - machine.eyes.position;

			//Adjusting for small height differences
			if (!machine.isSignificantHeightDifference (other.transform.position)) {
				directionToPosition.y = 0;
			}

			//Casting a ray to that position
			RaycastHit hit;
			Ray raycast = new Ray (machine.eyes.position, directionToPosition);
			if (Physics.Raycast (raycast, out hit)) {
				//Determining if the hit object is a hostile
				if (hit.transform == other.transform) {
					//Determining if that hostile is closer
					if (other.transform != machine.target &&
					    Vector3.Distance (other.transform.position, machine.transform.position) < Vector3.Distance (machine.target.position, machine.transform.position)) {
						machine.target = other.transform;
					}
					previousPosition = other.transform.position;
				}
			}
		}
	}

	void Chase(){
		//POST: chases the player, attempting to keep him in view

		//Setting path to player (remember, this needs to be done constantly for moving obstacles)
		Vector3 vectorToTarget = machine.target.position - machine.transform.position;
		Vector3 destination = machine.target.position;
		UnityEngine.AI.NavMeshHit hit;
		UnityEngine.AI.NavMesh.SamplePosition (destination, out hit, Mathf.Infinity, UnityEngine.AI.NavMesh.AllAreas);
		machine.navAgent.destination = hit.position;
		machine.navAgent.isStopped = false;

		//Determining if we are close enough to attack
		float differenceY;		
		if (machine.isSignificantHeightDifference (machine.target.position, out differenceY)) {
			if (machine.navAgent.remainingDistance <= machine.navAgent.stoppingDistance + machine.navAgent.radius + machine.information.attackDistance) {
				machine.ToAttackState (machine.target);
			}
		} else {
			if (machine.navAgent.remainingDistance <= machine.navAgent.stoppingDistance + machine.navAgent.radius + differenceY + machine.information.attackDistance) {
				machine.ToAttackState (machine.target);
			}
		}
	}
}
