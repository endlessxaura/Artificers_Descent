using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Populator {
	//Public variables
	public int[,] difficultyMap;
	public int[,] pickupMap;
	public int[,] mapMatrix;
	public Settings settings;

	//Private variables
	

	//Constructor
	public Populator(int[,] mapMatrix){
		//PRE: the mapMatrix must have a 1 for main cells, 2 for start, 3 for end, and 0 for empty
		//POST: constructs a populator with the specified map matrix
		this.mapMatrix = mapMatrix;
	}

	//Functions
	public void ConstraintPropagation(Settings settings, int amplifier){
		//POST: performs constraint propagation to construct the difficulty map

		//Initializing the difficulty map
		int numberOfCells = 0;
		this.settings = settings;
		difficultyMap = new int[mapMatrix.GetLength(0), mapMatrix.GetLength(1)];
		pickupMap = new int[mapMatrix.GetLength(0), mapMatrix.GetLength(1)];
		for (int x = 0; x < mapMatrix.GetLength (0); x++) {
			for (int y = 0; y < mapMatrix.GetLength (1); y++) {
				if (mapMatrix [x, y] == 1) {
					difficultyMap [x, y] = 1;
					pickupMap [x, y] = 1;
					numberOfCells += 1;
				} else {
					difficultyMap [x, y] = 0;
					pickupMap [x, y] = 0;
				}
			}
		}

		//Iterating through the map, propagating difficulty
		int mapDifficulty = 0;
		int mapPickup = 0;
		int currentX = 0;
		int currentY = 0;
		int numberOfIterations = 0;
		while (mapDifficulty < settings.minDifficulty * amplifier || mapDifficulty > settings.maxDifficulty * amplifier
		       || mapPickup < settings.minPickup * amplifier / 2 || mapPickup > settings.maxPickup * amplifier / 2) {

			//If this is a node, make a value
			if (mapMatrix [currentX, currentY] == 1) {

				//Creating values
				int newDifficulty = Random.Range (0, Mathf.Max (2, Mathf.CeilToInt (settings.maxDifficulty / numberOfCells)));
				int newPickup = Random.Range (0, Mathf.Max (2, Mathf.CeilToInt (settings.maxPickup / numberOfCells)));

				//Removing previous values
				mapDifficulty -= difficultyMap [currentX, currentY];
				mapPickup -= pickupMap [currentX, currentY];

				//Adding new values
				difficultyMap [currentX, currentY] = newDifficulty;
				pickupMap [currentX, currentY] = newPickup;
				mapDifficulty += newDifficulty;
				mapPickup += newPickup;
			}
			currentX += 1;
			if (currentX >= mapMatrix.GetLength (0)) {
				currentX = 0;
				currentY += 1;
			}
			if (currentY >= mapMatrix.GetLength (1)) {
				currentY = 0;
				numberOfIterations += 1;
			}
			if (numberOfIterations == 10) {
				break;
			}
		}
	}

	public int[,] Populate(bool[][] grid, string cell, int x, int y){
		//PRE: as above, except uses variable enemy and obstacle dimensions
		//POST: returns a 2d array representing the placement of object per the dimensions requested
		//		the number 2 is for enemy, the number 3 is for obstacle, and 4 is a patrol point
		//		5 is a start point, 6 is an end point, 7 is for pickup

		//Calibrating the obstacle map
		int[,] obstacleMap = new int[grid.Length, grid[0].Length];
		for(int gridX = 0; gridX < grid.Length; gridX++){
			for (int gridY = 0; gridY < grid [0].Length; gridY++) {
				if (grid [gridX] [gridY]) {
					obstacleMap [gridX, gridY] = 1;
				} else {
					obstacleMap [gridX, gridY] = 0;
				}
			}
		}

		//If the cell is the start, placing the start location
		if (cell.Contains ("7")) {
			bool placedSpawn = false;
			while (!placedSpawn) {
				int startX = Random.Range (0, grid.Length);
				int startY = Random.Range(0, grid[0].Length);
				if (obstacleMap [startX, startY] == 1 && CheckSpace(obstacleMap, startX, startY, 2)) {
					obstacleMap [startX, startY] = 5;
					placedSpawn = true;
				}
			}
		}

		//If the cell is the end, place the end location
		if (cell.Contains ("6")) {
			bool placedEnd = false;
			while (!placedEnd) {
				int startX = Random.Range (0, grid.Length);
				int startY = Random.Range(0, grid[0].Length);
				if (obstacleMap [startX, startY] == 1 && CheckSpace(obstacleMap, startX, startY, 2)) {
					obstacleMap [startX, startY] = 6;
					placedEnd = true;
				}
			}
		}

		//Placing enemies
		int numberOfEnemyCells = 0;
		int numberOfEnemyIterations = 0;
		while (numberOfEnemyCells < difficultyMap [x, y] && numberOfEnemyIterations < 10) {
			for (int mapX = 2; mapX < obstacleMap.GetLength (0) - 2; mapX++) {
				for (int mapY = 2; mapY < obstacleMap.GetLength (1) - 2; mapY++) {
					if (obstacleMap [mapX, mapY] == 1 && CheckSpace(obstacleMap, mapX, mapY, 1)) {
						if (Random.Range (0f, 1f) < ((float)1 / (obstacleMap.GetLength (0) * obstacleMap.GetLength (1))) &&
						    numberOfEnemyCells < difficultyMap [x, y]) {
							obstacleMap [mapX, mapY] = 2;
							numberOfEnemyCells += 1;
						}
					}
				}
			}
			numberOfEnemyIterations++;
		}

		//Placing pickups
		int numberOfPickupCells = 0;
		int numberOfPickupIterations = 0;
		while (numberOfPickupCells < pickupMap [x, y] && numberOfPickupIterations < 10) {
			for (int mapX = 2; mapX < obstacleMap.GetLength (0) - 2; mapX++) {
				for (int mapY = 2; mapY < obstacleMap.GetLength (1) - 2; mapY++) {
					if (obstacleMap [mapX, mapY] == 1 && CheckSpace(obstacleMap, mapX, mapY, 1)) {
						if (Random.Range (0f, 1f) < ((float)1 / (obstacleMap.GetLength (0) * obstacleMap.GetLength (1))) &&
							numberOfPickupCells < pickupMap [x, y]) {
							obstacleMap [mapX, mapY] = 7;
							numberOfPickupCells += 1;
						}
					}
				}
			}
			numberOfPickupIterations++;
		}

		//Placing Obstacles
		for (int mapX = 1; mapX < obstacleMap.GetLength (0) - 1; mapX++) {
			for (int mapY = 1; mapY < obstacleMap.GetLength (1) - 1; mapY++) {
				if (obstacleMap [mapX, mapY] == 1 && CheckSpace(obstacleMap, mapX, mapY, 1)) {
					if (Random.Range (0f, 1f) < settings.obstacleDensity &&
						!IsOnMainPath(cell, obstacleMap.GetLength(0), mapX, mapY)) {
						obstacleMap [mapX, mapY] = 3;
					}
				}
			}
		}

		//Randomly placing patrol points
		for (int mapX = 2; mapX < obstacleMap.GetLength (0) - 2; mapX++) {
			for (int mapY = 2; mapY < obstacleMap.GetLength (1) - 2; mapY++) {
				if (obstacleMap [mapX, mapY] == 1 && CheckSpace(obstacleMap, mapX, mapY, 2)) {
					if (Random.Range (0f, 1f) < settings.patrolDensity) {
						obstacleMap [mapX, mapY] = 4;
					}
				}
			}
		}

		//Returning the obstacle map
		return obstacleMap;
	}

	bool CheckSpace(int[,] currentMap, int x, int y, int distance){
		//POST: returns true if the surrounding space is 1
		for (int i = -distance; i <= distance; i++) {
			for (int j = -distance; j <= distance; j++) {
				if (x + i < currentMap.GetLength(0) && x + i > 0 &&
					y + j < currentMap.GetLength(1) && y + j > 0 &&
					currentMap [x + i, y + j] != 1) {
					return false;
				}
			}
		}
		return true;
	}

	bool IsOnMainPath(string cell, int gridSize, int x, int y){
		//PRE: 0 <= x < GRIDSIZE, 0 <= y < GRIDSIZE
		//POST: returns if the point is on the main path

		//Setting passage width
		int checkWidth = 1;

		//If this cell is meant to go down, make a path
		if (cell.Contains (((int)HilbertMapGenerator.Direction.DOWN).ToString ())) {
			if (x + 1 <= (gridSize / 2) + checkWidth && x + 1 >= (gridSize / 2) - checkWidth && y + 1 >= (gridSize / 2) - checkWidth) {
				return true;
			}
		}

		//If this cell is meant to go left, make a path
		if (cell.Contains (((int)HilbertMapGenerator.Direction.LEFT).ToString ())) {
			if (y + 1 <= (gridSize / 2) + checkWidth && y + 1 >= (gridSize / 2) - checkWidth && x + 1 <= (gridSize / 2) + checkWidth) {
				return true;
			}
		}

		//If this cell is meant to go up, make a path
		if (cell.Contains (((int)HilbertMapGenerator.Direction.UP).ToString ())) {
			if (x + 1 <= (gridSize / 2) + checkWidth && x + 1 >= (gridSize / 2) - checkWidth && y + 1 <= (gridSize / 2) + checkWidth) {
				return true;
			}
		}

		//If this cell is meant to go right, make a path
		if (cell.Contains (((int)HilbertMapGenerator.Direction.RIGHT).ToString ())) {
			if (y + 1 <= (gridSize / 2) + checkWidth && y + 1 >=(gridSize / 2) - checkWidth && x + 1 >= (gridSize / 2) - checkWidth) {
				return true;
			}
		}

		//None of the above
		return false;
	}
}