using UnityEngine;
using System.Collections;

public class HilbertCurve {
	/*Public Properties*/
	public int [][] curve;
	public GridPosition startPosition;

	/*Private Properties*/
	private GridPosition currentPosition;

	//Constructor
	public HilbertCurve(int size){
		GenerateHilbert (size);
	}

	//Enumerating the directions
	//NOTE!: In practice, up and down are inverted because (0,0) is assumed to be top-left, not bottom-right
	public enum Direction : int {
		DOWN,
		LEFT,
		UP,
		RIGHT
	};

	int OppositeDirection(int direction){
		//PRE: the direction integer should be 0-3
		//POST: returns the direction opposite of the direction supplied
		if (direction == (int)Direction.DOWN) {
			return (int)Direction.UP;
		} else if (direction == (int)Direction.LEFT) {
			return (int)Direction.RIGHT;
		} else if (direction == (int)Direction.UP) {
			return (int)Direction.DOWN;
		} else if (direction == (int)Direction.RIGHT) {
			return (int)Direction.LEFT;
		}
		return -1;
	}

	public void GenerateHilbert (int size) {
		//PRE: 
		//POST: generates a two-dimensional array representing a hilbert curve of a specified size (1 = 2x2, 2 = 4x4, 3 = 8x8, etc)
		//		the indexes are the locations on the grid. Each index has a string composed of two numbers "XY"
		//		the first number, X, is the direction if comes in from
		//		the second number, Y, is the direction it leaves in
		//				2
		//			1		3
		//				0

		//Temporary Variables
		int direction = Random.Range(0, 3);
		switch (direction) {
		case (int)Direction.DOWN:
		case (int)Direction.RIGHT:
			startPosition = new GridPosition (((int) Mathf.Pow(2, size)) - 1, ((int) Mathf.Pow(2, size)) - 1);
			break;
		case (int)Direction.LEFT:			
		case (int)Direction.UP:
		default:
			startPosition = new GridPosition (0, 0);
			break;
		}
		currentPosition = startPosition;


		//Instantiating new hilbert curve
		curve = new int[(int)Mathf.Pow(2, size)][];
		for (int x = 0; x < Mathf.Pow(2, size); x++) {
			curve [x] = new int[(int)Mathf.Pow(2, size)];
			for (int y = 0; y < Mathf.Pow (2, size); y++) {
				curve [x] [y] = -1;
			}
		}

		//Performing hilbert
		Hilbert(size, direction);
	}

	//Performing Hilbert Construction
	void Hilbert (int level, int direction) {
		//PRE: The level should be associated with the size of the curve area by a factor of 2
		//POST: Recursively enumerates which directions should be drawn and edits the array accordingly

		//Drawing "cups"
		if (level==1) {
			switch (direction) {
			case (int) Direction.LEFT:
				Move((int) Direction.RIGHT);      /* move() could draw a line in... */
				Move((int) Direction.DOWN);       /* ...the indicated direction */
				Move((int) Direction.LEFT);
				break;
			case (int) Direction.RIGHT:
				Move((int) Direction.LEFT);
				Move((int) Direction.UP);
				Move((int) Direction.RIGHT);
				break;
			case (int) Direction.UP:
				Move((int) Direction.DOWN);
				Move((int) Direction.RIGHT);
				Move((int) Direction.UP);
				break;
			case (int) Direction.DOWN:
				Move((int) Direction.UP);
				Move((int) Direction.LEFT);
				Move((int) Direction.DOWN);
				break;
			} /* switch */
		} 

		//Drawing "joins"
		else {
			switch (direction) {
			case (int) Direction.LEFT:
				Hilbert(level-1,(int) Direction.UP);
				Move((int) Direction.RIGHT);
				Hilbert(level-1,(int) Direction.LEFT);
				Move((int) Direction.DOWN);
				Hilbert(level-1,(int) Direction.LEFT);
				Move((int) Direction.LEFT);
				Hilbert(level-1,(int) Direction.DOWN);
				break;
			case (int) Direction.RIGHT:
				Hilbert(level-1,(int) Direction.DOWN);
				Move((int) Direction.LEFT);
				Hilbert(level-1,(int) Direction.RIGHT);
				Move((int) Direction.UP);
				Hilbert(level-1,(int) Direction.RIGHT);
				Move((int) Direction.RIGHT);
				Hilbert(level-1,(int) Direction.UP);
				break;
			case (int) Direction.UP:
				Hilbert(level-1,(int) Direction.LEFT);
				Move((int) Direction.DOWN);
				Hilbert(level-1,(int) Direction.UP);
				Move((int) Direction.RIGHT);
				Hilbert(level-1,(int) Direction.UP);
				Move((int) Direction.UP);
				Hilbert(level-1,(int) Direction.RIGHT);
				break;
			case (int) Direction.DOWN:
				Hilbert(level-1,(int) Direction.RIGHT);
				Move((int) Direction.UP);
				Hilbert(level-1,(int) Direction.DOWN);
				Move((int) Direction.LEFT);
				Hilbert(level-1,(int) Direction.DOWN);
				Move((int) Direction.DOWN);
				Hilbert(level-1,(int) Direction.LEFT);
				break;
			} /* switch */
		} /* if */
	}

	void Move(int direction){
		//PRE: a grid position for the curve must be supplied
		//POST: moves the position in the direction, linking the two positions
		curve [currentPosition.x] [currentPosition.y] = direction;
		switch (direction) {
		case (int) Direction.DOWN:
			currentPosition.y += 1;
			break;
		case (int) Direction.LEFT:
			currentPosition.x -= 1;
			break;
		case (int) Direction.UP:
			currentPosition.y -= 1;
			break;
		case (int) Direction.RIGHT:
			currentPosition.x += 1;
			break;
		}
	}
}
