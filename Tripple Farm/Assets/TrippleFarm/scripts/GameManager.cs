using UnityEngine;
using System.Collections;
using UnityEngine.SocialPlatforms;
using System.Collections.Generic;
// using SmartLocalization;
//using ChartboostSDK;
#if UNITY_IOS
//using Umeng;
#endif

public class GameManager{
	private string LOCATION_TOP = "isNTop";

	//private string MOGO_IOS= "d3fda26454f34403909cc5806c250f00";//"93535c6092f543e8a257ee435a69da06";
	//private string MOGO_IPAD= "77a701734189475a81bd745da48f32ba";
	#if UNITY_ANDROID
//	private AndroidJavaClass jc;
//	private AndroidJavaObject jo;
	#endif
	// Use this for initialization
	void Start () {
		
	}
	public void initSth(){
//		PlayerPrefs.DeleteAll ();
//		Chartboost.didFailToLoadInterstitial += didFailToLoadInterstitial;
//		Chartboost.didDismissInterstitial += didDismissInterstitial;
//		Chartboost.didCloseInterstitial += didCloseInterstitial;
//		Chartboost.didClickInterstitial += didClickInterstitial;
//		Chartboost.didCacheInterstitial += didCacheInterstitial;
//		Chartboost.shouldDisplayInterstitial += shouldDisplayInterstitial;
//		Chartboost.didDisplayInterstitial += didDisplayInterstitial;
//		Chartboost.didFailToLoadMoreApps += didFailToLoadMoreApps;
//		Chartboost.didDismissMoreApps += didDismissMoreApps;
//		Chartboost.didCloseMoreApps += didCloseMoreApps;
//		Chartboost.didClickMoreApps += didClickMoreApps;
//		Chartboost.didCacheMoreApps += didCacheMoreApps;
//		Chartboost.shouldDisplayMoreApps += shouldDisplayMoreApps;
//		Chartboost.didDisplayMoreApps += didDisplayMoreApps;
//		Chartboost.didFailToRecordClick += didFailToRecordClick;
//		Chartboost.didFailToLoadRewardedVideo += didFailToLoadRewardedVideo;
//		Chartboost.didDismissRewardedVideo += didDismissRewardedVideo;
//		Chartboost.didCloseRewardedVideo += didCloseRewardedVideo;
//		Chartboost.didClickRewardedVideo += didClickRewardedVideo;
//		Chartboost.didCacheRewardedVideo += didCacheRewardedVideo;
//		Chartboost.shouldDisplayRewardedVideo += shouldDisplayRewardedVideo;
//		Chartboost.didCompleteRewardedVideo += didCompleteRewardedVideo;
//		Chartboost.didDisplayRewardedVideo += didDisplayRewardedVideo;
//		Chartboost.didCacheInPlay += didCacheInPlay;
//		Chartboost.didFailToLoadInPlay += didFailToLoadInPlay;
//		Chartboost.didPauseClickForConfirmation += didPauseClickForConfirmation;
//		Chartboost.willDisplayVideo += willDisplayVideo;

		music = GameObject.Find ("music");
		initInterestitial ();
		showInterestitial ();

	
		showBanner();
		
		
		//store
		initStore();
	}
	// Update is called once per frame
	void Update () {
		
	}
	
	
	

	public GameObject getObjectByName(string objname){
		GameObject rtnObj = null;
		foreach (GameObject obj in Object.FindObjectsOfType(typeof(GameObject)))
		{
			if(obj.name == objname){
				rtnObj = obj;
			}
		}
		return rtnObj;
	}
	
	//单例
	public static GameManager instance;
	public static GameManager getInstance(){
		if(instance == null){
			instance = new GameManager();
			instance.initSth();
		}
		return instance;
	}
	
	
	
	GameObject music;
	public void playMusic(string str,bool isforce = false){

		//do not play the same music again
		if (!isforce) {
			if (bgMusic != null && musicName == str) {
				return;
			}
		}


		if (!music)
			return;


		AudioSource tmusic = null;

		AudioClip clip = (AudioClip)Resources.Load (str, typeof(AudioClip));//调用Resources方法加载AudioClip资源
		if (GameData.getInstance ().isSoundOn == 0) {
			if (bgMusic)
				bgMusic.Stop ();
			tmusic = music.GetComponent<musicScript> ().PlayAudioClip (clip,true);
			if (str.Substring (0, 2) == "bg") {
				musicName = str;
				bgMusic = tmusic;

			}
		}



	}






