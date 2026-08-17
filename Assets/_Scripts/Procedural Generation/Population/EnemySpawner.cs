using UnityEngine;
using System.Collections;

public class EnemySpawner : ObjectSpawner {
	/// <summary>
	/// Set ready to true when you want to spawn
	/// </summary>

	/*Public Properties*/
	[Range(0,1)]
	public float patrolChance;

	/*Private Properties*/

	public override void Spawn(){
		base.Spawn ();
		if (Random.Range (0f, 1f) <= patrolChance) {
			GameObject[] patrolPointObjects = GameObject.FindGameObjectsWithTag ("Patrol Point");
			Transform[] patrolPoints = new Transform[10];
			for (int i = 0; i < patrolPoints.Length; i++) {
				patrolPoints [i] = patrolPointObjects [Random.Range (0, patrolPointObjects.Length - 1)].transform;
			}
			RandomizePoints (patrolPoints);
			EnemyStateMachine machine = spawn.GetComponent<EnemyStateMachine> ();
			machine.waypoints = patrolPoints;
		} else {
			Transform[] station = new Transform[1];
			station [0] = this.transform;
			EnemyStateMachine machine = spawn.GetComponent<EnemyStateMachine> ();
			machine.waypoints = station;
		}
	}

	void RandomizePoints(Transform[] patrolPoints){
		//PRE: takes an array of transforms
		//POST: randomizes the array
		for (int i = 0; i < patrolPoints.Length; i++) {
			int randomIndex = Random.Range (0, patrolPoints.Length);
			Transform temp = patrolPoints [i];
			patrolPoints [i] = patrolPoints [randomIndex];
			patrolPoints [randomIndex] = patrolPoints [i];
		}
	}
}
