using UnityEngine;
using System.Collections;

[CreateAssetMenu()]
public class Settings : ScriptableObject {
	public int maxDifficulty;
	public int minDifficulty;
	public int maxPickup;
	public int minPickup;
	[Range(0,1)]
	public float obstacleDensity;
	[Range(0,1)]
	public float patrolDensity;
}
