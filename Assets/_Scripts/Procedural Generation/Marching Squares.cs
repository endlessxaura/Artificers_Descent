using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MarchingSquares {
	/*Public Properties*/
	public SquareGrid squareGrid;
	public InvertedSquareGrid invertedSquareGrid;
	public Mesh mapMesh;
	public Mesh invertedMapMesh;
	public Mesh wallMesh;
	public Mesh invertedWallMesh;
	public float squareSize;
	public float wallHeight;

	/*Private Properties*/
	List<Vector3> vertices;								//Used with Unity's mesh class to instantiate vertices
	List<int> triangles;								//Used with Unity's mesh class to create the mesh's trianges
	Dictionary<int,List<Triangle>> triangleDictionary;	//lists all the triangles the vertex of int value is a part of
	List<List<int>> outlineEdges;						//lists of the outlines, spanning (a, b, c, ...) over a range of vertices
	HashSet<int> checkedVertices;						//the vertices we've check for the outside edge

	/*Constants*/
	public float FLOORTILING = 10;
	public float WALLTILING = 11;

	/*Definitions*/
	public class SquareGrid {
		//This represents the mesh grid itself
		public Square[][] squares;

		public SquareGrid(bool[][] grid, float squareSize){
			//Establishing control nodes
			ControlNode[][] controlNodes = new ControlNode[grid.Length][];
			for(int x = 0; x < controlNodes.Length; x++){
				controlNodes[x] = new ControlNode[grid[x].Length];
				for(int y = 0; y < controlNodes[x].Length; y++){
					Vector3 position = new Vector3(x * squareSize, 0, y * squareSize);
					controlNodes[x][y] = new ControlNode(position, grid[x][y], squareSize);
				}
			}

			//Creating grid of squares
			squares = new Square[controlNodes.Length - 1][];
			for(int x = 0; x < squares.Length; x++){
				squares[x] = new Square[controlNodes[x].Length - 1];
				for(int y = 0; y < squares[x].Length; y++){
					squares[x][y] = new Square(controlNodes[x][y + 1], controlNodes[x + 1][y + 1], controlNodes[x][y], controlNodes[x + 1][y]);
				}
			}
		}
	}

	public class Square {
		//The square representation
		public ControlNode topLeft, topRight, bottomLeft, bottomRight;
		public Node top, left, right, bottom;
		public int squareType;

		public Square(ControlNode topLeft, ControlNode topRight, ControlNode bottomLeft, ControlNode bottomRight){
			//Setting the control nodes
			this.topLeft = topLeft;
			this.topRight = topRight;
			this.bottomLeft = bottomLeft;
			this.bottomRight = bottomRight;

			//Fetching the nodes
			top = topLeft.right;
			left = bottomLeft.above;
			right = bottomRight.above;
			bottom = bottomLeft.right;

			//Determining square type
			squareType = 0;
			if(!topLeft.active){
				squareType += 8;
			}
			if(!topRight.active){
				squareType += 4;
			}
			if(!bottomRight.active){
				squareType += 2;
			}
			if(!bottomLeft.active){
				squareType += 1;
			}
		}
	}	

	public class InvertedSquareGrid {
		//This represents the mesh grid itself
		public InvertedSquare[][] squares;

		public InvertedSquareGrid(bool[][] grid, float squareSize){
			//Establishing control nodes
			ControlNode[][] controlNodes = new ControlNode[grid.Length][];
			for(int x = 0; x < controlNodes.Length; x++){
				controlNodes[x] = new ControlNode[grid[x].Length];
				for(int y = 0; y < controlNodes[x].Length; y++){
					Vector3 position = new Vector3(x * squareSize, 0, y * squareSize);
					controlNodes[x][y] = new ControlNode(position, grid[x][y], squareSize);
				}
			}

			//Creating grid of squares
			squares = new InvertedSquare[controlNodes.Length - 1][];
			for(int x = 0; x < squares.Length; x++){
				squares[x] = new InvertedSquare[controlNodes[x].Length - 1];
				for(int y = 0; y < squares[x].Length; y++){
					squares[x][y] = new InvertedSquare(controlNodes[x][y + 1], controlNodes[x + 1][y + 1], controlNodes[x][y], controlNodes[x + 1][y]);
				}
			}
		}
	}

	public class InvertedSquare : Square {
		//The square representation inverted
		public InvertedSquare(ControlNode topLeft, ControlNode topRight, ControlNode bottomLeft, ControlNode bottomRight) : base(topLeft, topRight, bottomLeft, bottomRight) {
			//Determining square type
			squareType = 0;
			if(topLeft.active){
				squareType += 8;
			}
			if(topRight.active){
				squareType += 4;
			}
			if(bottomRight.active){
				squareType += 2;
			}
			if(bottomLeft.active){
				squareType += 1;
			}
		}
	}

	public class Node {
		//These are used to draw meshes with
		public Vector3 position;
		public int vertexIndex = -1;

		public Node(Vector3 position){
			this.position = position;
		}
	}

	public class ControlNode : Node {
		//This is the actual squares in our grid
		public bool active;
		public Node above;
		public Node right;

		public ControlNode(Vector3 position, bool active, float squareSize) : base(position) {
			this.active = active;
			above = new Node((Vector3.forward * squareSize / 2f) + position);
			right = new Node((Vector3.right * squareSize / 2f) + position);
		}
	}

	struct Triangle {
		//Represents a triangle of a mesh
		public int vertexIndexA;
		public int vertexIndexB;
		public int vertexIndexC;

		public Triangle(int A, int B, int C){
			vertexIndexA = A;
			vertexIndexB = B;
			vertexIndexC = C;
		}

		public bool Contains(int vertex){
			return vertexIndexA == vertex || vertexIndexB == vertex || vertexIndexC == vertex;
		}

		public int this[int i]{
			get {
				if (i == 0) {
					return vertexIndexA;
				}
				if (i == 1) {
					return vertexIndexB;
				}
				if (i == 2) {
					return vertexIndexC;
				}
				return -1;
			}
		}
	}

	/*Constructors*/
	public MarchingSquares(bool[][] grid, float squareSize){
		GenerateMesh (grid, squareSize);
	}

	/*Functions*/
	public void GenerateMesh(bool[][] grid, float squareSize){
		//PRE: a completed grid map and the desired square size
		//POST: generates the maps mesh

		//Setting variables
		this.squareSize = squareSize;
		wallHeight = 3 * squareSize;

		//Generating ceiling mesh
		CreateMesh(grid);

		//Creating the wall mesh
		CreateWallMesh();

		//Generating floor mesh
		CreateInvertedMesh(grid);
	}

	void CreateMesh(bool[][] grid){
		//POST: creates the map mesh

		//Generating new square grid
		squareGrid = new SquareGrid (grid, squareSize);

		//Resetting vertices and triangles
		vertices = new List<Vector3>();
		triangles = new List<int> ();
		triangleDictionary = new Dictionary<int, List<Triangle>> ();
		checkedVertices = new HashSet<int> ();
		outlineEdges = new List<List<int>> ();

		//Triangulating the squares in the grid
		for (int x = 0; x < squareGrid.squares.Length; x++) {
			for (int y = 0; y < squareGrid.squares [x].Length; y++) {
				TriangulateSquare (squareGrid.squares [x] [y]);
			}
		}

		//Creating mesh
		mapMesh = new Mesh();
		List<Vector3> mapVertices = new List<Vector3> ();
		mapVertices.AddRange (vertices);
		mapMesh.vertices = mapVertices.ToArray ();
		List<int> mapTriangles = new List<int> ();
		mapTriangles.AddRange (triangles);
		mapMesh.triangles = mapTriangles.ToArray ();
		mapMesh.RecalculateBounds ();
		mapMesh.RecalculateNormals ();

		//Texturing
		Vector2[] uvs = new Vector2[vertices.Count];
		for (int i = 0; i < vertices.Count; i++) {
			float percentX = Mathf.InverseLerp (0, squareGrid.squares.Length * squareSize, vertices [i].x) * FLOORTILING;
			float percentY = Mathf.InverseLerp (0, squareGrid.squares[0].Length * squareSize, vertices [i].z) * FLOORTILING;
			uvs [i] = new Vector2 (percentX, percentY);
		}
		mapMesh.uv = uvs;
	}

	void CreateInvertedMesh(bool[][] grid){
		//POST: creates the map mesh but inverts it and places it at wallHeight

		//Generating new square grid
		invertedSquareGrid = new InvertedSquareGrid (grid, squareSize);

		//Resetting vertices and triangles
		vertices = new List<Vector3>();
		triangles = new List<int> ();
		triangleDictionary = new Dictionary<int, List<Triangle>> ();
		checkedVertices = new HashSet<int> ();
		outlineEdges = new List<List<int>> ();

		//Triangulating the squares in the grid
		for (int x = 0; x < invertedSquareGrid.squares.Length; x++) {
			for (int y = 0; y < invertedSquareGrid.squares [x].Length; y++) {
				TriangulateSquare (invertedSquareGrid.squares [x] [y]);
			}
		}

		//Creating mesh
		invertedMapMesh = new Mesh();
		List<Vector3> mapVertices = new List<Vector3> ();
		mapVertices.AddRange (vertices);
		invertedMapMesh.vertices = mapVertices.ToArray ();
		List<int> mapTriangles = new List<int> ();
		mapTriangles.AddRange (triangles);
		invertedMapMesh.triangles = mapTriangles.ToArray ();
		invertedMapMesh.RecalculateBounds ();
		invertedMapMesh.RecalculateNormals ();

		//Texturing
		Vector2[] uvs = new Vector2[vertices.Count];
		for (int i = 0; i < vertices.Count; i++) {
			float percentX = Mathf.InverseLerp (0, squareGrid.squares.Length * squareSize, vertices [i].x) * FLOORTILING;
			float percentY = Mathf.InverseLerp (0, squareGrid.squares[0].Length * squareSize, vertices [i].z) * FLOORTILING;
			uvs [i] = new Vector2 (percentX, percentY);
		}
		invertedMapMesh.uv = uvs;
	}

	void TriangulateSquare(Square square){
		//PRE: the square's type must be such that 0 <= squareType <= 15
		//POST: creates triangles representing the square's configuration
		//NOTE: these triangles are configured in a specific way such that Unity can use the information for mesh construction
		//		DO NOT CHANGE THE CONFIGURATION!
		switch (square.squareType) {
		case 0:
			break;

		//1 point cases
		case 1:
			MeshFromPoints (square.left, square.bottom, square.bottomLeft);
			break;
		case 2:
			MeshFromPoints (square.bottomRight, square.bottom, square.right);
			break;
		case 4:
			MeshFromPoints (square.topRight, square.right, square.top);
			break;
		case 8:
			MeshFromPoints (square.topLeft, square.top, square.left);
			break;

		//2 point cases
		case 3:
			MeshFromPoints (square.right, square.bottomRight, square.bottomLeft, square.left);
			break;		
		case 6:
			MeshFromPoints (square.top, square.topRight, square.bottomRight, square.bottom);
			break;	
		case 9:
			MeshFromPoints (square.topLeft, square.top, square.bottom, square.bottomLeft);
			break;	
		case 12:
			MeshFromPoints (square.topLeft, square.topRight, square.right, square.left);
			break;
		case 5:
			MeshFromPoints (square.top, square.topRight, square.right, square.bottom, square.bottomLeft, square.left);
			break;
		case 10:
			MeshFromPoints (square.topLeft, square.top, square.right, square.bottomRight, square.bottom, square.left);
			break;

		//3 point cases
		case 7:
			MeshFromPoints (square.top, square.topRight, square.bottomRight, square.bottomLeft, square.left);
			break;
		case 11:
			MeshFromPoints (square.topLeft, square.top, square.right, square.bottomRight, square.bottomLeft);
			break;
		case 13:
			MeshFromPoints (square.topLeft, square.topRight, square.right, square.bottom, square.bottomLeft);
			break;
		case 14:
			MeshFromPoints (square.topLeft, square.topRight, square.bottomRight, square.bottom, square.left);
			break;

		//4 point case
		case 15:
			MeshFromPoints (square.topLeft, square.topRight, square.bottomRight, square.bottomLeft);
			break;
		}
	}

	void MeshFromPoints(params Node[] points){
		//PRE: a varying number of nodes greater than 2
		//POST: generates a mesh from a number of points

		//Assigning vertex indeces
		AssignVertices(points);

		//Creating triangles radiation from 0 to each of the other points
		if (points.Length >= 3) {
			CreateTriangle (points [0], points [1], points [2]);
		}
		if (points.Length >= 4) {
			CreateTriangle (points [0], points [2], points [3]);
		}
		if (points.Length >= 5) {
			CreateTriangle (points [0], points [3], points [4]);
		}
		if (points.Length >= 6) {
			CreateTriangle (points [0], points [4], points [5]);
		}
		//NOTE: doesn't go beyond 6!
	}
		
	void AssignVertices(params Node[] points){
		//POST: assigns each node a vertex index and adds it to the vertices list

		//For each point...
		for (int i = 0; i < points.Length; i++) {

			//Adding vertex to vertices list, assigning it the proper index
			if (points [i].vertexIndex == -1) {
				points [i].vertexIndex = vertices.Count;
				vertices.Add (points [i].position);
			}
		}
	}

	void CreateTriangle(Node A, Node B, Node C){
		//POST: creates a triangle out of the three nodes and adds it to the triangles list
		triangles.Add (A.vertexIndex);
		triangles.Add (B.vertexIndex);
		triangles.Add (C.vertexIndex);

		//Adding triangle to our dictionary
		Triangle triangle = new Triangle (A.vertexIndex, B.vertexIndex, C.vertexIndex);
		AddTriangleToDictionary (triangle);
	}

	void CreateWallMesh(){
		//POST: creates the wall mesh and the inverted wall mesh

		//Calculating the outline
		CalculateMeshOutlines ();

		//Temporary variables
		List<Vector3> ceilingVertices = new List<Vector3>();
		ceilingVertices.AddRange (vertices);
		List<Vector3> wallVertices = new List<Vector3> ();
		List<int> wallTriangles = new List<int> ();
		List<int> invertedWallTriangles = new List<int> ();
		wallMesh = new Mesh ();
		invertedWallMesh = new Mesh ();

		//Generating vertices and triangles for walls
		foreach (List<int> outline in outlineEdges) {
			for (int i = 0; i < outline.Count - 1; i++) {
				int startIndex = wallVertices.Count;

				//Building wall sections
				wallVertices.Add(ceilingVertices[outline[i]]); //left
				wallVertices.Add(ceilingVertices[outline[i+1]]); //right
				wallVertices.Add(ceilingVertices[outline[i]] + Vector3.up * wallHeight); //bottom left
				wallVertices.Add(ceilingVertices[outline[i+1]] + Vector3.up * wallHeight); //bottom right

				//Adding wall triangles (SPECIFIC, DO NOT TOUCH)

				//Triangle 1
				wallTriangles.Add (startIndex);
				wallTriangles.Add (startIndex + 2);
				wallTriangles.Add (startIndex + 3);

				//Triangle 2
				wallTriangles.Add (startIndex + 3);
				wallTriangles.Add (startIndex + 1);
				wallTriangles.Add (startIndex);

				//Triangle 1 inverted
				invertedWallTriangles.Add (startIndex + 3);
				invertedWallTriangles.Add (startIndex + 2);
				invertedWallTriangles.Add (startIndex);

				//Triangle 2 inverted
				invertedWallTriangles.Add (startIndex);
				invertedWallTriangles.Add (startIndex + 1);
				invertedWallTriangles.Add (startIndex + 3);
			}
		}

		//Adding the wall mesh
		wallMesh.vertices = wallVertices.ToArray ();
		wallMesh.triangles = wallTriangles.ToArray ();
		wallMesh.RecalculateBounds ();
		wallMesh.RecalculateNormals ();

		//Texturing
		Vector2[] uvs = new Vector2[wallVertices.Count];
		for (int i = 0; i < wallVertices.Count; i++) {
			//Checking the x value
			float x = wallMesh.vertices [i].x;

			//If we get a straight line, extend into the z
			if (i + 1 < wallMesh.vertices.Length && x == wallMesh.vertices [i + 1].x && i > 1 && wallMesh.vertices [i - 1].x == x) {
				float percentZ = Mathf.InverseLerp (0, squareGrid.squares.Length * squareSize, wallVertices [i].z) * WALLTILING;
				float percentY = Mathf.InverseLerp (0, squareGrid.squares[0].Length * squareSize, wallVertices [i].y) * WALLTILING;
				uvs [i] = new Vector2 (percentZ, percentY);
			} 

			//Otherwise, proceed as normal
			else {
				float percentX = Mathf.InverseLerp (0, squareGrid.squares.Length * squareSize, wallVertices [i].x) * WALLTILING;
				float percentY = Mathf.InverseLerp (0, squareGrid.squares[0].Length * squareSize, wallVertices [i].y) * WALLTILING;
				uvs [i] = new Vector2 (percentX, percentY);
			}
		}
		wallMesh.uv = uvs;

		//Adding the inverted wall mesh
		invertedWallMesh.vertices = wallVertices.ToArray ();
		invertedWallMesh.triangles = invertedWallTriangles.ToArray ();
		invertedWallMesh.RecalculateBounds ();
		invertedWallMesh.RecalculateNormals ();

		//Texturing
		Vector2[] invertedUVs = new Vector2[wallVertices.Count];
		for (int i = 0; i < wallVertices.Count; i++) {
			//Checking the x value
			float x = invertedWallMesh.vertices [i].x;

			//If we get a straight line, extend into the z
			if (i + 1 < invertedWallMesh.vertices.Length && x == invertedWallMesh.vertices [i + 1].x && i > 1 && invertedWallMesh.vertices [i - 1].x == x) {
				float percentZ = Mathf.InverseLerp (0, squareGrid.squares.Length * squareSize, wallVertices [i].z) * WALLTILING;
				float percentY = Mathf.InverseLerp (0, squareGrid.squares[0].Length * squareSize, wallVertices [i].y) * WALLTILING;
				invertedUVs [i] = new Vector2 (percentZ, percentY);
			} 

			//Otherwise, proceed as normal
			else {
				float percentX = Mathf.InverseLerp (0, squareGrid.squares.Length * squareSize, wallVertices [i].x) * WALLTILING;
				float percentY = Mathf.InverseLerp (0, squareGrid.squares[0].Length * squareSize, wallVertices [i].y) * WALLTILING;
				invertedUVs [i] = new Vector2 (percentX, percentY);
			}
		}
		invertedWallMesh.uv = invertedUVs;
	}

	void AddTriangleToDictionary(Triangle triangle){
		//POST: adds the triangle to the dictionary, checking if it's already there

		for (int i = 0; i < 3; i++) {
			if (triangleDictionary.ContainsKey (triangle[i])) {
				triangleDictionary [triangle[i]].Add (triangle);
			} else {
				List<Triangle> triangleList = new List<Triangle> ();
				triangleList.Add (triangle);
				triangleDictionary.Add (triangle[i], triangleList);
			}
		}
	}

	void CalculateMeshOutlines(){
		//POST: finds the outline edges (either interior or exterior) and adds them to outline edges

		//Iterating through the vertices: i is the current vertex
		for (int vertex = 0; vertex < vertices.Count; vertex++) {

			//Checking if we've checked this one
			if (!checkedVertices.Contains (vertex)) {

				//Checking if it exists
				int newOutlineVertex = GetConnectedOutlineVertex (vertex);
				if (newOutlineVertex != -1) {
					
					//Adding it to checked vertices
					checkedVertices.Add(vertex);

					//Creating a list of this vertex and adding it
					List<int> newOutline = new List<int> ();
					newOutline.Add (vertex);
					outlineEdges.Add (newOutline);

					//Following the outline
					FollowOutline(newOutlineVertex, outlineEdges.Count - 1);

					//Adding the first distance to complete the circle
					newOutline.Add (vertex);
				}
			}
		}
	}

	void FollowOutline(int beginningVertex, int outlineIndex){
		//PRE: an outline should have been started from the first vertex
		//POST: follows the outine until it comes back to the first vertex and adds it to the list of outline edges
		//NOTE: DOES NOT ADD THE INITIAL VERTEX OVER AGAIN (if you need it)

		//Starting new outline at the vertex
		outlineEdges[outlineIndex].Add(beginningVertex);
		checkedVertices.Add (beginningVertex);
		int nextVertex = GetConnectedOutlineVertex (beginningVertex);

		//Continuing
		while (nextVertex != -1) {
			outlineEdges[outlineIndex].Add (nextVertex);
			checkedVertices.Add (nextVertex);
			nextVertex = GetConnectedOutlineVertex (nextVertex);
		}
	}

	int GetConnectedOutlineVertex(int vertexIndex){
		//POST: returns the vertex index that forms the outline edge or -1
		//NOTE: because of the way we composed our triangles, there are only every one of these for each vertex

		//Fetching triangles
		List<Triangle> trianglesContainingVertex = triangleDictionary [vertexIndex];

		//Iterating through the triangles
		for (int i = 0; i < trianglesContainingVertex.Count; i++) {
			Triangle triangle = trianglesContainingVertex [i];

			//Iterating through vertices
			for (int j = 0; j < 3; j++) {
				if (vertexIndex != triangle [j] && !checkedVertices.Contains(triangle[j])) {

					//Checking if it's an outline edge
					if (IsOutlineEdge (vertexIndex, triangle[j])) {

						//Returning it if it is
						return triangle [j];
					}
				}
			}
		}

		return -1;
	}

	bool IsOutlineEdge(int vertexIndexA, int vertexIndexB){
		//PRE: the two indeces must be within the triangle dictionary
		//POST: returns true if the two verteces share EXACTLY one triangle (meaning it's an outer edge

		//The count of shared triangles
		int sharedTriangles = 0;

		//Getting the list of triangles for A
		List<Triangle> trianglesContainingVertexA = triangleDictionary[vertexIndexA];

		for (int i = 0; i < trianglesContainingVertexA.Count; i++) {
			if (trianglesContainingVertexA [i].Contains (vertexIndexB)) {
				sharedTriangles++;
				if (sharedTriangles > 1) {
					break;
				}
			}
		}

		//Determining if this is an outer edge
		return sharedTriangles == 1;
	}
}
