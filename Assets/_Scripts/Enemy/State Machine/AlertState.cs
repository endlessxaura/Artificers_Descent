using UnityEngine;
using System.Collections;

public class AlertState : IEnemyState {
	/*Public Properties*/

	/*Private Properties*/
	readonly EnemyStateMachine machine;
	float timer;

	//Constructor
	public AlertState(EnemyStateMachine caller){
		machine = caller;
	}

	public void Run(){
		//POST: patrols through a series of waypoints

		//Ensuring that the position is on the navmesh
		UnityEngine.AI.NavMeshHit hit = new UnityEngine.AI.NavMeshHit ();
		if (UnityEngine.AI.NavMesh.SamplePosition (machine.alertPosition, out hit, Mathf.Infinity, UnityEngine.AI.NavMesh.AllAreas)) {
			Search ();
		} else {
			machine.ToPatrolState ();
		}
	}

	public void OnTriggerStay(Collider other){
		//POST: looks for the target at the alerted position
		if (machine.CheckIfEnemy(other.gameObject)) {

			//Determining if we can see the target
			if (machine.Look (other.transform.position)) {
				machine.ToChaseState (other.transform);
			}

			//Determining if the target is in the alert range
			float differenceY;
			if (machine.isSignificantHeightDifference (machine.alertPosition, out differenceY)) {
				if (Vector3.Distance (other.transform.position, machine.transform.position) < machine.information.alertRange + differenceY) {
					machine.alertPosition = other.transform.position;
					timer = 0;
				}
			} else {
				if (Vector3.Distance (other.transform.position, machine.transform.position) < machine.information.alertRange) {
					machine.alertPosition = other.transform.position;
					timer = 0;
				}
			}
		}
	}		

	void Search(){
		//POST: searches for hostiles at the alerted position. If it finds none, resumes patrol

		//Setting path (remember, this needs to be done constantly for moving obstacles)
		UnityEngine.AI.NavMeshHit hit;
		UnityEngine.AI.NavMesh.SamplePosition (machine.alertPosition, out hit, Mathf.Infinity, UnityEngine.AI.NavMesh.AllAreas);
		machine.navAgent.destination = hit.position;
		machine.navAgent.isStopped = false;

		//Determining if we are at the alerted position
		float differenceY;
		if (machine.isSignificantHeightDifference (machine.alertPosition, out differenceY)) {
			if (machine.navAgent.remainingDistance <= machine.navAgent.stoppingDistance + machine.navAgent.radius) {
				if (timer >= machine.information.searchTime) {
					machine.ToPatrolState ();
				} else {
					timer += Time.deltaTime;
				}
			}
		} else {
			if (machine.navAgent.remainingDistance <= machine.navAgent.stoppingDistance + machine.navAgent.radius + differenceY) {
				if (timer >= machine.information.searchTime) {
					machine.ToPatrolState ();
				} else {
					timer += Time.deltaTime;
				}
			}
		}
	}
}
