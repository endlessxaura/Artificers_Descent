using UnityEngine;
using System.Collections;

public class HilbertMapGenerator {
	/*Private Propeties*/
	private float currentProbabilityOfDeadEnd;
	public int numberOfMainCells;

	/*Public Properties*/
	public string[][] map;

	//Constants
	private const int GENSIZE = 3;
	private const float DEADENDDECAY = .2f;
	private const float STARTINGPROBABILITY = 1f;
	private const float PROBABILITYREDUCTION = 2f;
	private const float MINDENSITY = .33f;

	/*Definitions*/
	public enum Direction : int {
		DOWN,
		LEFT,
		UP,
		RIGHT
	};

	public enum RoomType : int {
		MAINROOM = 5,
		ENDROOM,
		STARTROOM,
		SIDEROOM
	}

	//Constructor
	public HilbertMapGenerator () {
		//Generating initial map
		GenerateMap ();

		//Checking if map is okay
		bool sentinel = true;
		float totalCells = map.Length * map[0].Length;
		while (sentinel) {
			//Counting filled cells and main cells
			float filledCells = 0;
			int mainCells = 0;
			for (int x = 0; x < map.Length; x++) {
				for (int y = 0; y < map [x].Length; y++) {
					if(!map[x][y].Equals("")){
						filledCells += 1;
						if (map [x] [y].Contains ("5")) {
							mainCells += 1;
						}
					}
				}
			}

			//If too many empty cells, generate again
			if (filledCells / totalCells >= MINDENSITY) {
				sentinel = false;
			} else {
				GenerateMap ();
				numberOfMainCells = mainCells;
			}
		}
	}

	public void GenerateMap(){
		//POST: generates a map

		//Temporary Variables
		int size = (int) (Mathf.Pow(2, GENSIZE) / 2);
		int gridSize = size + 1;

		//Taking a chunk for the map
		map = new string[gridSize][];
		for (int x = 0; x < map.Length; x++) {
			map [x] = new string[gridSize];
			for (int y = 0; y < map [x].Length; y++) {
				map [x] [y] = "";
			}
		}

		//Creating main path
		GenerateMainPath();

		//Creating side rooms	
		GenerateSidePaths();
	}

	void GenerateMainPath(){
		//PRE: the map itself must have already been established
		//POST: generates the main path through the map		

		//Temporary Variables
		HilbertCurve hilbertCurve = new HilbertCurve (GENSIZE);
		int size = (int) (Mathf.Pow(2, GENSIZE) / 2);
		int startX = Random.Range(0, size);
		int startY = Random.Range(0, size);
		int offsetX = startX - 1;
		int offsetY = startY - 1;
		GridPosition currentPos = hilbertCurve.startPosition;
		GridPosition previousPos = new GridPosition(0,0);
		bool sentinel = false;

		//Generating path
		while (hilbertCurve.curve [currentPos.x] [currentPos.y] != -1) {
			//Determining if the position is on the map
			if (currentPos.x >= startX && currentPos.x < startX + size &&
			   currentPos.y >= startY && currentPos.y < startY + size) {

				//If this is the first position, mark it as a start room
				if (sentinel == false) {
					previousPos = currentPos;
					map [previousPos.x - offsetX] [previousPos.y - offsetY] += ((int)RoomType.STARTROOM).ToString ();
					sentinel = true;
				}

			//If this position is adjacent to the last one, put it in
			else if (GridPosition.Adjacent (previousPos, currentPos)) {
					if (previousPos.x == currentPos.x) {
						if (previousPos.y < currentPos.y) {
							//Moving down
							map [previousPos.x - offsetX] [previousPos.y - offsetY] += ((int)Direction.DOWN).ToString ();
							map [previousPos.x - offsetX] [previousPos.y - offsetY + 1] += ((int)Direction.UP).ToString ();
						} else {
							//Moving up
							map [previousPos.x - offsetX] [previousPos.y - offsetY] += ((int)Direction.UP).ToString ();
							map [previousPos.x - offsetX] [previousPos.y - offsetY - 1] += ((int)Direction.DOWN).ToString ();
						}
					} else {
						if (previousPos.x < currentPos.x) {
							//Moving right
							map [previousPos.x - offsetX] [previousPos.y - offsetY] += ((int)Direction.RIGHT).ToString ();
							map [previousPos.x - offsetX + 1] [previousPos.y - offsetY] += ((int)Direction.LEFT).ToString ();
						} else {
							//Moving left
							map [previousPos.x - offsetX] [previousPos.y - offsetY] += ((int)Direction.LEFT).ToString ();
							map [previousPos.x - offsetX - 1] [previousPos.y - offsetY] += ((int)Direction.RIGHT).ToString ();
						}
					}

					//Marking it as a main path if it isn't the starting room
					if (!map [previousPos.x - offsetX] [previousPos.y - offsetY].Contains (((int)RoomType.STARTROOM).ToString ())) {
						map [previousPos.x - offsetX] [previousPos.y - offsetY] += ((int)RoomType.MAINROOM).ToString ();
					}
					previousPos = currentPos;
				}
			}

			//Moving the position
			if (hilbertCurve.curve [currentPos.x] [currentPos.y] == (int)Direction.DOWN) {
				//Going down
				currentPos.y += 1;
			} else if (hilbertCurve.curve [currentPos.x] [currentPos.y] == (int)Direction.LEFT) {
				//Going right
				currentPos.x -= 1;
			} else if (hilbertCurve.curve [currentPos.x] [currentPos.y] == (int)Direction.UP) {
				//Going up
				currentPos.y -= 1;
			} else if (hilbertCurve.curve [currentPos.x] [currentPos.y] == (int)Direction.RIGHT) {
				//Going left
				currentPos.x += 1;
			}
		}

		//Marking end room
		map[previousPos.x - offsetX][previousPos.y - offsetY] += ((int)RoomType.ENDROOM).ToString();
	}

