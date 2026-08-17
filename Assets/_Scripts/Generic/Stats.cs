using UnityEngine;
using System.Collections;

[CreateAssetMenu()]
public class Stats : ScriptableObject {
	public int maxHP;
	public int maxArcana;
	public int maxEP;
	public float HPregen;
	public float EPregen;
	public float movementSpeed;
}
