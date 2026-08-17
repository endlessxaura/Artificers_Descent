using UnityEngine;
using System.Collections;

public class DrawAutomata : MonoBehaviour {
	/*Private Properties*/
	string randomCell;
	CellularAutomata cellularAutomata;

	// Use this for initialization
	void Start () {
		randomCell = Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString ();
		cellularAutomata = new CellularAutomata (randomCell);
	}
	
	// Update is called once per frame
	void Update () {
		if (Input.GetKeyDown (KeyCode.Mouse0)) {
			randomCell = Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString ();
			cellularAutomata.cell = randomCell;
			cellularAutomata.ConstructGrid ();
		}
	}

	void OnDrawGizmos(){
		//POST: draws the cellularAutomata

		//Ending if we've exited
		if (cellularAutomata == null) {
			return;
		}

		//Printing
		for (int x = 0; x < cellularAutomata.grid.Length; x++) {
			for (int y = 0; y < cellularAutomata.grid [x].Length; y++) {
				//Determining color
				if (cellularAutomata.grid [x] [y]) {
					Gizmos.color = Color.white;
				} else {
					Gizmos.color = Color.black;
				}

				//Drawing cell
				Gizmos.DrawCube (new Vector3 (x * 1.01f, y * 1.01f), Vector3.one);
			}
		}
	}
}
