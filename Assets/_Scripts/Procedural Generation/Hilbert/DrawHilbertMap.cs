using UnityEngine;
using System.Collections;

public class DrawHilbertMap : MonoBehaviour {
	/*Private Properties*/
	HilbertMapGenerator mapgen;

	// Use this for initialization
	void Start () {
		mapgen = new HilbertMapGenerator ();
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnDrawGizmos(){
		//POST: draws the map as a gizmo

		//Ending if the map isn't there
		if (mapgen == null) {
			return;
		}

		//Drawing the map
		for (int x = 0; x < mapgen.map.Length; x++) {
			for (int y = 0; y < mapgen.map [x].Length; y++) {

				//Setting color for grid
				Gizmos.color = Color.white;

				//Drawing a square
				Gizmos.DrawLine(new Vector3(x - .5f,y - .5f), new Vector3(x - .5f, y + .5f));
				Gizmos.DrawLine(new Vector3(x - .5f,y - .5f), new Vector3(x + .5f, y - .5f));
				Gizmos.DrawLine(new Vector3(x + .5f,y - .5f), new Vector3(x + .5f, y + .5f));
				Gizmos.DrawLine(new Vector3(x - .5f,y + .5f), new Vector3(x + .5f, y + .5f));

				//Setting color for lines
				if (mapgen.map [x] [y].Contains (((int)HilbertMapGenerator.RoomType.MAINROOM).ToString ())) {
					Gizmos.color = Color.blue;
				} else if (mapgen.map [x] [y].Contains (((int)HilbertMapGenerator.RoomType.ENDROOM).ToString ())) {
					Gizmos.color = Color.red;
				} else if (mapgen.map [x] [y].Contains (((int)HilbertMapGenerator.RoomType.SIDEROOM).ToString ())) {
					Gizmos.color = Color.cyan;
				} else if (mapgen.map [x] [y].Contains (((int)HilbertMapGenerator.RoomType.STARTROOM).ToString ())) {
					Gizmos.color = Color.green;
				}

				//Drawing lines
				if (mapgen.map [x] [y].Contains (((int)HilbertCurve.Direction.DOWN).ToString ())) {
					Gizmos.DrawLine (new Vector3 (x, y), new Vector3 (x, y + .5f));
				}
				if (mapgen.map [x] [y].Contains (((int)HilbertCurve.Direction.LEFT).ToString ())) {
					Gizmos.DrawLine (new Vector3 (x, y), new Vector3 (x - .5f, y));
				}
				if (mapgen.map [x] [y].Contains (((int)HilbertCurve.Direction.UP).ToString ())) {
					Gizmos.DrawLine (new Vector3 (x, y), new Vector3 (x, y - .5f));
				}
				if (mapgen.map [x] [y].Contains (((int)HilbertCurve.Direction.RIGHT).ToString ())) {
					Gizmos.DrawLine (new Vector3 (x, y), new Vector3 (x + .5f, y));
				}
			}
		}
	}
}