	List<AudioSource> currentSFX = new List<AudioSource>();
	Dictionary<string,int> sfxdic = new Dictionary<string,int>();
	public AudioSource playSfx(string str){
		AudioSource sfxSound = null;

		if (!music)
			return null;
		AudioClip clip = (AudioClip)Resources.Load (str, typeof(AudioClip));//调用Resources方法加载AudioClip资源
		if (GameData.getInstance ().isSfxOn == 0) {
			sfxSound = music.GetComponent<musicScript> ().PlayAudioClip (clip);
			if (sfxSound != null) {
				if (sfxdic.ContainsKey (str) == false || sfxdic [str] != 1) {
					currentSFX.Add (sfxSound);
					sfxdic [str] = 1;
				}
			}	
		}	

		return sfxSound;


	}


	AudioSource bgMusic = new AudioSource();
	public string musicName = "";
	public void stopBGMusic(){
		if(bgMusic){
			bgMusic.Stop();
			musicName = "";
		}
	}

	public void stopAllSFX(){
		foreach(AudioSource taudio in currentSFX){
			if(taudio!=null)taudio.Stop();
		}
		currentSFX.Clear ();
		sfxdic.Clear ();
	}



	public void stopMusic(string musicName = ""){
		if (music) {
			AudioSource[] as1 = music.GetComponentsInChildren<AudioSource> ();
			foreach (AudioSource tas in as1) {
				if(musicName == ""){
					tas.Stop ();
					break;
				}else{
					if(tas && tas.clip){
						string clipname = (tas.clip.name);
						if(clipname == musicName){
							tas.Stop();


							musicName = "";
							if(sfxdic.ContainsKey(clipname)){
								sfxdic[clipname] = 0;
							}
							break;
						}
					}
				}
			}
		}
	}
	
	//music
	public void toggleSound(){
		GameObject music = GameObject.Find("music") as GameObject;
		//		AudioListener alistener = music.GetComponentInChildren<AudioListener>();
		//		
		//		 
		int soundState  = GameData.getInstance().isSoundOn;
		
		
		
		
	}
	
	
	
	
	public void submitGameCenter(){
		if(!isAuthored) {
			//Debug.Log("authenticating...");
			//initGameCenter();
		}else{
			//			Debug.Log("submitting score...");
			//			int totalScore = getAllScore();
			long bestScore = GameData.getInstance().bestScore;			
			ReportScore(Const.LEADER_BOARD_ID,bestScore);

			Debug.Log("best scoree"+bestScore);
			//a
		}
		
	}
	
	public static bool inited;
	public void init(){
		//get data
		if (inited)
			return;
		
		//		GameManager.getInstance().playMusic("bgmusic");
		int allScore = 0;
		for(int i = 0;i<GameData.totalLevel;i++){
			int tScore = PlayerPrefs.GetInt("levelScore_"+i.ToString(),0);
			allScore += tScore;
			//save star state to gameobject
			int tStar = PlayerPrefs.GetInt("levelStar_"+i.ToString(),0);
			GameData.getInstance().lvStar.Add(tStar);
		}
		Debug.Log("bestScore is:"+allScore);
		GameData.getInstance ().levelPassed = PlayerPrefs.GetInt("levelPassed",0);
		Debug.Log ("current passed level = " + GameData.getInstance ().levelPassed);
		
		//for continue,set default to lastest level
		GameData.getInstance ().cLevel = GameData.getInstance ().levelPassed;
		
		
		//		for (int i = 0; i<=GameData.getInstance().levelPassed; i++) {
		//			MadLevelProfile.SetCompleted ("Level "+(i), true);
		//		}
		GameData.getInstance().bestScore = allScore;
		GameData.getInstance().isSoundOn = (int)PlayerPrefs.GetInt("sound",0);
		GameData.getInstance().isSfxOn = (int)PlayerPrefs.GetInt("sfx",0);
		GameData.getInstance ().tipRemain = (int)PlayerPrefs.GetInt ("tipRemain", 0);
		GameData.getInstance ().bestScore = long.Parse(PlayerPrefs.GetString ("bestScore", "0"));
		GameData.getInstance ().cScore = long.Parse(PlayerPrefs.GetString ("score", "0"));
		if (GameData.getInstance ().cScore >= GameData.getInstance ().bestScore) {
			GameData.getInstance().bestScore = GameData.getInstance().cScore;		
		}
		//		Debug.Log("soundstate:"+GameData.getInstance().isSoundOn+"sfxstate:"+GameData.getInstance().isSfxOn);
		GameData.isAds = PlayerPrefs.GetInt ("isAds", 0) == 0 ? true : false;
		
		GameData.getInstance().controlType = PlayerPrefs.GetInt ("controlType", 1);
		
		initGameCenter();
		
		
		initLocalize ();
		
		
		inited = true;
		
	}
	