	void GenerateSidePaths(){
		//PRE: the main path and map should be generated
		//POST: generates side paths starting at a random corner and going to the opposite corner
		//NOTE: CORNER MUST BE GENERATED RANDOMLY, OR IT'LL MAKE DEAD-ENDS CONGLOMERATE AT ONE END OF THE MAP

		//Temporary variables
		currentProbabilityOfDeadEnd = STARTINGPROBABILITY;
		bool forwardX = (Random.Range (0f, 1f) > .5f ? true : false);
		bool forwardY = (Random.Range (0f, 1f) > .5f ? true : false);

		//Creating side paths
		if (forwardX) {
			for (int x = 0; x < map.Length; x++) {
				if (currentProbabilityOfDeadEnd == 0) {
					break;
				}
				if (forwardY) {
					for (int y = 0; y < map [x].Length; y++) {
						if (currentProbabilityOfDeadEnd == 0) {
							break;
						}
						CheckSidePath (x, y);
					}
				} else {
					for (int y = map [x].Length - 1; y > 0; y--) {
						if (currentProbabilityOfDeadEnd == 0) {
							break;
						}
						CheckSidePath (x, y);
					}
				}
			}
		} else {
			for (int x = map.Length - 1; x > 0; x--) {
				if (currentProbabilityOfDeadEnd == 0) {
					break;
				}
				if (forwardY) {
					for (int y = 0; y < map [x].Length; y++) {
						if (currentProbabilityOfDeadEnd == 0) {
							break;
						}
						CheckSidePath (x, y);
					}
				} else {
					for (int y = map [x].Length - 1; y > 0; y--) {
						if (currentProbabilityOfDeadEnd == 0) {
							break;
						}
						CheckSidePath (x, y);
					}
				}
			}
		}
	}

	void CheckSidePath(int x, int y){
		//POST: checks the x and y for nearby main paths and, if there is a nearby main path, has a probability of being a side path

		//Temporary variables
		bool probabilityReduction = false;
		bool sideRoomAdded = false;

		//Checking nearby rooms for side rooms to reduce the probability
		if (y < map [x].Length - 1 && map [x] [y + 1].Contains (((int)RoomType.SIDEROOM).ToString ())) {
			probabilityReduction = true;
		} else if (y > 0 && map [x] [y - 1].Contains (((int)RoomType.SIDEROOM).ToString ())) {
			probabilityReduction = true;
		} else if (x > map.Length - 1 && map [x + 1] [y].Contains (((int)RoomType.SIDEROOM).ToString ())) {
			probabilityReduction = true;
		} else if (x > 0 && map [x - 1] [y].Contains (((int)RoomType.SIDEROOM).ToString ())) {
			probabilityReduction = true;
		}

		//Checking around itself for a main room
		if(map[x][y].Equals("")){
			if (x < map.Length - 1 && map [x + 1] [y].Contains(((int)RoomType.MAINROOM).ToString()) && !sideRoomAdded) {
				//Possibly adding to the right
				if (Random.Range (0f, 1f) <= currentProbabilityOfDeadEnd / (probabilityReduction ? PROBABILITYREDUCTION : 1)) {
					map [x + 1] [y] += ((int)Direction.LEFT).ToString ();
					map [x] [y] += ((int)Direction.RIGHT).ToString ();
					currentProbabilityOfDeadEnd -= DEADENDDECAY;
					sideRoomAdded = true;
				}
			} else if (y > 0 && map [x] [y - 1].Contains(((int)RoomType.MAINROOM).ToString()) && !sideRoomAdded) {
				//Possibly adding to top
				if (Random.Range (0f, 1f) <= currentProbabilityOfDeadEnd / (probabilityReduction ? PROBABILITYREDUCTION : 1)) {
					map [x] [y - 1] += ((int)Direction.DOWN).ToString ();
					map [x] [y] += ((int)Direction.UP).ToString ();
					currentProbabilityOfDeadEnd -= DEADENDDECAY;
					sideRoomAdded = true;
				}
			} else if (x > 0 && map [x - 1] [y].Contains(((int)RoomType.MAINROOM).ToString()) && !sideRoomAdded) {
				//Possibly adding to the left
				if (Random.Range (0f, 1f) <= currentProbabilityOfDeadEnd / (probabilityReduction ? PROBABILITYREDUCTION : 1)) {
					map [x - 1] [y] += ((int)Direction.RIGHT).ToString ();
					map [x] [y] += ((int)Direction.LEFT).ToString ();
					currentProbabilityOfDeadEnd -= DEADENDDECAY;
					sideRoomAdded = true;
				}
			} else if (y < map [x].Length - 1 && map [x] [y + 1].Contains(((int)RoomType.MAINROOM).ToString()) && !sideRoomAdded) {
				//Possibly adding to bottom
				if (Random.Range (0f, 1f) <= currentProbabilityOfDeadEnd / (probabilityReduction ? PROBABILITYREDUCTION : 1)) {
					map [x] [y + 1] += ((int)Direction.UP).ToString ();
					map [x] [y] += ((int)Direction.DOWN).ToString ();
					currentProbabilityOfDeadEnd -= DEADENDDECAY;
					sideRoomAdded = true;
				}
			} 
		}

		//Mark it as a side room
		if (sideRoomAdded) {
			map [x] [y] += ((int)RoomType.SIDEROOM).ToString ();
		}
	}
}
