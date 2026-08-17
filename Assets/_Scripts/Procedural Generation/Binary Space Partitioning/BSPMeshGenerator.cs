using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BSPMeshGenerator : MonoBehaviour {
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
	[HideInInspector] public readonly int size = 93;
	[HideInInspector] public string cell;

	/*Private Properties*/
	string randomCell;
	private BinarySpacePartitioner binarySpacePartitioner;
	private MarchingSquares marchingSquares;

	/*Components*/

	/*Constants*/
	private const float SQUARESIZE = 3f;

	// Use this for initialization
	void Start () {
		//Determining random cell
		randomCell = Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString () + Random.Range (-1, 4).ToString ();
	}

	public void MakeMap(){
		//POST: makes the map as a gameobject and returns the wallHeight

		//Starting the resources
		if (cell == null || cell == "") {
			binarySpacePartitioner = new BinarySpacePartitioner(randomCell);
		} else {
			binarySpacePartitioner = new BinarySpacePartitioner (cell);
		}
		marchingSquares = new MarchingSquares (binarySpacePartitioner.grid, SQUARESIZE);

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
			List<Region> navMeshObstacleRegions = NavMeshObstacleGenerator.GenerateNavMeshObstacles(binarySpacePartitioner.grid);
			foreach (Region obstacleRegion in navMeshObstacleRegions) {
				GameObject obj = Instantiate(navMeshObstacleObject.gameObject);				
				obj.transform.parent = this.transform;
				UnityEngine.AI.NavMeshObstacle navMeshObstacle = obj.GetComponent<UnityEngine.AI.NavMeshObstacle> ();
				navMeshObstacle.size = new Vector3 ((obstacleRegion.maximumX - obstacleRegion.minimumX) + 1, 0, (obstacleRegion.maximumY - obstacleRegion.minimumY) + 1) * SQUARESIZE;
				obj.transform.localPosition = new Vector3((obstacleRegion.maximumX + obstacleRegion.minimumX) / 2f, .1f, (obstacleRegion.maximumY + obstacleRegion.minimumY) / 2f) * SQUARESIZE;
			}
		}
	}
}