	public string fontName;
	public void initLocalize(){
		//int localize
//		string systemLanguage = Application.systemLanguage.ToString();
//		//		Debug.Log (systemLanguage);
//		string fulllanguage = "Chinese_zh-CN_zh-TW_zh_Tr_zh_Hans";
//		if (fulllanguage.IndexOf (systemLanguage) != -1) {
//			systemLanguage = "zh-CN";
//		} else {
//			systemLanguage = "en";		
//		}
//		//		LanguageManager.Instance.defaultLanguage =("en");
//		systemLanguage = "en";
//
//		//Check if a language is supported(string = "en" "sv" "es" etc.)
//		bool hasCLanguage = LanguageManager.Instance.IsLanguageSupported(systemLanguage);
//		//Change a language(string = "en" "sv" "es" etc., Make sure the language is supported)
//		if (!hasCLanguage) {
//			LanguageManager.Instance.ChangeLanguage ("en");
//		} else {
//			LanguageManager.Instance.ChangeLanguage (systemLanguage);		
//		}
//		fontName = systemLanguage;
		
	}
	public bool noToggleSound = false;
	//	public void setToggleState(){
	//		//this section will trigger the click itself.So force not play the sound.(if notogglesound is true)
	//		noToggleSound = true;
	//		GameObject checkMusicG = GameObject.Find ("toggleMusic");
	//		if (checkMusicG) {
	//			tk2dUIToggleButton checkMusic =  checkMusicG.GetComponent<tk2dUIToggleButton>();
	//			
	//			
	//			
	//			if(GameData.getInstance().isSoundOn == 0){//music is on
	//				checkMusic.IsOn = true;
	//			}else{
	//				checkMusic.IsOn = false;
	//			}
	//			tk2dUIToggleButton toggleSfx =  GameObject.Find("toggleSFX").gameObject.GetComponent<tk2dUIToggleButton>();
	//			if(GameData.getInstance().isSfxOn == 0){//sfx is on
	//				toggleSfx.IsOn = true;
	//			}else{
	//				toggleSfx.IsOn = false;
	//			}
	//			noToggleSound = false;
	//			
	//			GameObject.Find("toggleMusic").GetComponent<ToggleButtonClick>().refreshCheck();
	//			GameObject.Find("toggleSFX").GetComponent<ToggleButtonClick>().refreshCheck();
	//		}
	//	}
	
	
	//=================================GameCenter======================================
	public void initGameCenter(){
		Social.localUser.Authenticate(HandleAuthenticated);
	}
	
	
	private bool isAuthored = false;
	private void HandleAuthenticated(bool success)
	{
		//        Debug.Log("*** HandleAuthenticated: success = " + success);
		if (success) {
			Social.localUser.LoadFriends(HandleFriendsLoaded);
			Social.LoadAchievements(HandleAchievementsLoaded);
			Social.LoadAchievementDescriptions(HandleAchievementDescriptionsLoaded);
			
			
			isAuthored = true;
			//登录成功就提交分数
			submitGameCenter();
			
		}
		
		
		
	}
	
	private void HandleFriendsLoaded(bool success)
	{
		//        Debug.Log("*** HandleFriendsLoaded: success = " + success);
		foreach (IUserProfile friend in Social.localUser.friends) {
			//            Debug.Log("*   friend = " + friend.ToString());
		}
	}
	
