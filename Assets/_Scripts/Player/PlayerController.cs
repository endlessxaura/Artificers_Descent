using UnityEngine;
using System.Collections;

[RequireComponent(typeof(StatTracker))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Collider))]
public class PlayerController : HasWeapons {
	//Input
	float horizontal;
	float vertical;
	float aiming;
	float firing;
	bool evade;
	bool crouch;
	bool ability1;
	bool ability2;
	bool ability3;
	bool ability4;

	//Components
	Animator animator;
	Camera playerCamera;
	new AudioSource audio;
	new Collider collider;

	//Private variables
	Vector3 centerScreen;
	Vector3 movementDirection;
	bool canMove;
	AnimatorStateInfo currentState;
	AnimatorStateInfo nextState;
	AnimatorStateInfo currentState1;
	AnimatorStateInfo nextState1;

	//Public variables
	public RangedWeaponStats[] abilities;
	public float cameraHeight;
	public float cameraFollow;
	public float smoothTime;
	public AudioClip footStepSound;
	public AudioClip rollSound;
	public AudioClip landingSound;
	public AudioClip reload;

	//Hidden public variables
	[HideInInspector] public Vector3 mousePos;
	[HideInInspector] public Vector3 mouseLocation;
	[HideInInspector] public int selectedAbility;

	// Use this for initialization
	void Start () {
		//Obtaining components
		animator = GetComponent<Animator> ();
		statTracker = GetComponent<StatTracker> ();
		audio = GetComponent<AudioSource> ();
		collider = GetComponent<Collider> ();
		playerCamera = Camera.main;

		//Setting camera position
		playerCamera.transform.position = transform.position + (new Vector3(0, cameraHeight, 0));
		playerCamera.transform.LookAt (transform);

		//Setting non-changing variables
		centerScreen = new Vector3(Screen.width/2, Screen.height/2);

		//Setting starting values
		canMove = true;
	}
	
	// Update is called once per frame
	void Update () {
		//Ensuring we're not dead
		if (!statTracker.IsDead ()) {
			//Input
			GetInput ();

			//Movement
			if (canMove) {
				Move ();
				Rotate ();
			}

			//Attacking
			CheckAbility();
			Attack ();
		}

		//Dying
		else {
			animator.SetBool ("Dead", true);
			this.tag = "Untagged";
		}
	}

	void LateUpdate(){
		//Always moving the camera
		CameraMove ();
	}

	void GetInput(){
		//POST: sets the input variables
		horizontal = Input.GetAxis ("Horizontal");
		vertical = Input.GetAxis ("Vertical");
		aiming = Input.GetAxis ("Fire2");
		firing = Input.GetAxis ("Fire1");
		evade = Input.GetKeyDown (KeyCode.Space);
		crouch = Input.GetKey (KeyCode.LeftControl);
		ability1 = Input.GetKeyDown (KeyCode.Alpha1);
		ability2 = Input.GetKeyDown (KeyCode.Alpha2);
		ability3 = Input.GetKeyDown (KeyCode.Alpha3);
		ability4 = Input.GetKeyDown (KeyCode.Alpha4);
		mousePos = Input.mousePosition;
		currentState = animator.GetCurrentAnimatorStateInfo (0);
		nextState = animator.GetNextAnimatorStateInfo (0);
		currentState1 = animator.GetCurrentAnimatorStateInfo (1);
		nextState1 = animator.GetNextAnimatorStateInfo (1);

		//Making mouse pos on screen
		if (mousePos.x < 0) {
			mousePos.x = 0;
		}
		if (mousePos.x > Screen.width) {
			mousePos.x = Screen.width;
		}
		if (mousePos.y < 0) {
			mousePos.y = 0;
		}
		if (mousePos.y > Screen.height) {
			mousePos.y = Screen.height;
		}
	}

	void Move(){
		//POST: moves the character in the direction of (horizontal, 0, vertical)
		movementDirection = new Vector3(horizontal, 0, vertical);
		Vector3 animationDirection = transform.InverseTransformDirection (movementDirection);
		animator.SetFloat ("X", animationDirection.x);
		animator.SetFloat ("Y", animationDirection.z);
		animator.SetFloat ("Speed", Mathf.Max (Mathf.Abs(horizontal), Mathf.Abs(vertical)) * 2);
		animator.SetBool ("Crouch", crouch);
		if (evade) {
			animator.SetTrigger ("Roll");
		}
	}

