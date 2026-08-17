using UnityEngine;
using System.Collections;

public class DrawMarchingSquares : MonoBehaviour {
	/*Private Properties*/
	string randomCell;
	private CellularAutomata cellularAutomata;
	private MarchingSquares marchingSquares;

	/*Constants*/
	private const float SQUARESIZE = 1f;

	// Use this for initialization
	void Start () {
		randomCell = Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString ();
		cellularAutomata = new CellularAutomata (randomCell);
		marchingSquares = new MarchingSquares (cellularAutomata.grid, SQUARESIZE);
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnDrawGizmos(){
		//POST: draws the marching squares

		//Exiting if done
		if (marchingSquares == null) {
			return;
		}

		//Drawing grid
		for (int x = 0; x < marchingSquares.squareGrid.squares.Length; x++) {
			for (int y = 0; y < marchingSquares.squareGrid.squares [x].Length; y++) {

				//Control nodes
				Gizmos.color = marchingSquares.squareGrid.squares [x] [y].topLeft.active ? Color.white : Color.black;
				Gizmos.DrawCube (marchingSquares.squareGrid.squares [x] [y].topLeft.position, Vector3.one * .5f);

				Gizmos.color = marchingSquares.squareGrid.squares [x] [y].topRight.active ? Color.white : Color.black;
				Gizmos.DrawCube (marchingSquares.squareGrid.squares [x] [y].topRight.position, Vector3.one * .5f);

				Gizmos.color = marchingSquares.squareGrid.squares [x] [y].bottomLeft.active ? Color.white : Color.black;
				Gizmos.DrawCube (marchingSquares.squareGrid.squares [x] [y].bottomLeft.position, Vector3.one * .5f);

				Gizmos.color = marchingSquares.squareGrid.squares [x] [y].bottomRight.active ? Color.white : Color.black;
				Gizmos.DrawCube (marchingSquares.squareGrid.squares [x] [y].bottomRight.position, Vector3.one * .5f);

				//Nodes
				Gizmos.color = Color.grey;
				Gizmos.DrawCube (marchingSquares.squareGrid.squares [x] [y].top.position, Vector3.one * .3f);
				Gizmos.DrawCube (marchingSquares.squareGrid.squares [x] [y].left.position, Vector3.one * .3f);
				Gizmos.DrawCube (marchingSquares.squareGrid.squares [x] [y].right.position, Vector3.one * .3f);
				Gizmos.DrawCube (marchingSquares.squareGrid.squares [x] [y].bottom.position, Vector3.one * .3f);
			}
		}
	}
}
