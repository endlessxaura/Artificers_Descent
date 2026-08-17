using UnityEngine;
using System.Collections;

public interface IEnemyState {
	//This is the activity that constantly happens in the state
	void Run();

	//This is what happens when an object remains in the trigger
	void OnTriggerStay(Collider other);
}