	private void HandleAchievementsLoaded(IAchievement[] achievements)
	{
		//        Debug.Log("*** HandleAchievementsLoaded");
		foreach (IAchievement achievement in achievements) {
			//            Debug.Log("*   achievement = " + achievement.ToString());
		}
	}
	
	private void HandleAchievementDescriptionsLoaded(IAchievementDescription[] achievementDescriptions)
	{
		//        Debug.Log("*** HandleAchievementDescriptionsLoaded");
		foreach (IAchievementDescription achievementDescription in achievementDescriptions) {
			//            Debug.Log("*   achievementDescription = " + achievementDescription.ToString());
		}
	}
	
	// achievements
	
	public void ReportProgress(string achievementId, double progress)
	{
		if (Social.localUser.authenticated) {
			Social.ReportProgress(achievementId, progress, HandleProgressReported);
		}
	}
	
	private void HandleProgressReported(bool success)
	{
		//        Debug.Log("*** HandleProgressReported: success = " + success);
	}
	
	public void ShowAchievements()
	{
		if (Social.localUser.authenticated) {
			Social.ShowAchievementsUI();
		}
	}
	
	// leaderboard
	
	public void ReportScore(string leaderboardId, long score)
	{
#if UNITY_IOS
        Debug.Log("submitting score to GC...");
		if (Social.localUser.authenticated) {
			Social.ReportScore(score, leaderboardId, HandleScoreReported);
		}
#endif
	}
	
	public void HandleScoreReported(bool success)
	{
		//        Debug.Log("*** HandleScoreReported: success = " + success);
	}
	
	public void ShowLeaderboard()
	{
		Debug.Log("showLeaderboard");
		if (Social.localUser.authenticated) {
			Social.ShowLeaderboardUI();
		}
	}
	
	
	//=============================================GameCenter=========================
	
	public void buyFullVersion(){
//		UnityPluginForWindowsPhone.Class1.BuyFullVersion(Const.wp8ID);
	}
	
	int isVis  = 1;
	public void setBannerVisible(bool isVisible){
#if UNITY_ANDROID
//		try{
//			if(isVisible){
//				jo.Call("setMogoVisibility");
//			}else{
//				jo.Call("setMogoVisibilityGone");
//			}
//		}catch(System.Exception e){
//			
//		}
#endif
#if UNITY_IOS
	
#endif
	}
	//ads
	public void showBanner(){
		if(Application.internetReachability == NetworkReachability.NotReachable){
			return;
		}
		if (GameData.isAds) {

		}
	}
	public bool isCached = false;
	public bool showAfterCache = false;
	public void initInterestitial(){
		if (GameData.isAds) {
//			Chartboost.cacheInterstitial(CBLocation.Default);		
		}
	}
	public void showInterestitial(bool rnd = true){
		if (GameData.isAds) {
//			Chartboost.showInterstitial(CBLocation.Default);
		}
	}
	
	
	bool isInited = false;
	void onInterstitialReadyed(){

		
	}
	

	
	

	

	


