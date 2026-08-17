using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BinarySpacePartitioner {
	//NOTE: A VALUE OF TRUE MEANS ITS A WALKABLE SPACE

	/*Public Properties*/
	public bool[][] grid;
	public string cell;

	/*Private Properties*/

	/*Constants*/
	private const int GRIDSIZE = 32;
	private const int MAXIMUMSPACE = (GRIDSIZE * GRIDSIZE) / 4;
	private const int PASSAGEWIDTH = 5;
	private const int DOORWIDTH = 3;
	private const int TILETHRESHOLD = 32;

	/*Constructors*/
	public BinarySpacePartitioner(string cell){
		this.cell = cell;
		ConstructGrid ();
	}

	/*Functions*/
	public void ConstructGrid(){
		//POST: constructs the grid

		grid = new bool[GRIDSIZE][];
		for (int i = 0; i < GRIDSIZE; i++) {
			grid [i] = new bool[GRIDSIZE];
			for (int j = 0; j < GRIDSIZE; j++) {
				grid [i] [j] = false;
			}
		}

		//Force Main Path
		ForceMainPath();

		//Obtaining close regions after having forced the main path
		List<Region> subRegions = FindRegions(false);

		//Partitioning each subregion
		List<Region> roomRegions = new List<Region>();
		foreach (Region region in subRegions) {
			List<Region> tempRegions = PartitionSpace (region);
			foreach (Region tempRegion in tempRegions) {
				roomRegions.Add (tempRegion);
			}
		}

		//Creating rooms for the room regions
		List<Region> rooms = CreateRooms(roomRegions);
		foreach (Region room in rooms) {
			for (int x = room.minimumX; x <= room.maximumX; x++) {
				for (int y = room.minimumY; y <= room.maximumY; y++) {
					grid [x] [y] = true;
				}
			}
		}

		//Processing the map
		ProcessMap();
	}	

	List<Region> PartitionSpace(Region region){
		//PRE: the minimumX, maximumX, minimumY, and maximumY must correspond to the minimum and maximum x and y values in the region
		//POST: partitions the grid into smaller spaces and returns them as lists of rooms

		//Initializing room list
		List<Region> subRegions = new List<Region>();

		//If the region is already of good size, just add and return
		if (region.Volume () < MAXIMUMSPACE) {
			subRegions.Add (region);
			return subRegions;
		}

		//Deciding to partition horizontally or vertically
		bool vertical = false;
		if ((region.maximumX - region.minimumX) > (region.maximumY - region.minimumY)) {
			vertical = true;
		}

		//Deciding value of partition somewhere close to the middle
		float partitionValue = Random.Range(25, 75) * .01f;

		//Determining partition position
		int partitionPosition;
		if (vertical) {
			partitionPosition = region.minimumX + Mathf.RoundToInt(((region.maximumX - region.minimumX) * partitionValue));
		} else {
			partitionPosition = region.minimumY + Mathf.RoundToInt(((region.maximumY - region.minimumY) * partitionValue));
		}

		//Making the partition regions
		Region regionA;
		Region regionB;
		if (vertical) {

			//Left
			regionA = new Region (region.minimumX, partitionPosition - 1, region.minimumY, region.maximumY);

			//Right
			regionB = new Region (partitionPosition + 1, region.maximumX, region.minimumY, region.maximumY);
		} else {

			//Bottom
			regionA = new Region (region.minimumX, region.maximumX, region.minimumY, partitionPosition - 1);

			//Top
			regionB = new Region (region.minimumX, region.maximumX, partitionPosition + 1, region.maximumY);
		}

		//Adding to the subRegions
		if (regionA.Volume () > MAXIMUMSPACE) {
			subRegions.AddRange (PartitionSpace (regionA));
		} else {
			subRegions.Add (regionA);
		}
		if (regionB.Volume () > MAXIMUMSPACE) {
			subRegions.AddRange (PartitionSpace (regionB));
		} else {
			subRegions.Add (regionB);
		}

		//Returning the subregions
		return subRegions;
	}

	List<Region> CreateRooms (List<Region> subRegions){
		//POST: creates a list of rooms from the region, from the whole sub-region to half of it

		//Initializing rooms
		List<Region> rooms = new List<Region>();

		//Computing a room for each subregion
		foreach (Region subRegion in subRegions) {
			
			//Getting some region within it
			Region room = new Region();
			int middleX = Mathf.FloorToInt ((subRegion.minimumX + subRegion.maximumX) / 2);
			int middleY = Mathf.FloorToInt ((subRegion.minimumY + subRegion.maximumY) / 2);
			room.minimumX = Random.Range (subRegion.minimumX, middleX);
			room.maximumX = Random.Range (middleX, subRegion.maximumX);
			room.minimumY = Random.Range (subRegion.minimumY, middleY);
			room.maximumY = Random.Range (middleY, subRegion.maximumY);

			//Adding the room
			rooms.Add(room);
		}

		//Returning the rooms
		return rooms;
	}

	void ForceMainPath(){
		//POST: returns true if this is on the main path

		//Setting passage width
		int checkWidth = (PASSAGEWIDTH - 1)/2;

		for (int x = 0; x < GRIDSIZE; x++) {
			for (int y = 0; y < GRIDSIZE; y++) {
				if (IsOnMainPath (x, y)) {
					grid [x] [y] = true;
				}
				if (IsHallwayWall (x, y)) {
					grid [x] [y] = false;
				}
			}
		}
	}

	void ProcessMap(){
		//POST: connects all the rooms and removes rooms that are too small

		//Finding regions
		List<Region> rooms = FindRegions(true);

		//Removing small rooms
		List<Region> removedRooms = new List<Region> ();
		foreach (Region room in rooms) {

			//Removing if it's not a good sized room
			if (room.Volume () < TILETHRESHOLD || (room.maximumX - room.minimumX) < DOORWIDTH + 2 || (room.maximumY - room.minimumY) < DOORWIDTH + 2) {
				removedRooms.Add (room);
			}
		}
		foreach (Region room in removedRooms) {
			for (int x = room.minimumX; x <= room.maximumX; x++) {
				for (int y = room.minimumY; y <= room.maximumY; y++) {
					grid [x] [y] = false;
				}
			}
		}

		//Re-finding rooms
		rooms = FindRegions (true);

		//Connecting all the rooms to the center
		ConnectRooms(rooms);

		//Removing rooms that aren't  connected to main path
		foreach (Region room in rooms) {
			if (!room.connectedToMainPath) {
				for (int x = room.minimumX; x <= room.maximumX; x++) {
					for (int y = room.minimumY; y <= room.maximumY; y++) {
						grid [x] [y] = false;
					}
				}
			}
		}
	}

	void ConnectRooms(List<Region> rooms){
		//POST: connects every room in the list of rooms to the main hallway

		//For the door width
		int checkWidth = (DOORWIDTH - 1) / 2;

		foreach (Region room in rooms) {
			
			//Obtaining center point of the room
			GridPosition middle = new GridPosition((room.minimumX + room.maximumX) / 2, (room.minimumY + room.maximumY) / 2);

			//If the room is on the main path, continue to the next room
			if (IsOnMainPath (middle.x, middle.y)) {
				continue;
			}

			//Trying to find a path to the main path
			GridPosition pathPos = new GridPosition();
			bool pathPosFound = false;
			for (int i = 0; i < GRIDSIZE; i++) {
				if (IsOnMainPath(middle.x - i, middle.y)) {
					pathPos = new GridPosition (middle.x - i, middle.y);
					pathPosFound = true;
					break;
				}
				if (IsOnMainPath(middle.x + i, middle.y)) {
					pathPos = new GridPosition (middle.x + i, middle.y);
					pathPosFound = true;
					break;
				}
				if (IsOnMainPath(middle.x, middle.y - i)) {
					pathPos = new GridPosition (middle.x, middle.y - i);
					pathPosFound = true;
					break;
				}
				if (IsOnMainPath(middle.x, middle.y + i)) {
					pathPos = new GridPosition (middle.x, middle.y + i);
					pathPosFound = true;
					break;
				}
			}

			//If the path position is found, then we'll just move in a straight line to it
			if (pathPosFound) {

				//Connecting horizontally 
				if (pathPos.y == middle.y) {

					//Moving right
					if (pathPos.x > middle.x) {
						int distanceToMove = pathPos.x - middle.x;
						for (int i = 1; i <= distanceToMove; i++) {
							for (int j = -checkWidth; j <= checkWidth; j++) {
								grid [middle.x + i] [middle.y + j] = true;
							}
						}
					} 

					//Moving left
					else {
						int distanceToMove = middle.x - pathPos.x;
						for (int i = 1; i <= distanceToMove; i++) {
							for (int j = -checkWidth; j <= checkWidth; j++) {
								grid [middle.x - i] [middle.y + j] = true;
							}
						}
					}
				}

				//Connecting vertically
				if (pathPos.x == middle.x) {

					//Moving up
					if (pathPos.y > middle.y) {
						int distancetoMove = pathPos.y - middle.y;
						for (int i = 1; i <= distancetoMove; i++) {
							for (int j = -checkWidth; j <= checkWidth; j++) {
								grid [middle.x + j] [middle.y + i] = true;
							}
						}
					} 

					//Moving down
					else {
						int distanceToMove = middle.y - pathPos.y;
						for (int i = 1; i <= distanceToMove; i++) {
							for (int j = -checkWidth; j <= checkWidth; j++) {
								grid [middle.x + j] [middle.y - i] = true;
							}
						}
					}
				}

				//Marking its connection
				room.connectedToMainPath = true;
			}
		}
	}

	List<Region> FindRegions(bool type){
		//POST: returns a list of regions that are of the specified type

		//Making the list of rooms
		List<Region> regions = new List<Region>();

		//Making flags for checked spaces
		bool[][] checkedSpaces = new bool[GRIDSIZE][];
		for (int x = 0; x < GRIDSIZE; x++) {
			checkedSpaces [x] = new bool[GRIDSIZE];
			for (int y = 0; y < GRIDSIZE; y++) {
				if (IsHallwayWall (x, y)) {
					checkedSpaces [x] [y] = true;
				} else if (IsOnMainPath (x, y)) {
					checkedSpaces [x] [y] = true;
				} else if (IsWall (x, y)) {
					checkedSpaces [x] [y] = true;
				} else {
					checkedSpaces [x] [y] = false;
				}
			}
		}

		//Iteratively find the regions
		for (int x = 1; x < GRIDSIZE - 1; x++) {
			for (int y = 1; y < GRIDSIZE - 1; y++) {

				//If the space is good
				if (grid [x] [y] == type && !checkedSpaces [x] [y]) {

					//Find the room
					Region region = FindRegion (x, y, checkedSpaces);	

					//Marked the spaces as checked
					for (int roomX = region.minimumX; roomX <= region.maximumX; roomX++) {
						for (int roomY = region.minimumY; roomY <= region.maximumY; roomY++) {
							checkedSpaces [roomX] [roomY] = true;
						}
					}

					//Add the room to the rooms
					regions.Add(region);
				}
			}
		}

		//Returning the rooms
		return regions;
	}

	Region FindRegion(int x, int y, bool[][] checkedSpaces){
		//PRE: (x, y) must be the topleft corner of a region you want
		//POST: finds a region starting at the topleft corner

		//Starting the room
		Region region = new Region();
		region.minimumX = x;
		region.minimumY = y;
		bool type = grid [x] [y];

		//Iterators
		int currX = x;
		int currY = y;

		//Iterating over x
		while (grid [currX] [y] == type) {
			currX += 1;
			if (currX > GRIDSIZE - 1 || checkedSpaces [currX] [y]) {
				break;
			}
		}

		//Setting maxX
		region.maximumX = currX - 1;

		//Iterating over y
		bool sentinel = true;
		while (sentinel) {
			currY += 1;
			if (currY > GRIDSIZE - 1) {
				break;
			}
			for(int i = x; i < currX; i++){
				if (grid [i] [currY] != type || checkedSpaces[i][currY]) {
					sentinel = false;
				}
			}
		}

		//Setting minY
		region.maximumY = currY - 1;

		//Returning the room
		return region;
	}

	bool IsOnMainPath(int x, int y){
		//PRE: 0 <= x < GRIDSIZE, 0 <= y < GRIDSIZE
		//POST: returns if the point is on the main path

		//Setting passage width
		int checkWidth = (PASSAGEWIDTH - 1)/2;

		//If this cell is meant to go down, make a path
		if (cell.Contains (((int)HilbertMapGenerator.Direction.DOWN).ToString ())) {
			if (x + 1 <= (GRIDSIZE / 2) + checkWidth && x + 1 >= (GRIDSIZE / 2) - checkWidth && y + 1 >= (GRIDSIZE / 2) - checkWidth) {
				return true;
			}
		}

		//If this cell is meant to go left, make a path
		if (cell.Contains (((int)HilbertMapGenerator.Direction.LEFT).ToString ())) {
			if (y + 1 <= (GRIDSIZE / 2) + checkWidth && y + 1 >= (GRIDSIZE / 2) - checkWidth && x + 1 <= (GRIDSIZE / 2) + checkWidth) {
				return true;
			}
		}

		//If this cell is meant to go up, make a path
		if (cell.Contains (((int)HilbertMapGenerator.Direction.UP).ToString ())) {
			if (x + 1 <= (GRIDSIZE / 2) + checkWidth && x + 1 >= (GRIDSIZE / 2) - checkWidth && y + 1 <= (GRIDSIZE / 2) + checkWidth) {
				return true;
			}
		}

		//If this cell is meant to go right, make a path
		if (cell.Contains (((int)HilbertMapGenerator.Direction.RIGHT).ToString ())) {
			if (y + 1 <= (GRIDSIZE / 2) + checkWidth && y + 1 >=(GRIDSIZE / 2) - checkWidth && x + 1 >= (GRIDSIZE / 2) - checkWidth) {
				return true;
			}
		}

		//None of the above
		return false;
	}

	bool IsHallwayWall(int x, int y){
		//PRE: 0 <= x < GRIDSIZE, 0 <= y < GRIDSIZE
		//POST: returns if the point is the wall of the main path

		//Setting passage width
		int checkWidth = (PASSAGEWIDTH + 1)/2;

		//If this cell is meant to go down, make a path
		if (cell.Contains (((int)HilbertMapGenerator.Direction.DOWN).ToString ())) {
			if ((x + 1 == (GRIDSIZE / 2) + checkWidth || x + 1 == (GRIDSIZE / 2) - checkWidth) && y + 1 >= (GRIDSIZE / 2) + checkWidth) {
				return true;
			}
		}

		//If this cell is meant to go left, make a path
		if (cell.Contains (((int)HilbertMapGenerator.Direction.LEFT).ToString ())) {
			if ((y + 1 == (GRIDSIZE / 2) + checkWidth || y + 1 == (GRIDSIZE / 2) - checkWidth) && x + 1 <= (GRIDSIZE / 2) - checkWidth) {
				return true;
			}
		}

		//If this cell is meant to go up, make a path
		if (cell.Contains (((int)HilbertMapGenerator.Direction.UP).ToString ())) {
			if ((x + 1 == (GRIDSIZE / 2) + checkWidth || x + 1 == (GRIDSIZE / 2) - checkWidth) && y + 1 <= (GRIDSIZE / 2) - checkWidth) {
				return true;
			}
		}

		//If this cell is meant to go right, make a path
		if (cell.Contains (((int)HilbertMapGenerator.Direction.RIGHT).ToString ())) {
			if ((y + 1  == (GRIDSIZE / 2) + checkWidth || y + 1 == (GRIDSIZE / 2) - checkWidth) && x + 1 >= (GRIDSIZE / 2) + checkWidth) {
				return true;
			}
		}

		//If this cell is not meant to go down, close the path
		if (!cell.Contains (((int)HilbertMapGenerator.Direction.DOWN).ToString ())) {
			if (x + 1 <= (GRIDSIZE / 2) + checkWidth && x + 1 >= (GRIDSIZE / 2) - checkWidth && y + 1 == (GRIDSIZE / 2) + checkWidth) {
				return true;
			}
		}

		//If this cell is not meant to go left, close the path
		if (!cell.Contains (((int)HilbertMapGenerator.Direction.LEFT).ToString ())) {
			if (y + 1 <= (GRIDSIZE / 2) + checkWidth && y + 1 >= (GRIDSIZE / 2) - checkWidth && x + 1 == (GRIDSIZE / 2) - checkWidth) {
				return true;
			}
		}

		//If this cell is not meant to go up, close the path
		if (!cell.Contains (((int)HilbertMapGenerator.Direction.UP).ToString ())) {
			if (x + 1 <= (GRIDSIZE / 2) + checkWidth && x + 1 >= (GRIDSIZE / 2) - checkWidth && y + 1 == (GRIDSIZE / 2) - checkWidth) {
				return true;
			}
		}

		//If this cell is not meant to go right, close the path
		if (!cell.Contains (((int)HilbertMapGenerator.Direction.RIGHT).ToString ())) {
			if (y + 1 <= (GRIDSIZE / 2) + checkWidth && y + 1 >= (GRIDSIZE / 2) - checkWidth && x + 1 == (GRIDSIZE / 2) + checkWidth) {
				return true;
			}
		}

		//None of the above
		return false;
	}

	bool IsWall(int x, int y){
		return x == 0 || y == 0 || x == GRIDSIZE - 1 || y == GRIDSIZE - 1;
	}
}
