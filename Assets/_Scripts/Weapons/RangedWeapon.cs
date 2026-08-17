using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class RangedWeapon : MonoBehaviour, IWeapon {
	/*Private properties*/
	private Projectile[] shots;
	private int numberOfShots;
	private int currentShot;
	private float shotTimer;
	private bool soundPlayed;

	/*Public properties*/
	public RangedWeaponStats stats;
	public HasWeapons wielder;
	public Transform emitter;
	public bool accurate;
	[HideInInspector] public AudioSource audio;
	[HideInInspector] public bool ready;

	/*Components*/

	// Use this for initialization
	void Start () {
		//Obtaining components
		audio = GetComponent<AudioSource> ();

		//Setting up starting values
		Calibrate();
	}
	
	// Update is called once per frame
	void Update () {
		if (shotTimer > 0) {
			shotTimer -= Time.deltaTime;
			ready = false;
		} else {
			ready = true;
		}
		soundPlayed = false;
	}

	public void Calibrate(){
		//POST: creates the correct number of projectiles
		if (shots != null) {
			for (int i = 0; i < shots.Length; i++) {
				if (shots [i] != null) {
					if (shots [i].isActiveAndEnabled) {
						shots [i].destroyed = true;
					} else {
						Destroy (shots [i].gameObject);
					}
				}
			}
		}
		numberOfShots = Mathf.CeilToInt((stats.maxDistance / stats.projectileSpeed) * (stats.shotsPerMinute / 60));
		shots = new Projectile[numberOfShots];
		for (int i = 0; i < numberOfShots; i++) {
			shots [i] = Instantiate (stats.projectile);
			shots [i].enabled = false;
			shots [i].weapon = this;
		}
		currentShot = 0;
	}

	public void OnTriggerEnter(Collider col){
		//Handled in the projectile
	}

	public void OnTriggerStay(Collider col){
		//Handled in the projectile
	}

	//The weapon's effect
	public void Effect(StatTracker otherStats){
		//POST: affects HP, MP, and EP of the target according to this weapon's stats
		otherStats.AffectEP (-stats.damageEP);
		otherStats.AffectHP (-stats.damageHP);
	}

	public void Fire(Vector3 direction){
		//POST: if the weapon is ready to fire, fires a projectile
		RandomizeAudio();
		if (shotTimer <= 0) {
			if (wielder.statTracker.player &&
				(!wielder.statTracker.UseEP(stats.energyUse) || !wielder.statTracker.UseArcana(stats.arcanaUse))) {
				audio.PlayOneShot (stats.rejectSound);
				return;
			}
			if (stats.accuracy < 1) {
				bool right = Random.Range (0, 101) > 50 ? true : false;
				bool up = Random.Range (0, 101) > 50 ? true : false;
				if (right) {
					Vector3 rightVector = new Vector3 (direction.z, direction.y, -direction.x);
					direction = Vector3.RotateTowards (direction.normalized, rightVector, Mathf.Deg2Rad * Random.Range(0, 45 * (1 - stats.accuracy)), Mathf.Infinity);
				} else {
					Vector3 leftVector = new Vector3 (-direction.z, -direction.y, direction.x);
					direction = Vector3.RotateTowards (direction.normalized, leftVector, Mathf.Deg2Rad * Random.Range(0, 45 * (1 - stats.accuracy)), Mathf.Infinity);
				}
				if (up) {
					direction = Vector3.RotateTowards (direction.normalized, Vector3.up, Mathf.Deg2Rad * Random.Range (0, 45 * (1 - stats.accuracy)), Mathf.Infinity);
				} else {
					direction = Vector3.RotateTowards (direction.normalized, Vector3.down, Mathf.Deg2Rad * Random.Range (0, 45 * (1 - stats.accuracy)), Mathf.Infinity);
				}
			}
			shots [currentShot].Activate ();
			shots [currentShot].Fire (emitter.position, direction);
			currentShot = (currentShot + 1) % numberOfShots;
			if (!soundPlayed) {
				audio.PlayOneShot (stats.fireSound);
				soundPlayed = true;
			}
			if (!stats.burst) {
				shotTimer = 60 / stats.shotsPerMinute;
			}
		}
	}

	public void Fire(){
		//POST: simply fires the weapon forward
		Fire (emitter.transform.forward);
	}

	void RandomizeAudio(){
		//POST: randomizes the audio variables
		audio.pitch = Random.Range(.8f, 1.2f);
	}
}
