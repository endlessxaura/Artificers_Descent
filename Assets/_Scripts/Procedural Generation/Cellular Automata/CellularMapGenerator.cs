using UnityEngine;
using System.Collections;

[RequireComponent(typeof(MeshCollider))]
public class CellularMapGenerator : MonoBehaviour {
	/*Public Properties*/
	public int[,] mapMatrix;
	public CellularMeshGenerator cellularMeshGenerator;
	public ObjectSpawner obstacleSpawner;
	public EnemySpawner enemySpawner;
	public PlayerSpawner playerSpawner;
	public EndLevel levelEnder;
	public GameObject patrolPoint;
	public ObjectSpawner pickupSpawner;
	public Settings settings;

	/*Private Propertes*/
	CellularMeshGenerator[,] cellMaps;
	HilbertMapGenerator hilbertMap;
	Populator populator;

	// Use this for initialization
	void Start () {
		//Initializing the map
		hilbertMap = new HilbertMapGenerator();
		mapMatrix = new int[hilbertMap.map.Length, hilbertMap.map [0].Length];
		cellMaps = new CellularMeshGenerator[hilbertMap.map.Length, hilbertMap.map [0].Length];

		//For the individual squares...
		for (int x = 0; x < hilbertMap.map.Length; x++) {
			for (int y = 0; y < hilbertMap.map [x].Length; y++) {

				//Checking that the cell is viable
				if (!hilbertMap.map [x] [y].Equals ("")) {

					//Creating a cellular automata map
					cellMaps [x, y] = Instantiate (cellularMeshGenerator);
					cellMaps [x, y].cell = hilbertMap.map [x] [y];
					cellMaps [x, y].transform.position = new Vector3 (cellMaps [x, y].size * x, 0, cellMaps [x, y].size * y);
					cellMaps [x, y].MakeMap ();

					//Determining cell type
					if (hilbertMap.map [x] [y].Contains ("5") || hilbertMap.map [x] [y].Contains ("8")) {
						mapMatrix [x, y] = 1;
					} else if (hilbertMap.map [x] [y].Contains ("6")) {
						mapMatrix [x, y] = 3;
					} else if (hilbertMap.map [x] [y].Contains ("7")) {
						mapMatrix [x, y] = 2;
					}
				} else {
					mapMatrix [x, y] = 0;
				}
			}
		}

		//Performing population
		Populator populator = new Populator(mapMatrix);
		GameObject levelCounter = GameObject.FindGameObjectWithTag ("Level Counter");
		if (levelCounter != null) {
			LevelCounter count = levelCounter.GetComponent<LevelCounter> ();
			populator.ConstraintPropagation (settings, count.levelCount);
		} else {
			populator.ConstraintPropagation (settings, 1);
		}
		for (int x = 0; x < hilbertMap.map.Length; x++) {
			for (int y = 0; y < hilbertMap.map [x].Length; y++) {

				//Checking that the cell is viable
				if (!hilbertMap.map [x] [y].Equals ("")) {

					//Creating an obstacle map for the cell
					int[,] obstacleMap = populator.Populate(cellMaps[x,y].cellularAutomata.grid, hilbertMap.map[x][y], x, y);

					//Placing obstacles based on the obstacle map
					for (int i = 0; i < obstacleMap.GetLength (0); i++) {
						for (int j = 0; j < obstacleMap.GetLength (1); j++) {


							//If this is the start zone, placing player spawner
							if (obstacleMap[i,j] == 5 && hilbertMap.map [x] [y].Contains ("7")) {
								PlayerSpawner playerSpawn = Instantiate (playerSpawner);
								playerSpawn.transform.position = cellMaps [x, y].transform.position;
								playerSpawn.transform.position += new Vector3 (cellularMeshGenerator.SQUARESIZE * i, 0, cellularMeshGenerator.SQUARESIZE * j);
								playerSpawn.transform.position += new Vector3 (cellularMeshGenerator.SQUARESIZE * .5f, 0, cellularMeshGenerator.SQUARESIZE * .5f);
								continue;
							}

							//If this is the end zone, placing end location
							if (obstacleMap[i,j] == 6 && hilbertMap.map [x] [y].Contains ("6")) {
								EndLevel levelEnd = Instantiate (levelEnder);
								levelEnd.transform.position = cellMaps [x, y].transform.position;
								levelEnd.transform.position += new Vector3 (cellularMeshGenerator.SQUARESIZE * i, 0, cellularMeshGenerator.SQUARESIZE * j);
								levelEnd.transform.position += new Vector3 (cellularMeshGenerator.SQUARESIZE * .5f, 0, cellularMeshGenerator.SQUARESIZE * .5f);
								continue;
							}

							//Placing an enemy
							if (obstacleMap [i, j] == 2) {
								EnemySpawner enemySpawn = Instantiate (enemySpawner);
								enemySpawn.transform.position = cellMaps [x, y].transform.position;
								enemySpawn.transform.position += new Vector3 (cellularMeshGenerator.SQUARESIZE * i, 0, cellularMeshGenerator.SQUARESIZE * j);
								enemySpawn.transform.position += new Vector3 (cellularMeshGenerator.SQUARESIZE * .5f, 0, cellularMeshGenerator.SQUARESIZE * .5f);
							} 

							//Placing an obstacle
							else if (obstacleMap [i, j] == 3) {
								ObjectSpawner obstacleSpawn = Instantiate (obstacleSpawner);
								obstacleSpawn.transform.position = cellMaps [x, y].transform.position;
								obstacleSpawn.transform.position += new Vector3 (cellularMeshGenerator.SQUARESIZE * i, 0, cellularMeshGenerator.SQUARESIZE * j);
								obstacleSpawn.transform.position += new Vector3 (cellularMeshGenerator.SQUARESIZE * .5f, 0, cellularMeshGenerator.SQUARESIZE * .5f);
							}

							//Placing a patrol point
							else if (obstacleMap [i, j] == 4) {
								GameObject point = Instantiate (patrolPoint);
								point.transform.position = cellMaps [x, y].transform.position;
								point.transform.position += new Vector3 (cellularMeshGenerator.SQUARESIZE * i, 0, cellularMeshGenerator.SQUARESIZE * j);
								point.transform.position += new Vector3 (cellularMeshGenerator.SQUARESIZE * .5f, 0, cellularMeshGenerator.SQUARESIZE * .5f);
							}

							//Placing a pickup
							else if (obstacleMap [i, j] == 7) {
								ObjectSpawner pickupSpawn = Instantiate (pickupSpawner);
								pickupSpawn.transform.position = cellMaps [x, y].transform.position;
								pickupSpawn.transform.position += new Vector3 (cellularMeshGenerator.SQUARESIZE * i, 0, cellularMeshGenerator.SQUARESIZE * j);
								pickupSpawn.transform.position += new Vector3 (cellularMeshGenerator.SQUARESIZE * .5f, 0, cellularMeshGenerator.SQUARESIZE * .5f);
							}
						}
					}
				}
			}
		}

		//Spawning objects
		GameObject [] spawnedObjects = GameObject.FindGameObjectsWithTag("Spawned Object");
		foreach (GameObject spawnedObject in spawnedObjects) {
			ObjectSpawner spawner = spawnedObject.GetComponent<ObjectSpawner> ();
			spawner.ready = true;
		}
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
