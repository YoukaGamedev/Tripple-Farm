using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class GameData  {

	// Use this for initialization

	public int nLink = 0;
	public int levelPassed = 0;
	public int cLevel = 0;
	public long cScore = 0;
	public long cCoin = 0;
	public long bestScore = 0;
	public int isSoundOn = 0;
	public int isSfxOn = 0;
	public static bool isTrial;
	public static string lastWindow = "";
	public static bool isInGame = false;
	public static bool isAds = true;
	public static int back2main = 0;

	public long gameScore;//save to leaderoard
	public long gameStep,itemUsed;
	public long nj1, nj2, nj3, nj4, nj5, nj6, nj7, nj8, nj9, nj10;// nj11, nj12;
	public long nj200, nj201, nj202;

	public int tipRemain = 1;

	public MainScript main;
	public GameObject maing;
	public static int totalLevel = 20;


	//control
	public int controlType = 1;


	//game
	public int nAllFit = 0;
	public int nBomb = 0;
	public int nShove = 0;
	public string cBuyItem = "";
	public GameObject[] njlist;

	public static int mapType = 2;

	public static bool isTutorial = false;

	public int bestJew = 4;

	void Start () {


	}
	
	// Update is called once per frame
	void Update () {

	}

	public static GameData instance;
	public static GameData getInstance(){
		if (instance == null) {
			instance = new GameData();
//			PlayerPrefs.DeleteAll ();
		}
		return instance;
	}

	public bool isWin = false;
	public bool isFail = false;
	public int isLock = 0;
	public bool canMove =true;
	public string tickStartTime = "0";
	public List<int>lvStar = new List<int>(260);

	public bool cLvShowedTip = false;


	public void resetData(){

		isLock = 0;

		isWin = false;
		isFail = false;
//		levelPassed = PlayerPrefs.GetInt ("levelPass", 0);
//		Debug.Log ("levelpassed=" + levelPassed);
		tipRemain = PlayerPrefs.GetInt ("tipRemain", 1);
		tickStartTime = PlayerPrefs.GetString ("tipStart", "0");

		cBuyItem = "";

		cLvShowedTip = false;


		//game
		bestJew = PlayerPrefs.GetInt("bestjew",4);

		mapType = PlayerPrefs.GetInt("mapType",2);

		nj1 = long.Parse(PlayerPrefs.GetString ("nj1", "0"));
		nj2 = long.Parse(PlayerPrefs.GetString ("nj2", "0"));
		nj3 = long.Parse(PlayerPrefs.GetString ("nj3", "0"));
		nj4 = long.Parse(PlayerPrefs.GetString ("nj4", "0"));
		nj5 = long.Parse(PlayerPrefs.GetString ("nj5", "0"));
		nj6 = long.Parse(PlayerPrefs.GetString ("nj6", "0"));
		nj7 = long.Parse(PlayerPrefs.GetString ("nj7", "0"));
		nj8 = long.Parse(PlayerPrefs.GetString ("nj8", "0"));
		nj9 = long.Parse(PlayerPrefs.GetString ("nj9", "0"));
		nj10 = long.Parse(PlayerPrefs.GetString ("nj10", "0"));
//		nj11 = long.Parse(PlayerPrefs.GetString ("nj11", "0"));
//		nj12 = long.Parse(PlayerPrefs.GetString ("nj12", "0"));

		nj200 = long.Parse(PlayerPrefs.GetString ("nj200", "0"));
		nj201 = long.Parse(PlayerPrefs.GetString ("nj201", "0"));
		nj202 = long.Parse(PlayerPrefs.GetString ("nj202", "0"));
	
		gameStep = long.Parse(PlayerPrefs.GetString ("gameStep", "0"));
		itemUsed = long.Parse(PlayerPrefs.GetString ("itemUsed", "0"));


	}


	//-------------------------------variables------------------------

	public void addJewNo(int type){
		if (isTutorial)
						return;
		switch (type) {
		case 1:
			nj1++;
			PlayerPrefs.SetString ("nj"+type,nj1.ToString());
		
			break;
		case 2:
			nj2++;
			PlayerPrefs.SetString ("nj"+type,nj2.ToString());
			break;
		case 3:
			nj3++;
			PlayerPrefs.SetString ("nj"+type,nj3.ToString());
			break;
		case 4:
			nj4++;
			PlayerPrefs.SetString ("nj"+type,nj4.ToString());
			break;
		case 5:
			nj5++;
			PlayerPrefs.SetString ("nj"+type,nj5.ToString());
			break;
		case 6:
			nj6++;
			PlayerPrefs.SetString ("nj"+type,nj6.ToString());
			break;
		case 7:
			nj7++;
			PlayerPrefs.SetString ("nj"+type,nj7.ToString());
			break;
		case 8:
			nj8++;
			PlayerPrefs.SetString ("nj"+type,nj8.ToString());
			break;
		case 9:
			nj9++;
			PlayerPrefs.SetString ("nj"+type,nj9.ToString());
			break;
		case 10:
			nj10++;
			PlayerPrefs.SetString ("nj"+type,nj10.ToString());
			break;
//		case 11:
//			nj11++;
//			PlayerPrefs.SetString ("nj"+type,nj11.ToString());
//			break;
//		case 12:
//			nj12++;
//			PlayerPrefs.SetString ("nj"+type,nj12.ToString());
//			break;
		case 200:
			nj200++;
			PlayerPrefs.SetString ("nj"+type,nj200.ToString());
			break;
		case 201:
			nj201++;
			PlayerPrefs.SetString ("nj"+type,nj201.ToString());
			break;
		case 202:
			nj202++;
			PlayerPrefs.SetString ("nj"+type,nj202.ToString());
			break;
		}

		if (type >= bestJew && type <= 12) {
			bestJew = type;
			PlayerPrefs.SetInt("bestjew",bestJew);
		}
	}

	public void addKill(int type,int num){
		long tnum = long.Parse(PlayerPrefs.GetString ("monsterkilled_"+type+"_"+mapType,"0"));
		switch (type) {
		case 1001:
			PlayerPrefs.SetString ("monsterkilled_"+type+"_"+mapType,(tnum+num).ToString());
			break;
		case 1002:
			break;
		}
	}


	public void addStep(){
		gameStep++;
		PlayerPrefs.SetString("gameStep",gameStep.ToString());


	}
	public void addItemUse(){

		itemUsed++;
		PlayerPrefs.SetString("itemUsed",itemUsed.ToString());


	}
	public void clearGame(){


		for (int i = 1; i<= TouchGame.maxN; i++) {
			PlayerPrefs.SetString("nj"+i,"0");
		}
		PlayerPrefs.DeleteKey("nj200");
		PlayerPrefs.DeleteKey("nj201");
		PlayerPrefs.DeleteKey("nj202");

		PlayerPrefs.DeleteKey ("gameStep");
		PlayerPrefs.DeleteKey ("itemUsed");
		PlayerPrefs.DeleteKey ("score");

		string tmap = "";
		PlayerPrefs.DeleteKey ("jewMap");
		PlayerPrefs.DeleteKey ("energy");
		Debug.Log("clearing...");

		PlayerPrefs.DeleteKey ("cpreview");
		PlayerPrefs.DeleteKey ("cjew");
		PlayerPrefs.DeleteKey ("ready1");
		PlayerPrefs.DeleteKey ("ready2");
	
		PlayerPrefs.Save ();
	}



}
