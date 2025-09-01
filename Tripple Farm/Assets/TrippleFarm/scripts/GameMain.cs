using UnityEngine;
using System.Collections;
using System.Collections.Generic;

using System.Reflection;
using System;
public class GameMain : MonoBehaviour {
	
	// Use this for initialization
	void Start () {

		GameData.isInGame = true;
		GameData.getInstance ().resetData ();
		GameData.getInstance ().maing = GameObject.Find ("gameContainer");//.GetComponent<GameMain> ();
		GameData.getInstance().main = GameObject.Find ("PanelMain").GetComponent<MainScript> ();
		initData ();
		
		//		refreshView ();
		
		//		seeAnswer ();
		initView ();
		
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}
	public List<List<string>> levelData;
	
	void initData(){
		GameData.getInstance ().main.timeCount = 0;
		string tmusicName = "bgmusic";
		//		switch (Application.loadedLevelName) {
		//		case "level1":
		//			tmusicName = "bgmusic";
		//			break;
		//			break;
		//		case "level2":
		//			tmusicName = "bg_home";
		//			break;
		//		case "level3":
		//			tmusicName = "bg_home";
		//			break;
		//		case "level4":
		//			tmusicName = "bgmusic";
		//			break;
		//		case "level5":
		//			tmusicName = "bgmusic";
		//			break;
		//		case "level6":
		//			tmusicName = "bg_badstreet";
		//			break;
		//		case "level7":
		//			tmusicName = "bg_volley";
		//			break;
		//		case "level8":
		//			tmusicName = "bg_badstreet";
		//			break;
		//		case "level9":
		//			tmusicName = "bgmusic";
		//			break;
		//			
		//			
		//		}
		GameManager.getInstance().playMusic(tmusicName);
		//init controller
		string tlevelname = Application.loadedLevelName;
		string tclevel =tlevelname.Substring (5, tlevelname.Length-5);
		//just activate the class
//		Type type = Type.GetType("surviors_"+tclevel); 
//	
//		if (type != null) {
//			levelScript = Activator.CreateInstance (type) as survivors100base;
//			levelScript.init ();
//		}
		

	}
	
	GameObject finger;
	GameObject hero;

	void initView(){

	}
	


	void gameWin(){
		GameData.getInstance ().main.gameWin (true);
	}
	


}
