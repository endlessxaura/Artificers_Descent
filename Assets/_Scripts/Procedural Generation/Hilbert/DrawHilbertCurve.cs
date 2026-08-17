using UnityEngine;
using System.Collections;

public class DrawHilbertCurve : MonoBehaviour {
	/*Private Properties*/
	HilbertCurve hilbertCurve;

	// Use this for initialization
	void Start () {
		hilbertCurve = new HilbertCurve (3);
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnDrawGizmos() {
		//POST: draws the curve as a gizmo

		//Ending if the curve isn't there
		if (hilbertCurve == null) {
			return;
		}

		//Drawing the hilbert curve
		for (int x = 0; x < hilbertCurve.curve.Length; x++) {
			for (int y = 0; y < hilbertCurve.curve [x].Length; y++) {

				//Setting color for grid
				Gizmos.color = Color.white;

				//Drawing a square
				Gizmos.DrawLine(new Vector3(x - .5f,y - .5f), new Vector3(x - .5f, y + .5f));
				Gizmos.DrawLine(new Vector3(x - .5f,y - .5f), new Vector3(x + .5f, y - .5f));
				Gizmos.DrawLine(new Vector3(x + .5f,y - .5f), new Vector3(x + .5f, y + .5f));
				Gizmos.DrawLine(new Vector3(x - .5f,y + .5f), new Vector3(x + .5f, y + .5f));

				//Drawing points
				Gizmos.DrawCube(new Vector3(x, y), new Vector3(.1f, .1f, .1f));

				//Setting the color for the lines
				Gizmos.color = Color.green;

				//Entrance line
				if(hilbertCurve.curve[x][y] != -1){
					if(hilbertCurve.curve[x][y] == 0){
						Gizmos.DrawLine(new Vector3(x,y), new Vector3(x, y + 1));
					}
					if(hilbertCurve.curve[x][y] == 1){
						Gizmos.DrawLine(new Vector3(x,y), new Vector3(x - 1, y));
					}
					if(hilbertCurve.curve[x][y] == 2){
						Gizmos.DrawLine(new Vector3(x,y), new Vector3(x, y - 1));
					}
					if(hilbertCurve.curve[x][y] == 3){
						Gizmos.DrawLine(new Vector3(x,y), new Vector3(x + 1, y));
					}
				}
			}
		}
	}
}