	//chartboost events
//	void didFailToLoadInterstitial(CBLocation location, CBImpressionError error) {
//		Debug.Log(string.Format("didFailToLoadInterstitial: {0} at location {1}", error, location));
//	}
//	
//	void didDismissInterstitial(CBLocation location) {
//		Debug.Log("didDismissInterstitial: " + location);
//	}
//	
//	void didCloseInterstitial(CBLocation location) {
//		Debug.Log("didCloseInterstitial: " + location);
//	}
//	
//	void didClickInterstitial(CBLocation location) {
//		Debug.Log("didClickInterstitial: " + location);
//	}
//	
//	void didCacheInterstitial(CBLocation location) {
//		Debug.Log("didCacheInterstitial: " + location);
//	}
//	
//	bool shouldDisplayInterstitial(CBLocation location) {
//		Debug.Log("shouldDisplayInterstitial: " + location);
//		return true;
//	}
//	
//	void didDisplayInterstitial(CBLocation location){
//		Debug.Log("didDisplayInterstitial: " + location);
//	}
//	
//	void didFailToLoadMoreApps(CBLocation location, CBImpressionError error) {
//		Debug.Log(string.Format("didFailToLoadMoreApps: {0} at location: {1}", error, location));
//	}
//	
//	void didDismissMoreApps(CBLocation location) {
//		Debug.Log(string.Format("didDismissMoreApps at location: {0}", location));
//	}
//	
//	void didCloseMoreApps(CBLocation location) {
//		Debug.Log(string.Format("didCloseMoreApps at location: {0}", location));
//	}
//	
//	void didClickMoreApps(CBLocation location) {
//		Debug.Log(string.Format("didClickMoreApps at location: {0}", location));
//	}
//	
//	void didCacheMoreApps(CBLocation location) {
//		Debug.Log(string.Format("didCacheMoreApps at location: {0}", location));
//	}
//	
//	bool shouldDisplayMoreApps(CBLocation location) {
//		Debug.Log(string.Format("shouldDisplayMoreApps at location: {0}", location));
//		return true;
//	}
//	
//	void didDisplayMoreApps(CBLocation location){
//		Debug.Log("didDisplayMoreApps: " + location);
//	}
//	
//	void didFailToRecordClick(CBLocation location, CBImpressionError error) {
//		Debug.Log(string.Format("didFailToRecordClick: {0} at location: {1}", error, location));
//	}
//	
//	void didFailToLoadRewardedVideo(CBLocation location, CBImpressionError error) {
//		Debug.Log(string.Format("didFailToLoadRewardedVideo: {0} at location {1}", error, location));
//	}
//	
//	void didDismissRewardedVideo(CBLocation location) {
//		Debug.Log("didDismissRewardedVideo: " + location);
//	}
//	
//	void didCloseRewardedVideo(CBLocation location) {
//		Debug.Log("didCloseRewardedVideo: " + location);
//	}
//	
//	void didClickRewardedVideo(CBLocation location) {
//		Debug.Log("didClickRewardedVideo: " + location);
//	}
//	
//	void didCacheRewardedVideo(CBLocation location) {
//		Debug.Log("didCacheRewardedVideo: " + location);
//	}
//	
//	bool shouldDisplayRewardedVideo(CBLocation location) {
//		Debug.Log("shouldDisplayRewardedVideo: " + location);
//		return true;
//	}
//	
//	void didCompleteRewardedVideo(CBLocation location, int reward) {
//		Debug.Log(string.Format("didCompleteRewardedVideo: reward {0} at location {1}", reward, location));
//	}
//	
//	void didDisplayRewardedVideo(CBLocation location){
//		Debug.Log("didDisplayRewardedVideo: " + location);
//	}
//	
//	void didCacheInPlay(CBLocation location) {
//		Debug.Log("didCacheInPlay called: "+location);
//	}
//	
//	void didFailToLoadInPlay(CBLocation location, CBImpressionError error) {
//		Debug.Log(string.Format("didFailToLoadInPlay: {0} at location: {1}", error, location));
//	}
//	
//	void didPauseClickForConfirmation() {
//		Debug.Log("didPauseClickForConfirmation called");
//	}
//	
//	void willDisplayVideo(CBLocation location) {
//		Debug.Log("willDisplayVideo: " + location);
//	}





	//----------------------------------------------------
	//test purchanse(always success)
//	void testPurchanse(int index){
//		dfPanel panelBuyAlert = GameObject.Find ("panelBuyAlert").GetComponent<dfPanel> ();
//		switch (index) {
//		case 0:
//			GameData.getInstance().cCoin += 3500;
//			panelBuyAlert.IsVisible = false;
//			break;
//		case 1:
//			GameData.getInstance().cCoin += 7800;
//			panelBuyAlert.IsVisible = false;
//			break;
//		case 2:
//			GameData.getInstance().cCoin += 12000;
//			panelBuyAlert.IsVisible = false;
//			break;
//		case 3:
//			GameData.getInstance().cCoin += 18000;
//			panelBuyAlert.IsVisible = false;
//			break;
//		case 4:
//			GameData.getInstance().cCoin += 25000;
//			panelBuyAlert.IsVisible = false;
//			break;
//		case5:
//			GameData.getInstance().cCoin += 38000;
//			panelBuyAlert.IsVisible = false;
//			break;
//		case 6:
//			GameData.getInstance().cCoin += 100000;
//			panelBuyAlert.IsVisible = false;
//			break;
//		}
//		
//		
//		PlayerPrefs.SetString ("coin", GameData.getInstance ().cCoin.ToString());
//		GameObject gridbg = GameObject.Find("gridbg");
//		if (gridbg != null) {
//			gridbg.SendMessage("refreshCoin");		
//		}
//		PlayerPrefs.Save ();
//		
//		GameObject panelStore = GameObject.Find("PanelStore");
//		if(panelStore != null){
//			panelStore.GetComponent<GameStore>().refresh();
//		}
//	}




