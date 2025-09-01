using UnityEngine;
using System.Collections;
// using SmartLocalization;

using UnityEngine.UI;
using DG.Tweening;
public class MainMenu : MonoBehaviour {
	
	// Use this for initialization
	void Start () {
		GameData.lastWindow = "mainMenu";
		GameManager.getInstance ().init();
		initView ();
	}
	
//	dfButton lbStart,lbContinue,lbMore,lbReview;
	GameObject gameContainer;
	public static bool showOnStart = false;
	void initView(){
		GameManager.getInstance ().setBannerVisible(false);
		
		GameManager.getInstance ().initLocalize ();
		
		
		
//		lbStart = GameObject.Find ("btnStart").GetComponent<dfButton> ();
////		lbContinue = GameObject.Find ("btnContinue").GetComponent<dfButton> ();
//		lbMore = GameObject.Find ("btnMore").GetComponent<dfButton> ();
//		lbReview = GameObject.Find ("btnReview").GetComponent<dfButton> ();
//		lbStart.Text = LanguageManager.Instance.GetTextValue("GAME_START");
//		lbContinue.Text = LanguageManager.Instance.GetTextValue("CONTINUE");
//		lbMore.Text = LanguageManager.Instance.GetTextValue("MORE_GAME");
//		lbReview.Text = LanguageManager.Instance.GetTextValue("REVIEW");
		
		
		
		string titlepic = "en";//LanguageManager.Instance.GetTextValue("MAIN_TITLE");
		//		print (titlepic + "titlepic");
//		GameObject.Find (titlepic).GetComponent<SpriteRenderer> ().enabled = true;
		
		if (GameData.getInstance ().levelPassed == 0) {
//			lbContinue.Disable();		
		}
		

		//checks
		Toggle tcheckMusic = GameObject.Find("ToggleMusic").gameObject.GetComponent<Toggle>();	
		Toggle tcheckSound = GameObject.Find("ToggleSfx").gameObject.GetComponent<Toggle>();	
		tcheckMusic.isOn = GameData.getInstance ().isSoundOn == 1 ? true : false; 
		tcheckSound.isOn = GameData.getInstance ().isSfxOn == 1 ? true : false; 
		
		
		//music
		GameManager.getInstance ().playMusic ("bgmusic");
		//sfx
//		GameManager.getInstance ().stopLoopMusic ();

		//only showonce
//		if (!showOnStart) {
//			GameManager.getInstance().showInterestitial ();
//			showOnStart = true;
//		}
	}
	
	// Update is called once per frame
	void Update () {
		
	}
	

	bool locker = false;
	public void OnClick( GameObject g )
	{
		
		if (locker)
			return;
		// Add event handler code here
		switch (g.name) {
		case "btnSetting":
			GameManager.getInstance ().playSfx ("click");
			Application.LoadLevel("Setting");
			break;
		case "btnStart":
			locker = true;
			GameManager.getInstance ().playSfx ("click");
			
			//StartCoroutine(loadScene());  
//			fadeIn.Play();
			
			break;
		case "btnContinue":
			GameManager.getInstance ().playSfx ("click");
			locker = true;
			isHitContinue = true;
//			fadeIn.Play();
			break;
		case "btnReview":
			print ("rateme");
			GameManager.getInstance ().playSfx ("click");
			if (Application.platform == RuntimePlatform.WP8Player) {
//				UnityPluginForWindowsPhone.Class1.rateAndReview ();
			} else if (Application.platform == RuntimePlatform.IPhonePlayer) {
				Application.OpenURL ("itms-apps://itunes.apple.com/WebObjects/MZStore.woa/wa/viewContentsUserReviews?id=" + Const.appid + "&onlyLatestVersion=true&pageNumber=0&sortOrdering=1&type=Purple+Software");
			} else {//andriod
				Application.OpenURL
					("http://play.google.com/store/apps/details?id=" + Const.AndroidBuddleId);
				//				https://market.android.com/details?id=com.yfz.bus"
			}
			break;
		case "btnMore":
			GameManager.getInstance ().playSfx ("click");
			if (Application.platform == RuntimePlatform.WP8Player) {
//				UnityPluginForWindowsPhone.Class1.moregame ();
				
			} else {
				#if (UNITY_IPHONE || UNITY_ANDROID)
				Application.OpenURL ("http://itunes.apple.com/WebObjects/MZSearch.woa/wa/search?submit=seeAllLockups&media=software&entity=software&term=xxx");
				//Application.OpenURL("http://www.amazon.com/s/ref=nb_sb_noss?url=search-alias%3Ddigital-text&field-keywords=a");
				//				CBBinding.showMoreApps();
				//				Application.OpenURL("https://play.google.com/store/search?a");
				#endif
			}
			break;
		case "buttonFull":
			GameManager.getInstance ().playSfx ("click");
			GameManager.getInstance ().buyFullVersion ();
			break;	
		case "btnGC":
			GameManager.getInstance ().playSfx ("click");
			GameManager.getInstance ().ShowLeaderboard ();
			break;
		case "btnGameTip":
			GameManager.getInstance ().playSfx ("click");
			Application.LoadLevel("GameTip");
			break;
		case "btnShop":
//			fadeInOnly.Play();
			StartCoroutine("delay","shop");
			break;
		case "btnQuitYes":
			Application.Quit();
			break;
		case "btnQuitNo":
//			g.transform.Parent.IsVisible = false;
			break;
		}



		Toggle tcheck = g.GetComponent<Toggle>();
		if (g.name == "ToggleMusic") {
			GameManager.getInstance().playSfx("click");
			if(tcheck.isOn){
				GameManager.getInstance().stopMusic();
				GameData.getInstance().isSoundOn = 1;

				//				print ("open music");
			}else{
				
				GameData.getInstance().isSoundOn = 0;
				GameManager.getInstance().playMusic("bgmusic",true);

			}
			PlayerPrefs.SetInt("sound",GameData.getInstance().isSoundOn);
		} else if(g.name == "ToggleSfx"){//sfx
			if(tcheck.isOn){

				GameData.getInstance().isSfxOn = 1;
			}else{
				GameData.getInstance().isSfxOn = 0;
				//on
				GameManager.getInstance().playSfx("click");
			}


			PlayerPrefs.SetInt("sfx",GameData.getInstance().isSfxOn);
		}

	}
	
	
	
	IEnumerator delay(string type){
		float delaytime = 0;
		switch (type) {
		case "shop"	:
			delaytime = 1;
			break;
		}
		yield return new WaitForSeconds (delaytime);
		switch (type) {
		case "shop":
			Application.LoadLevel("store");
			break;
		}
	}
	
	


	
	
	
	
	
	
	AsyncOperation async;  
	IEnumerator loadScene()  
	{  
		//异步读取场景。   
		async = Application.LoadLevelAsync("LevelMenu");  
		
		yield return async;  
		
	}  
	bool isHitContinue = false;
	public void loadLevelMenu(){
		fadeIn ("LevelMenu");
	}

	public GameObject mask;


	public void fadeIn(string levelname){
		//		fadeInOnly.Play ();
		mask.SetActive(true);
		mask.GetComponent<Image> ().color = new Color(0,0,0,0);
		mask.GetComponent<Image> ().DOColor (new Color (0, 0, 0, 1), 1).OnComplete(()=>loadnewlevel(levelname));
	}

	void loadnewlevel(string levelname){
		Application.LoadLevel(levelname);
	}
}
