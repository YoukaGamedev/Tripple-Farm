using UnityEngine;
using System.Collections;
// using SmartLocalization;
using UnityEngine.UI;
public class PanelBuyItem : MonoBehaviour {

	// Use this for initialization
//	dfSlicedSprite myPanel;
	TouchGame touchGame;
	string lang = "";
	void Start () {
		GameManager.getInstance ().initLocalize ();
		lang = "en";//LanguageManager.Instance.GetTextValue("GAME_TIPCONTEXT");
//		myPanel = GetComponent<dfSlicedSprite> ();
		touchGame = GameObject.Find ("gridbg").GetComponent<TouchGame> ();

		initView ();
	}

	void OnEnable(){


	}
	Text lbName,lbCost,lbbuyTitle,lbDetail;
	void initView(){
		lbName = transform.Find ("lbName").gameObject.GetComponent<Text>();
	
		lbCost = transform.Find("coin").Find("lbCost").gameObject.GetComponentInChildren<Text>();
		btnBuy = transform.Find ("btnMoneyBuy").gameObject;
		btnYes = transform.Find ("btnYes").gameObject;
		btnNo = transform.Find ("btnNo").gameObject;
		lbbuyTitle = transform.Find ("lbbuyTitle").GetComponentInChildren<Text> ();
		if(btnBuy)btnBuy.GetComponentInChildren<Text>().text = "Buy Coin";//LanguageManager.Instance.GetTextValue("GAME_BUYCOIN");
		btnYes.GetComponentInChildren<Text>().text = "Yes";//LanguageManager.Instance.GetTextValue("GAME_YES");
		btnNo.GetComponentInChildren<Text>().text = "No";//LanguageManager.Instance.GetTextValue("GAME_NO");
		lbbuyTitle.text = "Title";//LanguageManager.Instance.GetTextValue("STORE_TITLE");
		lbDetail = transform.Find("lbDetail").GetComponent<Text>();

	}
	GameObject btnBuy,btnYes,btnNo;
	int allmatchcost = 200,bombcost = 125,shovecost = 250;

	public void refreshInfo(string itemName){
		int tcost = 0;
		initView ();
		switch (itemName) {
		case "allfit":
			lbName.text = "All Match";//LanguageManager.Instance.GetTextValue("ITEM_ALLMATCH");
			tcost = allmatchcost;
			break;
		case "bomb":
			lbName.text = "Bomb";//LanguageManager.Instance.GetTextValue("ITEM_BOMB");
			tcost = bombcost;
			break;
		case "shove":
			lbName.text = "Shove";//LanguageManager.Instance.GetTextValue("ITEM_SHOVE");
			tcost = shovecost;
			break;
		}
		if (GameData.getInstance ().cCoin >= tcost) {
			btnBuy.SetActive (false);// = false;	
			btnYes.SetActive(true);// = true;
		} else {
			//not enough coin
			btnBuy.SetActive(true);// = true;		
			btnYes.SetActive(false);// = false;
		}
		lbCost.text = tcost.ToString ();
		refreshDetail(itemName);
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	public void OnClick( GameObject g )
	{
		

		if (GameData.getInstance ().isWin || GameData.getInstance ().isFail)
						return;

		GameManager.getInstance().playSfx("select");
		// Add event handler code here
		switch (g.name) {
		case "btnYes":

			switch (GameData.getInstance ().cBuyItem) {
			case "allfit":
				GameData.getInstance ().nAllFit++;
				PlayerPrefs.SetInt ("nAllFit", 1);
				GameData.getInstance ().cCoin -= allmatchcost;
				break;
			case "bomb":
				GameData.getInstance ().nBomb++;
				PlayerPrefs.SetInt ("nBomb", 1);
				GameData.getInstance ().cCoin -= bombcost;
				break;
			case "shove":
				GameData.getInstance ().nShove++;
				PlayerPrefs.SetInt ("nShove", 1);
				GameData.getInstance ().cCoin -= shovecost;
				break;
			
			}
	
			touchGame.itemBought (GameData.getInstance ().cBuyItem);
			GameData.getInstance ().cBuyItem = "";
			gameObject.SetActive (false);
			GameData.getInstance().isLock = 0;
			break;
		case "btnNo":
			
			GameData.getInstance().cBuyItem = "";
			gameObject.SetActive (false);
			GameData.getInstance().isLock = 0;
			break;
		case "btnMoneyBuy":
			GameData.getInstance().main.buttonHandler(g);
			break;
		}

	}

	void refreshDetail(string itemname){
		switch (itemname) {
		case "allfit":
			if(lang == "TIP_CN"){
				lbDetail.text = "可以搭配任何对象组合。\n如果没有可以合成的对象，\n则种植一棵1级植物。";
			}else{
				lbDetail.text = "Can be combined with any item.\n If nothing can be combined,\nput down a level 1 plant.";
			}
			break;
		case "bomb":
			if(lang == "TIP_CN"){
				lbDetail.text = "移除任何物体。如果是一个动物，\n则把动物变成小坟墓。";
			}else{
				lbDetail.text = "Remove any object. \nIf it was an animal,\nturn it to be a tomb.";
			}
			break;
		case "shove":
			if(lang == "TIP_CN"){
				lbDetail.text = "挖掉所选物体，并把它作为当前物件，\n可被下次使用。";
			}else{
				lbDetail.text = "Remove the object selected,\n then pick it up as current object\n and can be used next time.";
			}
			break;
		}
	}

}
