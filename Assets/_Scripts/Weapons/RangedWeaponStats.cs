using UnityEngine;
using System.Collections;

[CreateAssetMenu()]
public class RangedWeaponStats : ScriptableObject {
	//Logistical data
	public Projectile projectile;
	public float projectileSpeed;
	public float shotsPerMinute;
	public float maxDistance;
	public bool destroyOnHit;
	public float accuracy;
	public bool burst;

	//Effect data
	public int damageHP;
	public int damageMP;
	public int damageEP;
	public int energyUse;
	public int arcanaUse;

	//Sound
	public AudioClip fireSound;
	public AudioClip rejectSound;
	public AudioClip hitSound;
}
