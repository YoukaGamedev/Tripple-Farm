using UnityEngine;
using System.Collections;
//using MadLevelManager;
public class LevelGame : MonoBehaviour {
	
	// Use this for initialization

	void Start () {

	}

	string cLvName = "";
//	public void fadeIn(MadLevelIcon icon){
//		GameManager.getInstance().playSfx("click");
//		bool islock = icon.transform.FindChild("lock").GetComponent<MadSprite>().visible;
////		print (icon.name + " "+islock);
//		cLvName = icon.name;
//		if (islock) {
//			return;	
//		}
//						
////		fadeInTween.Play ();
//		madLevelRoot.GetComponentInChildren<MadPanel> ().enabled = false;
//	}
	

//	public dfTweenFloat fadeInTween;
	public GameObject madLevelRoot;

	public void fadeOver(){
		GameData.getInstance ().cLevel = int.Parse(cLvName.Split ("("[0]) [1].Split(")"[0])[0])-1;
//		MadLevel.LoadLevelByName (cLvName);
	}



}
