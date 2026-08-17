using UnityEngine;
using System.Collections;

[CreateAssetMenu()]
public class EnemyInfo : ScriptableObject {
	public string hostileTag;
	public float alertRange;
	public float seeingConeAngle;
	public float searchTime;
	public float attackDistance;
	public int difficulty;
	public AudioClip footstep;
}
