using UnityEngine;
using System.Collections;

public class Temporary : MonoBehaviour {
	/*Components*/
	Collider col;
	MeshRenderer mesh;
	ParticleSystem particles;
	AudioSource aud;

	public virtual void Awake(){
		//Obtaining components
		col = GetComponent<Collider> ();
		mesh = GetComponent<MeshRenderer> ();
		particles = GetComponent<ParticleSystem> ();
		aud = GetComponent<AudioSource> ();

		//Deactivating
		Deactivate();
	}

	// Use this for initialization
	void Start () {

	}

	// Update is called once per frame
	void Update () {

	}

	public virtual void Activate(){
		//POST: sets all the components of this object as active
		if (col != null) {
			col.enabled = true;
		}
		if (mesh != null) {
			mesh.enabled = true;
		}
		if (particles != null) {
			particles.Play ();
		}
		if (aud != null) {
			aud.Play ();
		}
		for (int i = 0; i < transform.childCount; i++) {
			transform.GetChild (i).gameObject.SetActive (true);
		}
	}

	public virtual void Deactivate(){
		//POST: sets all the components of this object as inactive
		if (col != null) {
			col.enabled = false;
		}
		if (mesh != null) {
			mesh.enabled = false;
		}
		if (particles != null) {
			particles.Stop ();
		}
		if (aud != null) {
			aud.Stop ();
		}
		for (int i = 0; i < transform.childCount; i++) {
			transform.GetChild (i).gameObject.SetActive (false);
		}
	}
}
