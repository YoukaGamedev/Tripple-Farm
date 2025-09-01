using UnityEngine;
using System.Collections;
using System.Collections.Generic;
// using SmartLocalization;
//using MadLevelManager;
using UnityEngine.UI;
using DG.Tweening;
public class LevelMenu : MonoBehaviour {
	
	// Use this for initialization
	
	GameObject listItemg;
//	dfButton listItem;
	void Start () {
		


	}

	void OnEnable(){
		GameData.getInstance ().resetData();

		GameManager.getInstance ().showBanner ();
		for(int i = 0;i< 3;i++){
//			MadLevelProfile.SetLevelBoolean ("level" + i, "sp" + i, true);
		}


		initView ();
	}


	// Update is called once per frame
	void Update () {
		

	
	}
	Text lb_title,lbPage,lbTotalScore,lbTotalCoin,lbCharactorName,lbCharactorDetail;

	Text btnContinue,btnStart,btnBack;
//	public dfFont fonten,fontcn;
//	dfFont cFont;
	string lang = "";
	void initView(){
		GameManager.getInstance ().setBannerVisible(true);
		GameManager.getInstance ().initLocalize ();
		
		lang = "en";//LanguageManager.Instance.GetTextValue("GAME_TIPCONTEXT");
//		string cFontName = GameManager.getInstance ().fontName;
//		if (cFontName == "zh-CN") {
//			cFont = fontcn;		
//			
//		} else {
//			cFont = fonten;		
//		}
	
		lb_title = GameObject.Find ("lb_title").GetComponent<Text> ();
//		lbPage = GameObject.Find ("lbPage").GetComponent<dfLabel> ();
		lbTotalScore = GameObject.Find ("lbTotalScore").GetComponent<Text> ();
		lbTotalCoin = GameObject.Find ("lbTotalCoin").GetComponent<Text> ();
		btnStart = GameObject.Find ("btnStart").GetComponentInChildren<Text> ();
		btnBack = GameObject.Find ("btnBack").GetComponentInChildren<Text> ();
		lbCharactorName = GameObject.Find ("lbCharactorName").GetComponent<Text> ();
		lbCharactorDetail = GameObject.Find ("lbCharactorDetail").GetComponent<Text> ();


		initIndex ();
//		StartCoroutine ("initnow");
		setCharactorText ();

		if (lang == "TIP_CN") {
			lb_title.text = "请选择一个对手";		
			btnStart.text = "开始游戏";
			btnBack.text = "返回首页";
		} else {
			lb_title.text = "Choose An Opponent";		
			btnStart.text = "START";
			btnBack.text = "RETURN";	
		}



//		lb_title.Font = cFont;
//		lbPage.Font = cFont;
//		lbTotalScore.Font = cFont;
//		btnContinue.Font = cFont;
//		lbPage.Text = "1/3";
		lbTotalScore.text = "Best Score:" + GameData.getInstance().bestScore;
//		lb_title.Text = LanguageManager.Instance.GetTextValue ("LV_CHOOSE");
//		btnContinue.Text = LanguageManager.Instance.GetTextValue("CONTINUE");

		lbTotalCoin.text = PlayerPrefs.GetString ("coin", "0");

		GameManager.getInstance ().playMusic ("bgmusic");

//		GameManager.getInstance ().stopLoopMusic ();
	}

//	IEnumerator initnow(){
//		yield return new WaitForSeconds (.1f);
//		initIndex ();
//	}


	public void OnSelectedIndexChanged( System.Object sender, System.Int32 value )
	{
//		cIndex = value+1;
//		setCharactorText ();
	}

	public GameObject levelframe0, levelframe1, levelframe2;

	void initIndex(){
		
		GameData.mapType = PlayerPrefs.GetInt ("mapType", 2);
		cIndex = 4 - GameData.mapType;

		switchPage ();
//		GameObject.Find("menuScroller").GetComponent<dfCoverflow>().selectedIndex = GameData.mapType-1;
//		MadLevelGridLayout.instance.SwitchPage(GameData.mapType - 1,false);




	}
	int cIndex;//for ui index
	public GameObject btnLeft,btnRight;
	public void OnLeftPage(){
		
		if (cIndex <= 2) {

			cIndex += 1;
		}



		switchPage ();


	}

	public void OnRightPage(){
		
		if (cIndex > 1) {
			cIndex -= 1;
		}


		switchPage ();


	}