	//in app

	//in app
	public static Purchaser purchaser;
	void initStore(){
		GameObject music  =  GameObject.Find ("music");
		if(music!=null){
			purchaser =music.GetComponent<Purchaser> ();
		}


	}

	//change your own id
	public const string CONSUMABLE0 = "farmCombin0";
	public const string CONSUMABLE1 = "farmCombin1";
	public const string CONSUMABLE2 = "farmCombin2";
	public const string CONSUMABLE3 = "farmCombin3";
	public const string CONSUMABLE4 = "farmCombin4";
	public const string CONSUMABLE5 = "farmCombin5";
	public const string CONSUMABLE6 = "farmCombin6";



	//only for google store if have one.Otherwise just ignore.
	public const string publishKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA2O/9/H7jYjOsLFT/uSy3ZEk5KaNg1xx60RN7yWJaoQZ7qMeLy4hsVB3IpgMXgiYFiKELkBaUEkObiPDlCxcHnWVlhnzJBvTfeCPrYNVOOSJFZrXdotp5L0iS2NVHjnllM+HA1M0W2eSNjdYzdLmZl1bxTpXa4th+dVli9lZu7B7C2ly79i/hGTmvaClzPBNyX+Rtj7Bmo336zh2lYbRdpD5glozUq+10u91PMDPH+jqhx10eyZpiapr8dFqXl5diMiobknw9CgcjxqMTVBQHK6hS0qYKPmUDONquJn280fBs1PTeA6NMG03gb9FLESKFclcuEZtvM8ZwMMRxSLA9GwIDAQAB";

	public void buy(int index){
		//		Unibiller.initiatePurchase(items[index]);
		switch(index){
		case 0:
			purchaser.BuyConsumable ("pack0");
			break;
		case 1:
			purchaser.BuyConsumable ("pack1");
			break;
		case 2:
			purchaser.BuyConsumable ("pack2");
			break;
		case 3:
			purchaser.BuyConsumable ("pack3");
			break;
		case 4:
			purchaser.BuyConsumable ("pack4");
			break;
		case 5:
			purchaser.BuyConsumable ("pack5");
			break;
		case 6:
			purchaser.BuyConsumable ("pack6");
			break;

		}



	}

	private int selectedItemIndex;
	//private PurchasableItem[] items;

	//	private void onBillerReady(UnibillState state) {
	//		UnityEngine.Debug.Log("onBillerReady:" + state);
	//	}

	/// <summary>
	/// This will be called after a call to Unibiller.restoreTransactions().
	/// </summary>
	private void onTransactionsRestored (bool success) {
		Debug.Log("Transactions restored.");
	}

	/// <summary>
	/// This will be called when a purchase completes.
	/// </summary>
	/// 


	public void purchansedCallback(string id) {


		switch (id) {
		case "pack0":
			GameData.getInstance().cCoin += 3500;
		
			break;
		case "pack1":
			GameData.getInstance().cCoin += 7800;
		
			break;
		case "pack2":
			GameData.getInstance().cCoin += 12000;

			break;
		case "pack3":
			GameData.getInstance().cCoin += 18000;
		
			break;
		case "pack4":
			GameData.getInstance().cCoin += 25000;

			break;
		case "pack5":
			GameData.getInstance().cCoin += 38000;

			break;
		case "pack6":
			GameData.getInstance().cCoin += 100000;

			break;
		}


		PlayerPrefs.SetString ("coin", GameData.getInstance ().cCoin.ToString());
		GameObject gridbg = GameObject.Find("gridbg");
		if (gridbg != null) {
			gridbg.SendMessage("refreshCoin");		
		}
		PlayerPrefs.Save ();


//		removeAds
				PlayerPrefs.SetInt ("isAds", 1);
				GameData.isAds = false;
				GameManager.getInstance ().setBannerVisible (false);


	}
}
