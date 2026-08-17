using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelCounter : MonoBehaviour {

	/*Public Properties*/
	[HideInInspector] public int levelCount;

	// Use this for initialization
	void Start () {
		levelCount = 0;
		DontDestroyOnLoad (this.gameObject);
	}
}
