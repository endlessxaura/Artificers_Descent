using UnityEngine;
using System.Collections;

[RequireComponent(typeof(StatTracker))]
public class HasWeapons : MonoBehaviour {
	/*Public Properties*/

	//Open
	public string hostileTag;
	public MeleeWeapon meleeWeapon;
	public RangedWeapon rangedWeapon;

	/*Components*/
	[HideInInspector] public StatTracker statTracker;

}
