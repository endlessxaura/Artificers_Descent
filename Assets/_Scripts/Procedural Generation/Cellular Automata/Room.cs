using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class Room : IComparable<Room> {
	/*Public Properties*/
	public List<GridPosition> tiles;			//The space within the room
	public List<GridPosition> edgeTiles;		//The edges of the room
	public bool isAccessibleFromMainRoom;		//True if this room can access the main room
	public bool isMainRoom;						//True if this is the main room
	List<Room> connectedRooms;					//Rooms that share a passage

	/*Constructors*/
	public Room(){
		//Initiating variables
		tiles = new List<GridPosition>();
		connectedRooms = new List<Room> ();
		edgeTiles = new List<GridPosition> ();
		isAccessibleFromMainRoom = false;
		isMainRoom = false;
	}

	public Room (List<GridPosition> tiles){
		//Initiating variables
		this.tiles = tiles;
		connectedRooms = new List<Room> ();
		edgeTiles = new List<GridPosition> ();
		isAccessibleFromMainRoom = false;
		isMainRoom = false;
		CalculateEdgeTiles ();
	}

	public void SetAccessibleToMainRoom(){
		//POST: sets that this is accessible to the main room and the same for all connected rooms
		if (!isAccessibleFromMainRoom) {
			isAccessibleFromMainRoom = true;
			foreach (Room room in connectedRooms) {
				room.SetAccessibleToMainRoom ();
			}
		}
	}

	public static void ConnectRooms(Room A, Room B){
		//POST: adds each room to eachothers connectedRoom lists and sets their accessibility accordingly
		if (A.isAccessibleFromMainRoom) {
			B.SetAccessibleToMainRoom ();
		} else if (B.isAccessibleFromMainRoom) {
			A.SetAccessibleToMainRoom ();
		}
		A.connectedRooms.Add (B);
		B.connectedRooms.Add (A);
	}

	public void CalculateEdgeTiles(){
		//POST: calculates what tiles are edge tiles

		//Determining the edge tiles by counting the number of neighbors. If it is 4, then it is not an edge tile
		int[] numberOfNeighbors = new int[tiles.Count];
		for (int i = 0; i < tiles.Count; i++) {
			for (int j = i + 1; j < tiles.Count; j++) {
				if ((tiles [i].x == tiles [j].x && Mathf.Abs (tiles [i].y - tiles [j].y) <= 1) ||	//Neighbors on the x
					(tiles [i].y == tiles [j].y && Mathf.Abs (tiles [i].x - tiles [j].x) <= 1)) {	//Neighbors on the y
					numberOfNeighbors [i] += 1;
					numberOfNeighbors [j] += 1;
				}
			}
		}

		//Setting the edge tiles accordingly
		for (int i = 0; i < numberOfNeighbors.Length; i++) {
			if (numberOfNeighbors [i] < 4) {
				edgeTiles.Add (tiles [i]);
			}
		}
	}

	public bool HasConnectedRoom(){
		//POST: returns true if the room has a connected room
		return connectedRooms.Count > 0;
	}

	public bool IsConnected(Room other){
		//POST: returns true if the connectedRoom list contains other
		return connectedRooms.Contains(other);
	}

	public int CompareTo(Room other){
		//POST: 1 if this is smaller, 0 if equal, -1 if this is bigger
		//NOTE: DELIBERTELY REVERSE ORDER TO SORT FROM LARGEST TO SMALLEST
		return other.tiles.Count.CompareTo(tiles.Count);
	}
}
