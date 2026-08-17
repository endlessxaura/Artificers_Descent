using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NavMeshObstacleGenerator {
	//Functions
	public static List<Region> GenerateNavMeshObstacles(bool[][] grid){
		//POST: generates the regions for the navmeshobstacles
		return FindRegions (false, grid);
	}

	static List<Region> FindRegions(bool type, bool[][] grid){
		//POST: returns a list of regions that are of the specified type

		//Making the list of rooms
		List<Region> regions = new List<Region>();

		//Making flags for checked spaces
		bool[][] checkedSpaces = new bool[grid.Length][];
		for (int x = 0; x < grid.Length; x++) {
			checkedSpaces [x] = new bool[grid.Length];
			for (int y = 0; y < grid.Length; y++) {
				checkedSpaces [x] [y] = false;
			}
		}

		//Iteratively find the regions
		for (int x = 0; x < grid.Length; x++) {
			for (int y = 0; y < grid.Length; y++) {

				//If the space is good
				if (grid [x] [y] == type && !checkedSpaces [x] [y]) {

					//Find the room
					Region region = FindRegion (x, y, checkedSpaces, grid);	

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

	static Region FindRegion(int x, int y, bool[][] checkedSpaces, bool[][] grid){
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
			if (currX > grid.Length - 1 || checkedSpaces [currX] [y]) {
				break;
			}
		}

		//Setting maxX
		region.maximumX = currX - 1;

		//Iterating over y
		bool sentinel = true;
		while (sentinel) {
			currY += 1;
			if (currY > grid.Length - 1) {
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
}
