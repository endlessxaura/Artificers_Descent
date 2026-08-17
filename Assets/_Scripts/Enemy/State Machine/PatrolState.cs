using UnityEngine;
using System.Collections;

public class PatrolState : IEnemyState {
	/*Public Properties*/

	/*Private Properties*/
	readonly EnemyStateMachine machine;
	int nextWaypoint;

	//Constructor
	public PatrolState(EnemyStateMachine caller){
		machine = caller;
		nextWaypoint = 0;
	}

	public void Run(){
		//POST: patrols through a series of waypoints
		Patrol();
	}

	public void OnTriggerStay(Collider other){
		//POST: if an enemy is found within the trigger volume, it will be set to alert
		if (machine.CheckIfEnemy(other.gameObject)) {
			if (machine.Look (other.transform.position)) {
				machine.ToAlertState (other.transform.position);
			}
			if (Vector3.Distance (other.transform.position, machine.transform.position) < machine.information.alertRange) {
				machine.ToAlertState (other.transform.position);
			}
		}
	}

	void Patrol(){
		//POST: patrols through the waypoints of the machine

		//Ensuring there is waypoints to traverse
		if (machine.waypoints.Length == 0) {
			return;
		}

		//Setting path (remember, this needs to be done constantly for moving obstacles)
		UnityEngine.AI.NavMeshHit hit;
		UnityEngine.AI.NavMesh.SamplePosition (machine.waypoints [nextWaypoint].position, out hit, Mathf.Infinity, UnityEngine.AI.NavMesh.AllAreas);
		machine.navAgent.destination = hit.position;
		machine.navAgent.isStopped = false;

		//Determining if we should move on to the next point
		float differenceY;
		if (machine.isSignificantHeightDifference (machine.waypoints [nextWaypoint].position, out differenceY)) {
			if (machine.navAgent.remainingDistance <= machine.navAgent.stoppingDistance + machine.navAgent.radius
			    && !machine.navAgent.pathPending) {
				nextWaypoint = ((nextWaypoint + 1) % machine.waypoints.Length);
			}
		} else {
			if (machine.navAgent.remainingDistance <= machine.navAgent.stoppingDistance + machine.navAgent.radius + differenceY
				&& !machine.navAgent.pathPending) {
				nextWaypoint = ((nextWaypoint + 1) % machine.waypoints.Length);
			}
		}
	}
}
