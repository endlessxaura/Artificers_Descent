using UnityEngine;
using System.Collections;

public struct GridPosition {
	/*Public Properties*/
	public int x;
	public int y;

	//Constructors
	public GridPosition (int x, int y) {
		this.x = x;
		this.y = y;
	}

	public static bool Adjacent(GridPosition A, GridPosition B){
		//POST: returns if A and B are adjacent
		if((Mathf.Abs(A.x - B.x) == 1 && A.y == B.y) ||
			Mathf.Abs(A.y - B.y) == 1 && A.x == B.x) {
			return true;
		} else {
			return false;
		}
	}

	public static float Distance(GridPosition A, GridPosition B){
		//POST: returns the distance between the two positions
		return Mathf.Pow(A.x - B.x, 2) + Mathf.Pow(A.y - B.y, 2);
	}
}