	void Rotate(){
		//POST: rotates this character to look at the mouse

		//Termporary Variables
		Ray raycast;
		Plane hitPlane;
		float hitDistance;

		if (aiming > 0 && !statTracker.IsDead() && !evade && !currentState.IsName("Roll") && !nextState.IsName("Roll")) {
			//Determining mouse location
			hitPlane = new Plane (Vector3.up, transform.position);
			raycast = playerCamera.ScreenPointToRay (mousePos);
			hitPlane.Raycast (raycast, out hitDistance);
			mouseLocation = raycast.GetPoint (hitDistance);

			//Setting look rotation
			transform.LookAt (mouseLocation);
		} else {
			if (movementDirection != Vector3.zero) {
				transform.forward = movementDirection;
			}
		}
	}

	void CameraMove(){
		//POST: moves the camera appropriately

		//Temporary variables
		Vector3 relativeMousePos;
		Vector3 offset;
		Vector3 cameraBasePosition;
		Vector3 correctCameraPosition;

		//Determining camera's base position
		cameraBasePosition = transform.position + (new Vector3(0, cameraHeight, 0));

		//If we are aiming, follow the mouse
		if (aiming > 0) {
			//Determining mouse position relative to center
			/*
			 * NOTE: negative y means mousePos is below center screen
			 * positive y means mousePos is above center screen
			 * positive x means mousePos is to the right of center screen
			 * negative x means mousePos is to the left of center x
			 */
			relativeMousePos = mousePos - centerScreen;

			//Determining offset
			offset = Vector3.zero;
			offset.x += relativeMousePos.x / (Screen.width / 2);
			offset.z += relativeMousePos.y / (Screen.height / 2);
			if (offset.Equals (Vector3.zero)) {
				return;
			}

			//Determining new camera position
			correctCameraPosition = cameraBasePosition + (offset * cameraFollow);
		} 

		//If we aren't aiming, just target overhead
		else {
			correctCameraPosition = cameraBasePosition;
		}

		//Lerping to new position
		playerCamera.transform.position = Vector3.Lerp (playerCamera.transform.position, correctCameraPosition, Time.deltaTime / smoothTime);
	}

	void CheckAbility(){
		//POST: changes the weapon you are using based on ability pressed
		if (ability1) {
			rangedWeapon.stats = abilities [0];
			rangedWeapon.Calibrate ();
			selectedAbility = 0;
			animator.SetTrigger ("Reload");
		} else if (ability2) {
			rangedWeapon.stats = abilities [1];
			rangedWeapon.Calibrate ();
			selectedAbility = 1;
			animator.SetTrigger ("Reload");
		} else if (ability3) {
			rangedWeapon.stats = abilities [2];
			rangedWeapon.Calibrate ();
			selectedAbility = 2;
			animator.SetTrigger ("Reload");
		} else if (ability4) {
			rangedWeapon.stats = abilities [3];
			rangedWeapon.Calibrate ();
			selectedAbility = 3;
			animator.SetTrigger ("Reload");
		}
	}

	void Attack(){
		//POST: determines what attacks to do based on input
		animator.SetBool ("Aiming", aiming > 0 ? true : false);
		if (rangedWeapon.ready && aiming > 0 && firing > 0 && statTracker.GetEP () > rangedWeapon.stats.energyUse && 
			!currentState.IsName ("Roll") && !nextState.IsName ("Roll") && 
			!currentState1.IsName ("Shoot") && !nextState1.IsName ("Shoot") &&
			!currentState.IsName("Reload_Rifle") && !nextState.IsName("Reload_Rifle")) {
			if (selectedAbility == 1) {
				animator.SetTrigger ("Shoot Burst");
			} else {
				animator.SetTrigger ("Shoot");
			}
		} else {
			animator.ResetTrigger ("Shoot");
			animator.ResetTrigger ("Shoot Burst");
		}
	}

	public void SetMove(bool move){
		//POST: sets the movement of this to on or off
		canMove = move;
	}

	//Animation events
	void RollSound(){
		//POST: plays the roll sound
		audio.PlayOneShot (rollSound);
	}

	void LandSound(){
		//POST: plays the landing sound
		audio.PlayOneShot (landingSound);
	}

	void CantRotate(){
		//Post: prevents the player from rotating
		canMove = false;
		movementDirection = Vector3.zero;
		animator.SetFloat ("Speed", 0);
	}

	void EndRoll(){
		//POST: allows the player to continue moving
		canMove = true;
	}

	void FootStep(float scale){
		//POST: plays the footstep noise and all necessary computation with a footstep (?)
		audio.PlayOneShot (footStepSound, scale * .5f);
	}

	void ReloadSound(){
		//POST: plays the reload sound
		audio.PlayOneShot (reload);
	}
}
