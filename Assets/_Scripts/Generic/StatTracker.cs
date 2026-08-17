using UnityEngine;
using System.Collections;

public class StatTracker : MonoBehaviour {
	/*Public Properties*/

	//Open
	public Stats stats;
	public bool player;

	//Hidden
	[HideInInspector] public int level;
	[HideInInspector] public float mitigation;
	[HideInInspector] public Vector3 hitPosition;
	[HideInInspector] public bool invulnerable;

	/*Private Properties*/
	private float currentHP;
	private float currentArcana;
	private float currentEP;

	/*Components*/

	// Use this for initialization
	void Start () {
		//Setting current values to maximum or 0
		currentHP = stats.maxHP;
		currentArcana = 0;
		currentEP = stats.maxEP;
		level = 1;
	}
	
	// Update is called once per frame
	void Update () {
//		Debug.Log (gameObject.name + " HP: " + currentHP);

		//Regenerating values
		AffectHP(stats.HPregen * Time.deltaTime);
		AffectEP (stats.EPregen * Time.deltaTime);

		//Updating UI
		if (player) {
			UltimateStatusBar.UpdateStatus ("Health", Mathf.Floor(currentHP), stats.maxHP);
			UltimateStatusBar.UpdateStatus ("Arcana", Mathf.Floor(currentArcana), stats.maxArcana);
			UltimateStatusBar.UpdateStatus ("Energy", Mathf.Floor(currentEP), stats.maxEP);
		}
	}

	//Functions
	public float GetHP(){
		//POST: returns the currentHP value
		return currentHP;
	}

	public float GetArcana(){
		//POST: returns the currentArcana value
		return currentArcana;
	}

	public float GetEP(){
		//POST: returns the currentEP value
		return currentEP;
	}

	public bool UseArcana(float value){
		//POST: if currentArcana is greater than value, uses it and returns true
		if (currentArcana >= value) {
			currentArcana -= value;
			return true;
		} else {
			return false;
		}
	}

	public bool UseEP(float value){
		//POST: if currentEP is greater than value, uses it and returns true
		if (currentEP >= value) {
			currentEP -= value;
			return true;
		} else {
			return false;
		}
	}

	public void AffectHP(float value){
		//POST: modifies HP by the value and also applies mitigation
		if (invulnerable && value < 0) {
			return;
		}
		currentHP += value;
		if (currentHP > stats.maxHP) {
			currentHP = stats.maxHP;
		}
	}

	public void AffectArcana(float value){
		//POST: modifies Arcana by the value
		currentArcana += value;
		if (currentArcana > stats.maxArcana) {
			currentArcana = stats.maxArcana;
		} else if (currentArcana < 0) {
			currentArcana = 0;
		}
	}

	public void AffectEP(float value){
		//POST: modifies EP by the value
		currentEP += value;
		if (currentEP > stats.maxEP) {
			currentEP = stats.maxEP;
		} else if (currentEP < 0) {
			currentEP = 0;
		}
	}

	public bool IsDead(){
		//POST: returns true if currentHP is less than or equal to 0
		if (currentHP <= 0) {
			return true;
		} else {
			return false;
		}
	}
}
