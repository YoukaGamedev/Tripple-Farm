using UnityEngine;
using System.Collections;

public class AnimFunction : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	public void destroyMe(){
		if(name=="tempAnim")
		Destroy (gameObject);
	}
}
