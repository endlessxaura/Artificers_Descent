using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(UnityEngine.AI.NavMeshAgent))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody))]
public class EnemyStateMachine : HasWeapons {
	/*Public Properties*/

	//Open
	public MeshRenderer flag;
	public Transform[] waypoints;
	public Transform eyes;
	public EnemyInfo information;
	public float footstepFrequency;

	//Hidden
	[HideInInspector] public Vector3 alertPosition; 
	[HideInInspector] public Transform target;
	[HideInInspector] public bool damaged;

	/*Private Properties*/

	//Variables
	private float healthTracker;
	private bool canMove;
	private bool dead;
	private float stepCounter;

	//TODO: multiplayr experience

	//States
	IEnemyState currentState;
	PatrolState patrolState;
	AlertState alertState;
	ChaseState chaseState;
	AttackState attackState;

	/*Components*/
	[HideInInspector] public UnityEngine.AI.NavMeshAgent navAgent;
	[HideInInspector] public Animator animator;
	[HideInInspector] public AudioSource source;

	// Use this for initialization
	public virtual void Start () {
		//Obtaining components
		navAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();
		animator = GetComponent<Animator> ();
		statTracker = GetComponent<StatTracker> ();
		source = GetComponent<AudioSource> ();

		//Initializing states
		patrolState = new PatrolState(this);
		alertState = new AlertState(this);
		chaseState = new ChaseState (this);
		attackState = new AttackState (this);

		//Initializing variables
		navAgent.speed = statTracker.stats.movementSpeed;
		navAgent.angularSpeed = statTracker.stats.movementSpeed * 30;
		healthTracker = statTracker.GetHP ();
		dead = false;
		canMove = true;
		stepCounter = 0;

		//Setting current state
		ToPatrolState();
	}
	
	// Update is called once per frame
	public virtual void Update () {
		//If dead, merely exit
		if (dead) {
			return;
		}

		//Check stats
		CheckStats();

		//Runs the current state
		currentState.Run ();

		//Animates the enemy
		Animate();

		//Plays footsteps
		if (navAgent.velocity != Vector3.zero) {
			if (stepCounter >= (navAgent.velocity.magnitude / navAgent.speed) / footstepFrequency) {
				FootstepSound ();
				stepCounter = 0;
			} else {
				stepCounter += Time.deltaTime;
			}
		} else {
			stepCounter = 0;
		}
	}

	void OnTriggerStay(Collider other){
		currentState.OnTriggerStay (other);
	}

	//Functions
	private void CheckStats(){
		//POST: checks the stats and sets any necessary variables

		//If we're dead, simply die
		if (statTracker.IsDead ()) {
			Die ();
		}

		//Checking in with the statTracker
		if (statTracker.GetHP() < healthTracker) {
			damaged = true;
		} else {
			damaged = false;
		}
		healthTracker = statTracker.GetHP ();

		//Performing necessary calculations
		if (canMove) {
			navAgent.speed = statTracker.stats.movementSpeed;
			navAgent.angularSpeed = statTracker.stats.movementSpeed * 30;
		} else {
			navAgent.speed = 0;
			navAgent.angularSpeed = 0;
		}
	}

	public bool Look(Vector3 position){
		
		//POST: determines if this enemy can see an enemy at that position

		//Creating a vector that is the direction from the eyes to the position
		Vector3 directionToPosition = position - eyes.position;

		//Determining if the position is in our cone of sight
		if (isSignificantHeightDifference (position)) {
			if ((Vector3.Angle (eyes.forward, directionToPosition) * 2) > information.seeingConeAngle) {
				return false;
			}
		} else {			
			directionToPosition.y = eyes.forward.y;
			if ((Vector3.Angle (eyes.forward, directionToPosition) * 2) > information.seeingConeAngle) {
				return false;
			}
		}

		//Casting a ray to that position
		RaycastHit hit;
		Ray raycast = new Ray (eyes.position, directionToPosition);
		if (Physics.Raycast (raycast, out hit)) {
			//Determining if the hit object is a hostile
			if (hit.collider.CompareTag (information.hostileTag)) {
				return true;
			}
		}
		return false;
	}

	public bool CheckIfEnemy(GameObject other){
		//POST: returns true if the collider is an enemy collider, false otherwise
		if (!other.CompareTag (hostileTag)) {
			return false;
		}
		StatTracker otherStats = other.GetComponent<StatTracker>();
		if (otherStats == null){
			return false;
		}
		if (otherStats.IsDead ()) {
			return false;
		}
		return true;
	}

	public bool isSignificantHeightDifference(Vector3 position){
		//POST: returns true if the difference in y pos is greater than height
		float differenceY = Mathf.Abs (transform.position.y - position.y);
		return differenceY >= navAgent.height;
	}

	public bool isSignificantHeightDifference(Vector3 position, out float differenceY){
		//POST: returns true if the difference in y pos is greater than height
		float diffY = Mathf.Abs (transform.position.y - position.y);
		differenceY = diffY;
		return diffY >= navAgent.height;
	}

	public void SetMove(bool move){
		//POST: if true, allows movement; if false, disallows movement
		canMove = move;
	}

	public void Die(){
		//POST: kills this creature, removing the collider, preventing movement, and giving experience
		canMove = false;
		dead = true;
		Collider[] colliders = GetComponents<Collider> ();
		foreach (Collider collider in colliders) {
			collider.enabled = false;
		}
		navAgent.Stop ();
		navAgent.velocity = Vector3.zero;
		DeathAnimation ();
	}

	public virtual void Attack(){
		//POST: attacks the enemy

		//YOUR CODE GOES HERE
	}

	public virtual void Animate(){
		//POST: animates your enemy

		//YOUR CODE GOES HERE
	}

	public virtual void DeathAnimation(){
		//POST: animate your enemy's death here

		//YOUR CODE GOES HERE
	}

	public void ToPatrolState(){
		//POST: transitions to patrol state
		if (flag != null) {
			flag.material.color = Color.green;
		}
		currentState = patrolState;
	}

	public void ToAlertState(Vector3 alertPosition){
		//POST: transitions to the alert state with a set position
		if (flag != null) {
			flag.material.color = Color.yellow;
		}
		this.alertPosition = alertPosition;
		currentState = alertState;
	}

	public void ToChaseState(Transform target){
		//POST: transitions to the chase state with a target
		if (flag != null) {
			flag.material.color = Color.red;
		}
		this.target = target;
		currentState = chaseState;
	}

	public void ToAttackState(Transform target){
		//POST: transitions to the attack state with a target and stops movement
		if (flag != null) {
			flag.material.color = Color.black;
		}
		navAgent.isStopped = true;
		this.target = target;
		currentState = attackState;
	}

	public void FootstepSound(){
		//POST: plays the footstep sound
		if (source != null) {
			source.PlayOneShot (information.footstep, animator.GetFloat("Speed"));
		}
	}
}
