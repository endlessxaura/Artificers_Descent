using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CellularAutomata {
	//NOTE: A VALUE OF TRUE MEANS ITS A WALKABLE SPACE

	/*Public Properties*/
	public bool[][] grid;
	public string cell;

	/*Private Properties*/

	/*Constants*/
	private const int GRIDSIZE = 32;
	private const int PROBABILITYOFACTIVITY = 40;
	private const int SMOOTHING = 5;
	private const int ACTIVITYSWITCH = 4;
	private const int WALLTHRESHOLD = 32;
	private const int TILETHRESHOLD = 64;
	private const int PASSAGEWIDTH = 5;

	/*Constructor*/
	public CellularAutomata(string cell) {
		this.cell = cell;
		ConstructGrid ();
	}

	/*Functions*/
	public void ConstructGrid(){
		//POST: constructs the grid

		//Randomly starting
		RandomStart ();

		//Applying rules
		for (int i = 0; i < SMOOTHING; i++) {
			ApplyRules ();
		}

		//Removing unwanted spaces
		ProcessMap ();
	}

	void RandomStart(){
		//POST: makes the grid start randomly

		//Setting passage width
		int checkWidth = (PASSAGEWIDTH - 1)/2;

		//Making grid
		grid = new bool[GRIDSIZE][];
		for (int x = 0; x < grid.Length; x++) {
			grid [x] = new bool[GRIDSIZE];
			for (int y = 0; y < grid [x].Length; y++) {
				//Setting grid value
				grid [x] [y] = Random.Range (0, 100) < PROBABILITYOFACTIVITY ? true : false;

				//If this is the walls, make it inactive
				if (x == 0 || y == 0 || x == GRIDSIZE - 1 || y == GRIDSIZE - 1) {
					grid [x] [y] = false;
				}

				//If this cell is meant to go down, make a path
				if (cell.Contains (((int)HilbertMapGenerator.Direction.DOWN).ToString ())){
					if (x + 1 < (GRIDSIZE / 2) + checkWidth && x + 1 > (GRIDSIZE / 2) - checkWidth && y + 1 > GRIDSIZE / 2) {
						grid [x] [y] = true;
					}
				}

				//If this cell is meant to go left, make a path
				if (cell.Contains (((int)HilbertMapGenerator.Direction.LEFT).ToString ())) {
					if (y + 1 < (GRIDSIZE / 2) + checkWidth && y + 1 > (GRIDSIZE / 2) - checkWidth && x + 1 < GRIDSIZE / 2) {
						grid [x] [y] = true;
					}
				}

				//If this cell is meant to go up, make a path
				if (cell.Contains (((int)HilbertMapGenerator.Direction.UP).ToString ())) {
					if (x + 1 < (GRIDSIZE / 2) + checkWidth && x + 1 > (GRIDSIZE / 2) - checkWidth && y + 1 < GRIDSIZE / 2) {
						grid [x] [y] = true;
					}
				}

				//If this cell is meant to go right, make a path
				if (cell.Contains (((int)HilbertMapGenerator.Direction.RIGHT).ToString ())) {
					if (y + 1 < (GRIDSIZE / 2) + checkWidth && y + 1 > (GRIDSIZE / 2) - checkWidth && x + 1 > GRIDSIZE / 2) {
						grid [x] [y] = true;
					}
				}

				//Always keep the center open
				if (x + 1 == GRIDSIZE / 2 && y + 1 == GRIDSIZE / 2) {
					grid [x] [y] = true;
				}
			}
		}
	}

	void ApplyRules(){
		//POST: Applies the rules to each cell

		//Setting passage width
		int checkWidth = (PASSAGEWIDTH - 1)/2;

		//Applying rule
		for (int x = 1; x < grid.Length - 1; x++) {
			for (int y = 1; y < grid [x].Length - 1; y++) {
				//Counting neighbors
				int neighborsActive = NumberOfActiveNeighbors (x, y);

				//Rule: 4 active neighbors
				if (neighborsActive > ACTIVITYSWITCH) {
					grid [x] [y] = true;
				}
				if (neighborsActive < ACTIVITYSWITCH) {
					grid [x] [y] = false;
				}

				//ENSURING PATHS
				//If this cell is meant to go down, make a path
				if (cell.Contains (((int)HilbertMapGenerator.Direction.DOWN).ToString ())) {
					if (x + 1 < (GRIDSIZE / 2) + checkWidth && x + 1 > (GRIDSIZE / 2) - checkWidth && y + 1 > GRIDSIZE / 2) {
						grid [x] [y] = true;
					}
				}

				//If this cell is meant to go left, make a path
				if (cell.Contains (((int)HilbertMapGenerator.Direction.LEFT).ToString ())) {
					if (y + 1 < (GRIDSIZE / 2) + checkWidth && y + 1 > (GRIDSIZE / 2) - checkWidth && x + 1 < GRIDSIZE / 2) {
						grid [x] [y] = true;
					}
				}

				//If this cell is meant to go up, make a path
				if (cell.Contains (((int)HilbertMapGenerator.Direction.UP).ToString ())) {
					if (x + 1 < (GRIDSIZE / 2) + checkWidth && x + 1 > (GRIDSIZE / 2) - checkWidth && y + 1 < GRIDSIZE / 2) {
						grid [x] [y] = true;
					}
				}

				//If this cell is meant to go right, make a path
				if (cell.Contains (((int)HilbertMapGenerator.Direction.RIGHT).ToString ())) {
					if (y + 1 < (GRIDSIZE / 2) + checkWidth && y + 1 > (GRIDSIZE / 2) - checkWidth && x + 1 > GRIDSIZE / 2) {
						grid [x] [y] = true;
					}
				}
			}
		}
	}

	int NumberOfActiveNeighbors(int gridX, int gridY){
		//PRE: 0 < x < GRIDSIZE - 1, 0 < y < GRIDSIZE - 1
		//POST: returns the number of active neighbors who are directly adjacent

		//The count of the number of squares
		int count = 0;

		//Counting the squares
		for (int x = gridX - 1; x <= gridX + 1; x++) {
			for (int y = gridY - 1; y <= gridY + 1; y++) {
				if (grid [x] [y]) {
					count++;
				}
			}
		}

		//Returning the number
		return count;
	}

	void ProcessMap(){
		//POST: processes the map, removing unwanted regions and connecting other regions

		//Obtaining regions
		List<List<GridPosition>> wallRegions = GetRegions (false);
		List<List<GridPosition>> floorRegions = GetRegions (true);

		//Creating a list of surviving rooms
		List<Room> rooms = new List<Room> ();

		//Removing too small wall regions
		foreach (List<GridPosition> wallRegion in wallRegions) {
			if (wallRegion.Count < WALLTHRESHOLD) {
				
				//Removing region from the map
				foreach (GridPosition tile in wallRegion) {

					//Checking that it's not a wall
					if (tile.x != 0 && tile.y != 0 && tile.x != GRIDSIZE - 1 && tile.y != GRIDSIZE - 1) {
						grid [tile.x] [tile.y] = true;
					}
				}
			}
		}

		//Removing too small walkable regions
		foreach (List<GridPosition> floorRegion in floorRegions) {
			if (floorRegion.Count < TILETHRESHOLD) {
				
				//Removing region from the map
				foreach (GridPosition tile in floorRegion) {

					//Checking that it's not a wall
					if (tile.x != 0 && tile.y != 0 && tile.x != GRIDSIZE - 1 && tile.y != GRIDSIZE - 1) {
						grid [tile.x] [tile.y] = false;
					}
				}
			} 

			//If it's large enough, add it to our rooms
			else {
				rooms.Add (new Room (floorRegion));
			}
		}

		//Setting largest room to main room
		rooms.Sort();
		rooms [0].isMainRoom = true;
		rooms [0].isAccessibleFromMainRoom = true;

		//Connecting rooms
		ConnectClosestRooms(rooms);
	}

	void ConnectClosestRooms(List<Room> rooms, bool forceAccessibilityToMainRoom = false){
		//POST: connects rooms with the SINGULAR closest rooms

		//Setting the rooms we want to iterate through
		List<Room> roomListA = new List<Room> ();		//Rooms that aren't connected to main room when forcing accessibility
		List<Room> roomListB = new List<Room> ();		//Rooms that are connected to main room when forcing accessibility
		if (forceAccessibilityToMainRoom) {
			foreach (Room room in rooms) {
				if (room.isAccessibleFromMainRoom) {
					roomListB.Add (room);
				} else {
					roomListA.Add (room);
				}
			}
		} else {
			roomListA = rooms;
			roomListB = rooms;
		}

		//Keeping the best valuse
		float bestDistance = 0;
		GridPosition bestTileA = new GridPosition ();
		GridPosition bestTileB = new GridPosition ();
		Room bestRoomA = new Room();
		Room bestRoomB = new Room();
		bool possibleConnectionFound = false;

		//Iterating through the rooms
		foreach (Room roomA in roomListA) {

			//We want to look for all possible combinations before making passageways when forcing accessibility
			if (!forceAccessibilityToMainRoom) {
				possibleConnectionFound = false;

				//Ensuring we're not already connected to some room
				if(roomA.HasConnectedRoom()){
					continue;
				}
			}

			foreach (Room roomB in roomListB) {
				
				//Ensuring we're not checking the same room
				if (roomA == roomB || roomA.IsConnected(roomB)) {
					continue;
				}

				//Iterating through the edge tiles
				foreach (GridPosition edgeTileA in roomA.edgeTiles) {
					foreach (GridPosition edgeTileB in roomB.edgeTiles) {

						//Checking distance
						float distanceBetweenRooms = GridPosition.Distance (edgeTileA, edgeTileB);
						if (distanceBetweenRooms < bestDistance || !possibleConnectionFound) {
							bestDistance = distanceBetweenRooms;
							possibleConnectionFound = true;
							bestTileA = edgeTileA;
							bestTileB = edgeTileB;
							bestRoomA = roomA;
							bestRoomB = roomB;
						}

				//Ending iteration through edge tiles
					}
				}

			//Ending iteration through roomB
			}

			//Creating passageways for each room if we're not forcing accessibility
			if (possibleConnectionFound && !forceAccessibilityToMainRoom) {
				CreatePassageWay (bestRoomA, bestRoomB, bestTileA, bestTileB);
			}

		//Ending iteration through roomA
		}

		//Creating smallest passageways when forcing accessibility and calling again if we had to create a passageway
		if (possibleConnectionFound && forceAccessibilityToMainRoom) {
			CreatePassageWay (bestRoomA, bestRoomB, bestTileA, bestTileB);
			ConnectClosestRooms (rooms, true);
		}

		//Forcing connectivity
		if (!forceAccessibilityToMainRoom) {
			ConnectClosestRooms (rooms, true);
		}
	}

	void CreatePassageWay(Room roomA, Room roomB, GridPosition tileA, GridPosition tileB){
		//POST: creates a passageway from A to B

		//Connecting the rooms
		Room.ConnectRooms(roomA, roomB);

		//Getting the line between the two tiles
		List<GridPosition> line = GetLine(tileA, tileB);

		//Creating the passage
		foreach (GridPosition tile in line) {
			for (int x = -PASSAGEWIDTH; x <= PASSAGEWIDTH; x++) {
				for (int y = -PASSAGEWIDTH; y <= PASSAGEWIDTH; y++) {
					int drawX = tile.x + x;
					int drawY = tile.y + y;
					if (drawX > 1 && drawY > 1 && drawX < GRIDSIZE - 1 && drawY < GRIDSIZE - 1) {
						grid [drawX] [drawY] = true;
					}
				}
			}
		}
	}

	List<GridPosition> GetLine (GridPosition fromPos, GridPosition toPos){
		//POST: returns a list of gridPositions that replicate the line

		//The line we're returning
		List<GridPosition> line = new List<GridPosition> ();

		//The values of x and y we use
		int x = fromPos.x;
		int y = fromPos.y;

		//The difference in x and y
		int dx = toPos.x - fromPos.x;
		int dy = toPos.y - fromPos.y;

		//Temporary variables
		bool inverted = false;
		int step = (int) Mathf.Sign (dx);
		int gradientStep = (int) Mathf.Sign (dy);

		//The longest and shortest paths?
		int longest = Mathf.Abs (dx);
		int shortest = Mathf.Abs (dy);

		//Inverting if the above wasn't true
		if (longest < shortest) {
			inverted = true;
			longest = Mathf.Abs(dy);
			shortest = Mathf.Abs(dx);
			step = (int) Mathf.Sign (dy);
			gradientStep = (int) Mathf.Sign (dx);
		}

		//Using a gradient accumulation to determine curve
		int gradientAccumulation = longest / 2;
		for (int i =0; i <= longest; i ++) {

			//Adding point
			line.Add(new GridPosition(x,y));

			//Adding our step
			if (inverted) {
				y += step;
			}
			else {
				x += step;
			}

			//Modifying gradient
			gradientAccumulation += shortest;
			if (gradientAccumulation >= longest) {
				if (inverted) {
					x += gradientStep;
				}
				else {
					y += gradientStep;
				}
				gradientAccumulation -= longest;
			}
		}

		//Returning the line
		return line;
	}

	List<List<GridPosition>> GetRegions(bool type){
		//PRE: the type of region you want should be specified (false = wall, true = walkable)
		//POST: returns all the regions on the map

		//The regions
		List<List<GridPosition>> regions = new List<List<GridPosition>> ();

		//True = already looked at the tile
		bool[][] checkedTiles = new bool[GRIDSIZE][];
		for (int x = 0; x < checkedTiles.Length; x++) {
			checkedTiles [x] = new bool[GRIDSIZE];
			for (int y = 0; y < checkedTiles [x].Length; y++) {
				checkedTiles [x] [y] = false;
			}
		}

		//Iterating through the whole map, finding regions
		for (int x = 0; x < GRIDSIZE; x++) {
			for (int y = 0; y < GRIDSIZE; y++) {
				if (grid [x] [y] == type && !checkedTiles [x] [y]) {
					//Adding region
					List<GridPosition> newRegion = GetRegion (x, y);
					regions.Add (newRegion);

					//Setting the tiles to checked
					foreach (GridPosition tile in newRegion) {
						checkedTiles [tile.x] [tile.y] = true;
					}
				}
			}
		}

		//Returning the regions
		return regions;
	}

	List<GridPosition> GetRegion(int startX, int startY){
		//POST: returns a list of grid positions representing that region

		//Our returned region
		List<GridPosition> tiles = new List<GridPosition> ();		

		//True = already looked at the tile
		bool[][] checkedTiles = new bool[GRIDSIZE][];
		for (int x = 0; x < checkedTiles.Length; x++) {
			checkedTiles [x] = new bool[GRIDSIZE];
			for (int y = 0; y < checkedTiles [x].Length; y++) {
				checkedTiles [x] [y] = false;
			}
		}

		//Creating a queue for checking coordinates
		Queue<GridPosition> tilesToCheck = new Queue<GridPosition>();
		tilesToCheck.Enqueue(new GridPosition(startX, startY));
		checkedTiles [startX] [startY] = true;

		//Setting the type we are looking for
		bool type = grid [startX] [startY];

		//Iterating through the queue
		while (tilesToCheck.Count > 0) {
			//Obtaining new tile and setting it as checked
			GridPosition tile = tilesToCheck.Dequeue ();

			//Adding tile to our list
			tiles.Add(tile);

			//Looking at adjacent tiles
			//TODO: just manually check

			//Tile to the left
			if (tile.x > 0 && !checkedTiles [tile.x - 1] [tile.y] && grid [tile.x - 1] [tile.y] == type) {
				checkedTiles [tile.x - 1] [tile.y] = true;
				tilesToCheck.Enqueue (new GridPosition (tile.x - 1, tile.y));
			}

			//Tile to the right
			if (tile.x < GRIDSIZE - 1 && !checkedTiles [tile.x + 1] [tile.y] && grid [tile.x + 1] [tile.y] == type) {
				checkedTiles [tile.x + 1] [tile.y] = true;
				tilesToCheck.Enqueue (new GridPosition (tile.x + 1, tile.y));
			}

			//Tile below
			if (tile.y > 0 && !checkedTiles [tile.x] [tile.y - 1] && grid [tile.x] [tile.y - 1] == type) {
				checkedTiles [tile.x] [tile.y - 1] = true;
				tilesToCheck.Enqueue (new GridPosition (tile.x, tile.y - 1));
			}

			//Tile above
			if (tile.y < GRIDSIZE - 1 && !checkedTiles [tile.x] [tile.y + 1] && grid [tile.x] [tile.y + 1] == type) {
				checkedTiles [tile.x] [tile.y + 1] = true;
				tilesToCheck.Enqueue (new GridPosition (tile.x, tile.y + 1));
			}
		}

		//Returning region
		return tiles;
	}
}
