using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CellularMeshGenerator : MonoBehaviour {
	/*Public Properties*/
	public MeshFilter ceiling;
	public MeshCollider ceilingCollider;
	public MeshFilter walls;
	public MeshCollider wallCollider;
	public MeshFilter invertedWalls;
	public MeshCollider invertedWallCollider;
	public MeshFilter floor;
	public MeshCollider floorCollider;
	public UnityEngine.AI.NavMeshObstacle navMeshObstacleObject;

	//Hidden
	[HideInInspector] public readonly int size = 31;
	[HideInInspector] public string cell;
	[HideInInspector] public CellularAutomata cellularAutomata;
	[HideInInspector] public MarchingSquares marchingSquares;
	[HideInInspector] public readonly float SQUARESIZE = 1f;

	/*Private Properties*/
	string randomCell;

	/*Components*/

	/*Constants*/

	// Use this for initialization
	void Start () {
		//Determining random cell
		randomCell = Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString ();
	}

	// Update is called once per frame
	void Update () {

	}

	public void MakeMap(){
		//POST: makes the map as a gameobject and returns the wallHeight

		//Starting the resources
		if (cell == null || cell == "") {
			cellularAutomata = new CellularAutomata (randomCell);
		} else {
			cellularAutomata = new CellularAutomata (cell);
		}
		marchingSquares = new MarchingSquares (cellularAutomata.grid, SQUARESIZE);

		//Setting mesh
		if (ceiling != null) {
			ceiling.mesh = marchingSquares.mapMesh;
			ceiling.transform.localPosition = new Vector3 (0, marchingSquares.wallHeight, 0);
		}
		if (ceilingCollider != null) {
			ceilingCollider.sharedMesh = marchingSquares.mapMesh;
		}
		if (walls != null) {
			walls.mesh = marchingSquares.wallMesh;
		}
		if (wallCollider != null) {
			wallCollider.sharedMesh = marchingSquares.wallMesh;
		}
		if (invertedWalls != null) {
			invertedWalls.mesh = marchingSquares.invertedWallMesh;
		}
		if (invertedWallCollider != null) {
			invertedWallCollider.sharedMesh = marchingSquares.invertedWallMesh;
		}
		if (floor != null) {
			floor.mesh = marchingSquares.invertedMapMesh;
		}
		if (floorCollider != null) {
			floorCollider.sharedMesh = marchingSquares.invertedMapMesh;
		}

		//Generating navMeshObstacles
		if (navMeshObstacleObject != null) {
			List<Region> navMeshObstacleRegions = NavMeshObstacleGenerator.GenerateNavMeshObstacles(cellularAutomata.grid);
			foreach (Region obstacleRegion in navMeshObstacleRegions) {
				GameObject obj = Instantiate(navMeshObstacleObject.gameObject);				
				obj.transform.parent = this.transform;
				UnityEngine.AI.NavMeshObstacle navMeshObstacle = obj.GetComponent<UnityEngine.AI.NavMeshObstacle> ();
				navMeshObstacle.size = new Vector3 ((obstacleRegion.maximumX - obstacleRegion.minimumX) + SQUARESIZE, 0, (obstacleRegion.maximumY - obstacleRegion.minimumY) + SQUARESIZE) * SQUARESIZE;
				obj.transform.localPosition = new Vector3((obstacleRegion.maximumX + obstacleRegion.minimumX) / 2f, .1f, (obstacleRegion.maximumY + obstacleRegion.minimumY) / 2f) * SQUARESIZE;
			}
		}
	}
}
