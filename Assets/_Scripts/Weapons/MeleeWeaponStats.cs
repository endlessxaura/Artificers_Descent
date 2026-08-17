using UnityEngine;
using System.Collections;

[CreateAssetMenu()]
public class MeleeWeaponStats : ScriptableObject {
	//Logistical data
	public bool cleave;

	//Effect data
	public int damageHP;
	public int damageMP;
	public int damageEP;
	public int energyUse;

	//Sound
	public AudioClip hitSound;
}