	bool switching = false;
	void switchPage(){
		if (!switching) {
			setCharactorText();
			levelframe0.transform.DOLocalMoveX ((cIndex-3)*330, .3f);
			levelframe1.transform.DOLocalMoveX ((cIndex-3)*330+330, .3f);
			levelframe2.transform.DOLocalMoveX ((cIndex-3)*330+660, .3f).OnComplete(()=>{switching = false;});
			btnLeft.SetActive (cIndex < 3);
			btnRight.SetActive (cIndex > 1 );
			switching = true;
		}

	}


	void setCharactorText(){

		switch(cIndex){
		case 3:
			if (lang == "TIP_CN") {
				lbCharactorName.text = "黄漠虎";
				lbCharactorDetail.text = "沙暴！嗷嗷！不吃素,嗷嗷！\n";
			}else if(lang == "en"){
				lbCharactorName.text = "Sand Tiger";
				lbCharactorDetail.text = "Sandstorm! Ow! \n No vegetarian, Ow!\n";
			}
			break;
		case 2:
			if (lang == "TIP_CN") {
				lbCharactorName.text = "无尾猴";
				lbCharactorDetail.text = "什么？农庄里木有香蕉。不开森！不开森！\n";
			}else if(lang == "en"){
				lbCharactorName.text = "Tailless Monkey";
				lbCharactorDetail.text = "What?No banana in farm?\nUnhappy! Unhappy!\n";
			}
			break;
		case 1:
			if (lang == "TIP_CN") {
				lbCharactorName.text = "雪企鹅";
				lbCharactorDetail.text = "南极的企鹅可是被人类抓光的。\n所以现在我来这里你们没意见吧。";
			}else if(lang == "en"){
				lbCharactorName.text = "Snow Penguin";
				lbCharactorDetail.text = "There used to be penguins in \nthe Antarctic.Humans caught \nall of them.";
			}
			break;
		}



	}


//	public dfTweenFloat fade2Game;
//	public dfTweenFloat fade2Main;
//	public void loadLevel( dfControl control, dfMouseEventArgs mouseEvent )
//	{
//		// Add event handler code here
//		dfButton childButton = control.gameObject.transform.FindChild("listButton").GetComponent<dfButton>();
//		if (childButton.IsEnabled == false)
//			return;
//		GameData.getInstance ().cLevel = int.Parse(control.name.Split ("_" [0]) [1]);
//		fade2Game.Play ();
//		GameManager.getInstance ().playSfx ("click");
//		
//	}
	
	
//	public void buttonHandler( dfControl control, dfMouseEventArgs mouseEvent ){
//		GameManager.getInstance ().playSfx ("click");
//		switch (control.name) {
//		case "btnContinue":
//
//			break;
//		}
//	}
	
	public GameObject mask;
	public GameObject PanelFade;
	public void continueLevel(){

		PanelFade.SetActive (true);
		PanelFade.GetComponent<Image> ().DOFade (1,.7f).OnComplete(()=>{

		int tLastLevel = GameData.getInstance ().levelPassed;
		if (tLastLevel < GameData.totalLevel) {
			GameData.getInstance ().cLevel = tLastLevel;
		} else {
			GameData.getInstance().cLevel = GameData.totalLevel-1;
		}

		GameManager.getInstance ().playSfx ("click");

//		PlayerPrefs.SetInt ("mapType", GameData.mapType);
		fadeIn ("level1");
		GameData.mapType = 4 - cIndex;

		PlayerPrefs.SetInt ("mapType" , GameData.mapType);
		});
	}
	
	public void backMain(){
//		fade2Main.Play ();
		GameManager.getInstance ().playSfx ("click");
	}
	
	public void loadGameScene(){
//		GameObject.Find ("loading").GetComponent<dfPanel> ().IsVisible = true;
		Application.LoadLevel("level"+(GameData.getInstance().cLevel+1)); 
	}
	public void loadMainScene(){
//		GameObject.Find ("loading").GetComponent<dfPanel> ().IsVisible = true;
		fadeIn("MainMenu");
	}




	public void fadeIn(string levelname){
		//		fadeInOnly.Play ();
		PanelFade.SetActive (true);
		PanelFade.GetComponent<Image> ().DOFade (1,.7f).OnComplete(()=>{loadnewlevel(levelname);});
	}

	void loadnewlevel(string levelname){
		Application.LoadLevel(levelname);
	}
	
	
}
