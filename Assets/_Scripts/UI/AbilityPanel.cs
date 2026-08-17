using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AbilityPanel : MonoBehaviour {

	/*Public Properties*/
	public Image[] abilityImages;

	/*Private Properties*/
	PlayerController player;

	// Use this for initialization
	void Start () {
		//Obtaining player
		GameObject playerObject = GameObject.FindGameObjectWithTag ("Player");
		if (playerObject != null) {
			player = playerObject.GetComponent<PlayerController> ();
		}
	}
	
	// Update is called once per frame
	void Update () {
		//SHOULD change the color of stuff
		if (player != null) {
			for (int i = 0; i < abilityImages.Length; i++) {
				if (player.selectedAbility == i) {
					Color alpha255 = new Color (1, 1, 1, 1);
					abilityImages [i].color = alpha255;
				} else {
					Color alpha0 = new Color (1, 1, 1, .5f);
					abilityImages [i].color = alpha0;
				}
			}
		} else {
			GameObject playerObject = GameObject.FindGameObjectWithTag ("Player");		
			if (playerObject != null) {
				player = playerObject.GetComponent<PlayerController> ();
			}
		}
	}
}
