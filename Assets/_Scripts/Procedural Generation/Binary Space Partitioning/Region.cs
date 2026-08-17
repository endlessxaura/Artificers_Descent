using System;
using System.Collections.Generic;
using UnityEngine;

public class Region {
	//THIS CLASS REPRESENTS A RECTANGULAR REGION, NOT A ROOM
	/*Public properties*/
	public int minimumX;
	public int maximumX;
	public int minimumY;
	public int maximumY;
	public bool connectedToMainPath;

	/*Private Properties*/

	/*Constructors*/
	public Region(){
		//POST: creates an empty region
		minimumX = 0;
		maximumX = 0;
		minimumY = 0;
		maximumY = 0;
		connectedToMainPath = false;
	}

	public Region(int minX, int maxX, int minY, int maxY){
		//POST: adds the space to the region
		minimumX = minX;
		maximumX = maxX;
		minimumY = minY;
		maximumY = maxY;
		connectedToMainPath = false;
	}

	/*Functions*/
	public int Volume(){
		//POST: returns the volume of the region
		return (maximumX - minimumX) * (maximumY - minimumY);
	}

	public Region SharedRegion(Region other){
		//POST: returns a region indicated the region shared by both of these
		//		if minimumX is greater than maximumX, then they do not share a region and that distance is the distance between them
		//NOTE: can have an area of 0 if they do not share a X or Y region
		return new Region(Mathf.Max(minimumX, other.minimumX), Mathf.Min(maximumX, other.maximumX), Mathf.Max(minimumY, other.minimumY), Mathf.Min(maximumY, other.maximumY));
	}
}