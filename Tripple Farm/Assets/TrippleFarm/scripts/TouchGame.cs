using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

// using SmartLocalization;
using DG.Tweening;
public class TouchGame : MonoBehaviour {
	

	
	
	public bool testmode = true;
	void Start () {
		initData ();
		initView ();
		StartCoroutine("test");


	}
	int n = 0;

	IEnumerator test(){
		while (testmode) {

			yield return new WaitForSeconds (.01f);

			Gesture g = new Gesture ();
			g.pickObject = gameObject;
			int tposx = (int)Random.Range (0, 500);
			int tposy = (int)Random.Range (100, 800);
			
			if (n % 2 == 0) {
				g.position = new Vector3 (tposx, tposy, 0);
			} else {
				g.position = lastTestPos;	
			}
			On_TouchStart (g);
			
			lastTestPos = g.position;
			n++;
		}
	}

	void Update(){
		if(Input.GetMouseButtonDown(0)){
			Vector2 mousePosition   = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			Collider2D hitCollider  = Physics2D.OverlapPoint(mousePosition);

//			Debug.Log("mouse pos "+mousePosition.x+" y "+mousePosition.y+" ");    


			if(hitCollider){
//				selectorSprite.transform.position.x = hitCollider.transform.position.x;
//				selectorSprite.transform.position.y = hitCollider.transform.position.y;    
//				Debug.Log("Hit "+hitCollider.transform.name+" x"+hitCollider.transform.position.x+" y "+hitCollider.transform.position.y);    

				switch(hitCollider.name){
				case "gridbg":
						Gesture g = new Gesture ();
						g.pickObject = hitCollider.gameObject;
						g.position = Input.mousePosition;
						On_TouchStart (g);
					break;
				case "ready0":
					touchReady (0);
					break;
				case "ready1":
					touchReady (1);
					break;
				case "ready2":
					touchReady (2);
					break;
				case "bomb":
					touchItems ("bomb");
					break;
				case "shove":
					touchItems ("shove");
					break;
				case "allfit":
					touchItems ("allfit");
					break;
				}

			}



		}
	}

	int glinktime = 0;
	Vector3 lastTestPos = Vector3.zero;
	
	void FixedUpdate(){
//		if (isCrazy > 0) {
//			isCrazy --;
//			if(isCrazy == 0){
//				GameObject.Find("crazytime").GetComponent<SpriteRenderer>().enabled = false;
//			}
//		}
//		if (glinktime < 100) {
//			glinktime++;
//			if(glinktime == 100){
//				glinktime = 0;
//				createGlink();
//			}
//		}
		
		
	}
	
	// At the touch beginning 
	string cBlock = "";
	GameObject cJew = null;
	
	
	public void On_TouchStart(Gesture gesture){
		// Verification that the action on the object
		if (GameData.getInstance ().isWin || GameData.getInstance ().isFail)
			return;
		if (gesture.pickObject!= null && gesture.pickObject.name == "gridbg") {
			
			if(GameData.getInstance().isLock != 0)return;
			float toffsetX = (gridwidth - .64f)/2+.64f/2;
			float toffsetY = (gridheight - .64f)/2+.64f/2;
			
			Vector3 a = Camera.main.ScreenToWorldPoint(gesture.position);
			cameraOffstY = bg.transform.position.y;
			
//			print (a.x);
			
			int xx = Mathf.FloorToInt((a.x-gridwidth*3)/gridwidth)+6;
			int yy = -1*Mathf.FloorToInt((a.y-gridheight*3f-cameraOffstY)/gridheight);

			if(xx < 0 || xx > 5 || yy < 0 || yy > 5)return;
			//tutorial restrict area
			if(GameData.isTutorial){
				bool isWrongplace = false;
				switch(tutorStep){
				case 1:
					if(xx!= 1 || yy != 5){
						return;
					}else{
						tutorStep++;
					}
					break;
				case 2:
					if(xx!= 1 || yy != 5){
						return;
					}else{
						tutorStep++;
						finger.transform.position = setPos(finger,2,5,true);
					}
					break;
				case 3:
					if(xx!= 2 || yy != 5){
						return;
					}else{
						tutorStep++;

					}
					break;
				case 4:
					if(xx!= 2 || yy != 5){
						return;
					}else{
						tutorStep++;
						finger.transform.position = setPos(finger,5,0,true);
					}
					break;
				case 5:
					if(xx!= 5 || yy != 0){
						return;
					}else{
						tutorStep++;
					}
					break;
				case 6:
					if(xx!= 5 || yy != 0){
						return;
					}else{
						tutorStep++;
					}
					break;
				case 7:
					if(xx!= 5 || yy != 0){
						return;
					}else{
						tutorStep++;
					}
					break;
				case 8:
					if(xx!= 5 || yy != 0){
						return;
					}else{
						tutorStep++;
						finger.transform.position = setPos(finger,115,0,true);
					}
					break;
				case 9:
					tutorStep++;
					GameData.isTutorial = false;
					Application.LoadLevel(Application.loadedLevelName);
					return;
					break;
				
				default:
					return;
					break;
				}
				setTutorText();
			}

			//			print (xx+"  "+yy);
			//			print (mapData[xx][yy]+"dada");
			if(mapData[xx][yy] != 0){
				//if is tresure
				if(mapData[xx][yy] == 202){
					GameObject tTresure = GameObject.Find("jew_"+xx+"_"+yy) as GameObject;
					tTresure.GetComponent<Animator>().SetTrigger("open");
					Destroy(tTresure,.2f);
					mapData[xx][yy] = 0;
					removeCGrid(xx,yy);
					refreshEage();
					showScore("+200",moneyC.transform.position,2);
					GameData.getInstance().cCoin+=100;
					PlayerPrefs.SetString ("coin", GameData.getInstance().cCoin.ToString());
					lb_coin.text = GameData.getInstance ().cCoin.ToString ();

					GameManager.getInstance().playSfx("getcoin");
				}
				
				
				//already exist
				if(cJewNo == 102 || cJewNo == 103){
					//if is bomb ,can put new
					
					Vector3 jpos = new Vector3((xx-6)*gridwidth+gridwidth*3,-gridheight*yy+gridheight*3+cameraOffstY,0);
					
					//put a new jewley on it(if not put remove it)
					if(cJew == null){
						GameObject tJewrey = Resources.Load ("j" + cJewNo + "_" + GameData.mapType) as GameObject;
						cJew = Instantiate(tJewrey,jpos,Quaternion.identity) as GameObject;
						cJew.transform.parent = container.transform;
						cJew.GetComponent<Jew>().setZoom(true);
						
						selected.transform.position = jpos;
						selected.transform.Translate(toffsetX ,toffsetY,0);  
					}else{
						
						//if bomb,destory current block item
						GameObject tJew2Bomb = GameObject.Find("jew_"+xx+"_"+yy);
						if(tJew2Bomb.transform.position == selected.transform.position){
							//bomb touch twice
							GameObject tExplodeAnim = Instantiate (explodeAnim, tJew2Bomb.transform.position, Quaternion.identity) as GameObject;
							tExplodeAnim.name = "texplode";
							Destroy(tExplodeAnim,1);
							
							
							
							Destroy(cJew);//remove shove or bomb
							GameData.getInstance().addStep();
							GameData.getInstance().addItemUse();
							removeCGrid(xx,yy);
							bool destroysth = false;
							if(cJewNo == 102){
								//if bomb,just destroy origin
								Destroy(readyJew0);
								ClearCreateNew();
								DestroyImmediate(tJew2Bomb);
								GameManager.getInstance().playSfx("explosion");
								destroysth = true;
								
							}else if(cJewNo == 103){
								//if shove ,change ready0 to  digged
								Destroy(readyJew0);
								//								HOTween.To (tJew2Bomb.transform, .2f, new TweenParms ().Prop ("position", ready0.transform.position, false));
								tJew2Bomb.transform.DOMove(ready0.transform.position, .2f).SetLoops(1);
								readyJew0 = tJew2Bomb;
								readyJew0.tag = "Untagged";
								cJewNo = mapData[xx][yy];

								GameManager.getInstance().playSfx("push");
							}
							//check if there is no jew on board.create random;other wise 3 bomb makes a bug
							GameObject[] cnjews = GameObject.FindGameObjectsWithTag("jew");
							GameObject[] cnmonsters = GameObject.FindGameObjectsWithTag("monster");
							if(cnjews.Length + cnmonsters.Length == 0)
								createJews();
							
							if(destroysth && mapData[xx][yy] >= 1000){//destroy a monster,turn to a tomb
								GameData.getInstance().addKill(mapData[xx][yy],1);//bomb kill one
								GameObject ttomb = Resources.Load("j"+200+"_"+GameData.mapType)as GameObject;
								ttomb = Instantiate(ttomb,Vector3.zero,Quaternion.identity) as GameObject;
								ttomb.transform.position = setPos(ttomb,xx,yy,true);
								createAnGrid(xx,yy);
								mapData[xx][yy] = 200;
								ttomb.tag = "jew";
								ttomb.name = "jew_"+xx+"_"+yy;
								checkCombine(xx,yy,200);

								//add a tomb
								GameData.getInstance().addJewNo(200);

								
								if(combineObjects.Count >= 3){

									combineJews(ttomb);
									//create result
									GameObject tresultjew = Resources.Load ("j" + cCombineResult + "_" + GameData.mapType) as GameObject;
									tresultjew = Instantiate (tresultjew, ttomb.transform.position, Quaternion.identity) as GameObject;
									tresultjew.transform.parent = container.transform;
									tresultjew.tag = "jew";
									tresultjew.name = "jew_"+xx+"_"+yy;
									mapData[xx][yy] = cCombineResult; 
									createAnGrid(xx,yy);

									//add tomb result
									GameData.getInstance().addJewNo(cCombineResult);


									//score axis correction
									Vector3 tpos = new Vector3(tresultjew.transform.position.x/Camera.main.orthographicSize - .1f,tresultjew.transform.position.y/Camera.main.orthographicSize,0);
									showScore(combineScore.ToString(),tpos);
									combineObjects.Clear();

									refreshEage();

								}

								checkMonster();

							}else{
								mapData[xx][yy] = 0;
							}
							cBlock = "";
							cJew = null;

							
							
							selected.transform.position = new Vector3(-1000,0,0);
						}else{
							selected.transform.position = jpos;
							selected.transform.Translate(toffsetX ,toffsetY,0);  
						}
					}
					if(cJew!=null){
						cJew.transform.position = jpos;
						cJew.transform.Translate(toffsetX ,toffsetY,0);  
					}
					
					//					stopZooms ();
				}else{
					//objects which can not put on a exist block
					if(cJew != null){
						Jew tjewc = cJew.GetComponent<Jew>();
						if(tjewc)
							tjewc.setZoom(false);
						DestroyObject(cJew);
						selected.transform.position = new Vector3(-1000,0,0);
						cJew = null;
						cBlock = "";
					}
					stopZooms();
				}
				
			}else{
				//can put new
				
				Vector3 jpos = new Vector3((xx-6)*gridwidth+gridwidth*3,-gridheight*yy+gridheight*3+cameraOffstY,0);
				
				//put a new jewley on it(if not put remove it)
				
				
				if(cJew == null){
					GameObject tJewrey = Resources.Load ("j" + cJewNo + "_" + GameData.mapType) as GameObject;
					cJew = Instantiate(tJewrey,jpos,Quaternion.identity) as GameObject;
					cJew.transform.parent = container.transform;
				}
				cJew.name = "jew_"+xx+"_"+yy;
				cJew.transform.position = jpos;
				cJew.transform.Translate(toffsetX ,toffsetY,0);  
				cJew.tag = "jew";
				if(cJewNo >= 1000){
					cJew.tag = "monster";
				}

				stopZooms ();
				if(cBlock == xx+"_"+yy){
					//twice touched,really put it.

					
					
					if(cJewNo == 102 || cJewNo == 103){
						if(cJew != null){
							cJew.GetComponent<Jew>().setZoom(false);
							DestroyObject(cJew);
							selected.transform.position = new Vector3(-1000,0,0);
							cJew = null;
							cBlock = "";
						}
						stopZooms();
						return;// bomb can not put on blank;
					}

					//send broadcast
					container.BroadcastMessage("touched",SendMessageOptions.DontRequireReceiver);

					selected.transform.position = new Vector3(-1000,0,0);
					if(cJewNo < 1000){//if not monster
						cJew.GetComponent<Jew>().setZoom(false);
					}else{
						MonsterAction ma = cJew.GetComponentInChildren<MonsterAction>();
						ma.touchGame = this;
						ma.xx = xx;ma.yy = yy;
						
					}
					
					GameManager.getInstance().playSfx("select");
					
					//combine
					
					int combined = combineJews();
					if(cJewNo < 1000){
						createAnGrid(xx,yy);
					}

					
					
					
					
					
					if(combined > 0){
						//create a combine result
						GameObject tjew = Resources.Load ("j" + cCombineResult + "_" + GameData.mapType) as GameObject;
						tjew = Instantiate (tjew, cJew.transform.position, Quaternion.identity) as GameObject;
						tjew.transform.parent = container.transform;
						tjew.GetComponent<Jew>().delayShow();
						Vector3 tpos = new Vector3(tjew.transform.position.x,tjew.transform.position.y,0);

						//show combine detail;
//						showDetail();
						
						showScore(combineScore.ToString(),tpos+new Vector3(0,.1f,0));
					
						
						
						
						
						
						
						
						
						
						//combine result
						mapData [xx] [yy] = cCombineResult;
						
						
						GameData.getInstance().addJewNo(cCombineResult);
						
						
						tjew.name = "jew_"+xx+"_"+yy;
						cCombineResult = 0;
						tjew.tag = "jew";
						
						
						
						
						
					}else{
						//just set one on it , no combine. or all fit single
						
						
						if(cJewNo == 101){//all fit,but no combine,put j1
							GameObject tj1 = Resources.Load("j"+1+"_"+ GameData.mapType) as GameObject;
							GameObject tcJew = Instantiate (tj1, cJew.transform.position, Quaternion.identity) as GameObject;
							cJewNo = 1;
							tcJew.name = "jew_"+xx+"_"+yy;
							tcJew.tag = "jew";
							Destroy(cJew);
							
							
							//							GameData.getInstance().addStep();
							
							
						}
						
						//plus the jew used
						GameData.getInstance().addJewNo(cJewNo);
						GameData.getInstance().addStep();
						
						
						
						
						
						
						
						cJew = null;
						mapData[xx][yy] = cJewNo;
						
						

					}
					Destroy(readyJew0);
					readyJew0 = null;
					ClearCreateNew();
					
					
					
					checkMonster();
					
					GameObject[] cnjews = GameObject.FindGameObjectsWithTag("jew");
					GameObject[] cnmonsters = GameObject.FindGameObjectsWithTag("monster");
					if(cnjews.Length + cnmonsters.Length == 36){
						//board is full
						if(combined == 0){
							gameOver();
						}
					}
					
				}else{
					//touch once,select grid(or touch another place)



					selected.transform.position = jpos;
					selected.transform.Translate(toffsetX ,toffsetY,0);   
					cBlock = xx + "_"+yy;
					
					if(cJewNo < 1000){
						cJew.GetComponent<Jew>().setZoom(true);
					}
					//stop origin combine object zoom
					
					if(cJewNo < 1000 || cJewNo == 101){
						//only check normal jew and all fit
						checkCombine(xx,yy);
					}
				}
				
			}
			refreshEage();
			saveAllJew ();	
		}
		
		
		
		
	}
	
	

	
	//touch ready section
	public void touchReady(int type){
		if (GameData.isTutorial)
						return;
		if (type == 0) {
			//touch now jew
			if (readyJew1 == null || readyJew2 == null) {//has storage
				
				//put into storage temp place
				if (readyJew1 == null) {
					
					readyJew1 = Instantiate (readyJew0, ready0.transform.position, Quaternion.identity) as GameObject;
					//					HOTween.To (readyJew1.transform, .2f, new TweenParms ().Prop ("position", ready1.transform.position, false));
					//					HOTween.To (readyJew1.transform, .2f, new TweenParms ().Prop ("localScale", new Vector3(.8f,.8f,1), false));
					
					readyJew1.transform.DOMove(ready1.transform.position, .2f);
					readyJew1.transform.DOScale(new Vector3(.8f,.8f,1), .2f);
					ready1No = cJewNo;
				} else if (readyJew2 == null) {
					readyJew2 = Instantiate (readyJew0, ready0.transform.position, Quaternion.identity) as GameObject;
					//					HOTween.To (readyJew2.transform, .2f, new TweenParms ().Prop ("position", ready2.transform.position, false));
					//					HOTween.To (readyJew2.transform, .2f, new TweenParms ().Prop ("localScale", new Vector3(.8f,.8f,1), false));
					readyJew2.transform.DOMove(ready2.transform.position, .2f);
					readyJew2.transform.DOScale(new Vector3(.8f,.8f,1), .2f);
					
					ready2No = cJewNo;
				}
				syncCJew ();
				ClearCreateNew ();
				
			}
		} else if (type == 1) {
			//Touch slot 1
			if (readyJew1 == null) {
				readyJew1 = Instantiate (readyJew0, ready0.transform.position, Quaternion.identity) as GameObject;
				//				HOTween.To (readyJew1.transform, .2f, new TweenParms ().Prop ("position", ready1.transform.position, false));
				//				HOTween.To (readyJew1.transform, .2f, new TweenParms ().Prop ("localScale", new Vector3(.8f,.8f,1), false));
				readyJew1.transform.DOMove(ready1.transform.position, .2f);
				readyJew1.transform.DOScale(new Vector3(.8f,.8f,1), .2f);
				ready1No = cJewNo;
				syncCJew ();
				ClearCreateNew ();
				
			}else{
				
				//change  to ready0 place
				//				HOTween.To (readyJew1.transform, .2f, new TweenParms ().Prop ("position", ready0.transform.position, false));
				//				HOTween.To (readyJew0.transform, .2f, new TweenParms ().Prop ("position", ready1.transform.position, false));
				
				//				HOTween.To (readyJew1.transform, .2f, new TweenParms ().Prop ("localScale", new Vector3(1f,1f,1), false));
				//				HOTween.To (readyJew0.transform, .2f, new TweenParms ().Prop ("localScale", new Vector3(.8f,.8f,1), false));
				
				readyJew1.transform.DOMove(ready0.transform.position, .2f);
				readyJew1.transform.DOScale(new Vector3(1f,1f,1), .2f);
				
				readyJew0.transform.DOMove(ready1.transform.position, .2f);
				readyJew0.transform.DOScale(new Vector3(.8f,.8f,1), .2f);
				
				
				
				GameObject tempJew = readyJew1;
				readyJew1 = readyJew0;
				readyJew0 = tempJew;
				
				int tempNo = ready1No;
				ready1No = cJewNo;
				cJewNo = tempNo;
				syncCJew ();
			}
		} else if (type == 2) {
			if (readyJew2 == null) {
				readyJew2 = Instantiate (readyJew0, ready0.transform.position, Quaternion.identity) as GameObject;
				//				HOTween.To (readyJew2.transform, .2f, new TweenParms ().Prop ("position", ready2.transform.position, false));
				//				HOTween.To (readyJew2.transform, .2f, new TweenParms ().Prop ("localScale", new Vector3(.8f,.8f,1), false));
				readyJew2.transform.DOMove(ready2.transform.position, .2f);
				readyJew2.transform.DOScale(new Vector3(.8f,.8f,1), .2f);
				
				ready2No = cJewNo;
				syncCJew ();
				ClearCreateNew ();
			}else{
				
				//change  to ready0 place
				//				HOTween.To (readyJew2.transform, .2f, new TweenParms ().Prop ("position", ready0.transform.position, false));
				//				HOTween.To (readyJew0.transform, .2f, new TweenParms ().Prop ("position", ready2.transform.position, false));
				//
				//				HOTween.To (readyJew2.transform, .2f, new TweenParms ().Prop ("localScale", new Vector3(1f,1f,1), false));
				//				HOTween.To (readyJew0.transform, .2f, new TweenParms ().Prop ("localScale", new Vector3(.8f,.8f,1), false));
				
				readyJew2.transform.DOMove(ready0.transform.position, .2f);
				readyJew2.transform.DOScale(new Vector3(1f,1f,1), .2f);
				
				readyJew0.transform.DOMove(ready2.transform.position, .2f);
				readyJew0.transform.DOScale(new Vector3(.8f,.8f,1), .2f);
				
				GameObject tempJew = readyJew2;
				readyJew2 = readyJew0;
				readyJew0 = tempJew;
				
				int tempNo = ready2No;
				ready2No = cJewNo;
				cJewNo = tempNo;
				syncCJew ();
			}
		}
		saveReadyJew ();
	}
	
	//touchItems
	public void touchItems(string itemName){
		if(GameData.isTutorial)return;
		if (GameData.getInstance ().isWin || GameData.getInstance ().isFail)
			return;
		if (GameData.getInstance ().isLock >= 3)
			return;
		GameManager.getInstance().playSfx("select");
		switch (itemName) {
		case "allfit":
			if(GameData.getInstance().nAllFit == 0){
				buyItemPanel.SetActive (true);// = true;
				GameData.getInstance().isLock = 1;
				GameData.getInstance().cBuyItem = "allfit";
				refreshItemIcon("allfit");
				
			}else{
				generateSpecial(101);
				GameData.getInstance().nAllFit = 0;
				PlayerPrefs.SetInt("nAllFit",0);
				redplus1.SetActive(true);
			}	
			break;
		case "bomb":
			if(GameData.getInstance().nBomb == 0){
				buyItemPanel.SetActive (true);// = true;
				GameData.getInstance().isLock = 1;
				GameData.getInstance().cBuyItem = "bomb";
				refreshItemIcon("bomb");
			}else{
				generateSpecial(102);
				GameData.getInstance().nBomb = 0;
				PlayerPrefs.SetInt("nBomb",0);
				redplus2.SetActive(true);
			}
			break;
		case "shove":
			if(GameData.getInstance().nShove == 0){
				buyItemPanel.SetActive (true);// = true;
				GameData.getInstance().isLock = 1;
				GameData.getInstance().cBuyItem = "shove";
				refreshItemIcon("shove");
			}else{
				generateSpecial(103);
				GameData.getInstance().nShove = 0;
				PlayerPrefs.SetInt("nShove",0);
				redplus3.SetActive(true);
			}
			break;
		}
		panelBuyItemS.refreshInfo (itemName);
		saveReadyJew ();
		
	}
	
	public void itemBought(string itemName){
		switch (itemName) {
		case "allfit":
			redplus1.SetActive(false);
			break;
		case "bomb":
			redplus2.SetActive(false);
			break;
		case "shove":
			redplus3.SetActive(false);
			break;
		}
		
		PlayerPrefs.SetString ("coin", GameData.getInstance().cCoin.ToString());
		lb_coin.text = GameData.getInstance ().cCoin.ToString ();
	}
	
	void refreshItemIcon(string itemName){
		foreach (Transform  g in buyItemContainer.transform) {
//			GameObject tsp = g.GetComponent<dfSprite>();
			
			if(g.name != itemName){
				g.GetComponent<Image> ().enabled = false;
			}else{
				g.GetComponent<Image> ().enabled = true;
			}
		}
	}
	
	public void refreshCoin(){
		lb_coin.text = GameData.getInstance ().cCoin.ToString ();
	}
	
	void ClearCreateNew(){
		if (readyJew0 != null) {
			Destroy (readyJew0);
			readyJew0 = null;
		}
		if (previewJew != null) {
			//		//get a new from preview and create a new preview
			//			previewJew.transform.localScale = new Vector3(1,1f,1);
			//			readyJew0 = Instantiate (previewJew, preview.transform.position, Quaternion.identity) as GameObject;
			//
			//			HOTween.To (readyJew0.transform, .2f, new TweenParms ().Prop ("position", ready0.transform.position, false));
			Destroy (previewJew);
			previewJew = null;
			cJew = null;
			//			cJewNo = cPreviewNo;
		}
		
		generateNew ();
	}
	
	//destroy selected item while change
	void syncCJew(){
		if(cJew != null){
			Jew jewc = cJew.GetComponent<Jew>();
			if(jewc!=null)jewc.setZoom(false);
			DestroyObject(cJew);
			selected.transform.position = new Vector3(-1000,0,0);
			cJew = null;
			cBlock = "";
		}
		stopZooms();
	}
	
	float gridwidth,gridheight;
	
	int isCrazy = 0;
	string lang = "";
	
	public static int maxN = 10;
	int tutorStep = 1;

	void initData(){
		GameManager.getInstance ().initLocalize ();
		lang = "en";// LanguageManager.Instance.GetTextValue("GAME_TIPCONTEXT");
		
		string tMap = PlayerPrefs.GetString ("jewMap", "");
		for (int i=0; i<6; i++) {
			List<int> rowData = new List<int>();
			for (int j=0; j<6; j++) {	
				rowData.Add(0);
			}
			mapData.Add(rowData);
		}

		if (PlayerPrefs.GetInt ("firstPlay", 0) == 0) {
			PlayerPrefs.SetInt ("firstPlay", 1);
			GameData.isTutorial = true;
		}

		if (GameData.isTutorial) {
			tMap = "0_0_0_0_1_1_0_0_0_0_0_0_0_0_0_0_2_0_0_0_0_0_0_0_2_3_1_2_3_0_0_0_3_0_0_0";
		}


		if (tMap != "") {
			string[] map = tMap.Split("_"[0]);
			for (int i = 0; i<36; i++) {
				int trow = Mathf.FloorToInt(i/6);
				int tcol = i % 6;
				mapData[trow][tcol] = int.Parse(map[i]);	
			}
		}
		
		
		GameData.getInstance ().cScore = long.Parse (PlayerPrefs.GetString ("score", "0"));
		GameData.getInstance ().cCoin = long.Parse (PlayerPrefs.GetString ("coin", "1000"));
		
		GameData.getInstance ().nAllFit = PlayerPrefs.GetInt ("nAllFit", 0);
		GameData.getInstance ().nBomb = PlayerPrefs.GetInt ("nBomb", 0);
		GameData.getInstance ().nShove = PlayerPrefs.GetInt ("nShove", 0);
		isCrazy = 0;



	}
	
	GameObject container;
	GameObject itemSection,allmatch;
	GameObject bg,groundbg;
	GameObject grideage;
	GameObject selected;
	GameObject combineAnim,combineAnim2,explodeAnim;
	GameObject readyJew0 = null,readyJew1 = null,readyJew2 = null,previewJew = null;
	GameObject ready0,ready1,ready2,preview;
	GameObject readySection;
	GameObject lbcScoreg0,lbcScoreg1,lbcScoreg2;
	Text lbcScore0,lbcScore1,lbcScore2;
//	dfProgressBar engerybar;
	GameObject redplus1,redplus2,redplus3;
	GameObject buyItemContainer;
	GameObject moneyC;
	GameObject finger;
	public Text tutorContext;
	//
	float cameraOffstY;
	//panels
	public GameObject buyItemPanel;
	GameObject energybarC;
	GameObject detailC;
	GameObject scoreTxtTitle,scoreTxt;
	Text lb_scoreTxt,lb_coin;
	public GameObject panelScoreBoard;
	public GameObject spHelp;
	//fx
	GameObject splashfx;
	//script
	PanelBuyItem panelBuyItemS;
	void initView(){
		//		4.2f/(640/1136) = X/(Screen.currentResolution.width/Screen.currentResolution.height)
		//		float newas = 4.2f / (640f / 1136f) * ((float)Screen.width/(float)Screen.height);;
		
		//		Camera.main.orthographicSize = newas;
		
		float tradio = (float)Screen.width/(float)Screen.height;
		if(tradio < 768f/1050f){
			//			Camera.main.aspect = .58f;
			//			Camera.main.orthographicSize = 4.2f;
		}else{
			//			Camera.main.aspect = .65f;
			//			Camera.main.orthographicSize = 4.2f;
		}

		energybarC = GameObject.Find ("engerybarC");
//		tutorContext = GameObject.Find ("lbHelpContext").GetComponentInChildren<Text> ();
		GameObject mainBG = GameObject.Find("mainbg");
		moneyC = GameObject.Find("moneyC");
		//		Transform topUI = GameObject.Find("topUI").transform;
		//		Transform SceneBG = GameObject.Find("scenebg").transform;
		//		Transform topUIC =  GameObject.Find("HoriUIC").transform;
		//		energybarC.transform.position = new Vector3(mainBG.transform.position.x/Camera.main.orthographicSize-12,energybarC.transform.position.y,0);
		
		bg = GameObject.Find("gridbg");

		groundbg = Resources.Load ("g10bg_" + GameData.mapType) as GameObject;

		groundbg = Instantiate (groundbg, new Vector3 (0, -.5f, 0), Quaternion.identity)as GameObject;
		groundbg.transform.localScale = new Vector3 (12, 13, 1);
		grideage = GameObject.Find("grideage");
		itemSection = GameObject.Find("itemSection");
		allmatch = itemSection.transform.Find("allfit").gameObject;
		//		itemSection.transform.position = new Vector3 (itemSection.transform.position.x, bg.transform.position.y - .8f * 2.9f, 0);
		selected = GameObject.Find("selected");
		//640pixel 8 grid 80 per grid bg / 100pixel per unit
		
		scoreTxtTitle = GameObject.Find("scoreTxtTitle");
		scoreTxt = GameObject.Find("scoreTxt");
		scoreTxtTitle.GetComponentInChildren<Text>().text = "Game Score: ";//LanguageManager.Instance.GetTextValue("GAME_SCORETITLE");
		//		scoreTxtTitle.transform.position = new Vector3 (topUI.position.x  / Camera.main.orthographicSize -.05f, scoreTxtTitle.transform.position.y, 0);
		//		scoreTxt.transform.position = scoreTxtTitle.transform.position + new Vector3 (.35f, 0, 0);
		
		lb_scoreTxt = scoreTxt.GetComponentInChildren<Text> ();
		lb_scoreTxt.text = GameData.getInstance ().cScore.ToString ();
		lb_coin = GameObject.Find ("money").GetComponentInChildren<Text> ();
		lb_coin.text = GameData.getInstance ().cCoin.ToString ();
		if (Camera.main.orthographicSize == 4f) {
			gridwidth = 64f / 100f;
			
		} else {
			gridwidth = 64f / 100f;	
		}
		gridheight = 64 / 100f;
		container = GameObject.Find("jcontainer");
		combineAnim = GameObject.Find ("combineanim");
		combineAnim2 = GameObject.Find ("combineanim2");
		explodeAnim = GameObject.Find ("explodeanim");
		
		//		readySection = GameObject.Find("readySection");
		//		float tStartY = readySection.transform.position.y;
		//		readySection.transform.position = Camera.main.ScreenToWorldPoint (Vector3.zero+new Vector3(Screen.width,0,0));
		//		readySection.transform.position = new Vector3 (readySection.transform.position.x, tStartY, 0);	
		
		
		ready0 = GameObject.Find("ready0");
		ready1 = GameObject.Find("ready1");
		ready2 = GameObject.Find("ready2");
		preview = GameObject.Find("preview");
		
		
		
		
		lbcScoreg0 = GameObject.Find("lbcScore0");
		lbcScore0 = lbcScoreg0.GetComponent<Text> ();
		lbcScoreg1 = GameObject.Find("lbcScore1");//energy score
		lbcScore1 = lbcScoreg1.GetComponent<Text> ();
		lbcScoreg2 = GameObject.Find("lbcScore2");
		lbcScore2 = lbcScoreg2.GetComponent<Text> ();
		moneyC = GameObject.Find("moneyC");
//		engerybar = GameObject.Find ("engerybar").GetComponent<dfProgressBar> ();
//		engerybar.Value = PlayerPrefs.GetFloat ("energy", 0f);	
		redplus1 = GameObject.Find("redplus1");
		redplus2 = GameObject.Find("redplus2");
		redplus3 = GameObject.Find("redplus3");
		if (GameData.getInstance ().nAllFit != 0) {
			
			redplus1.SetActive(false);		
		}
		if (GameData.getInstance ().nBomb != 0) {
			redplus2.SetActive(false);		
		}
		if (GameData.getInstance ().nShove != 0) {
			redplus3.SetActive(false);		
		}
		
//		buyItemPanel = GameObject.Find ("PanelBuyItem").GetComponent<dfSlicedSprite> ();
		buyItemPanel.SetActive(false);// = false;
		buyItemContainer = buyItemPanel.transform.Find ("buyItemContainer").gameObject;
		panelBuyItemS = buyItemPanel.GetComponent<PanelBuyItem> ();
		//		scoreTxtTitle.transform.Translate (-1, 0, 0); //buyItemPanel.transform.position + new Vector3 (-(float)Camera.main.pixelWidth/4f, scoreTxtTitle.transform.position.y, 0);
		
//		panelScoreBoard = GameObject.Find ("PanelScoreBoardC").GetComponent<dfPanel> ();
		//		panelScoreBoard.IsVisible = false;
		
		detailC = GameObject.Find ("detailContainer");
		
		splashfx = GameObject.Find("fx_light");
		
		//load
		cJewNo = PlayerPrefs.GetInt ("cjew", 0);
		cPreviewNo = PlayerPrefs.GetInt ("cpreview", 0);
		
		int tready1 = PlayerPrefs.GetInt ("ready1", 0);
		int tready2 = PlayerPrefs.GetInt ("ready2", 0);

		if (GameData.isTutorial) {
			cPreviewNo = 2;		
			cJewNo = 1;
			tready1 = 0;
			tready2 = 0;
		} 

		if (tready1 != 0) {
			readyJew1 = Resources.Load("j" + tready1 + "_" + GameData.mapType) as GameObject;
			readyJew1 = Instantiate (readyJew1, ready1.transform.position,Quaternion.identity) as GameObject;		
			ready1No = tready1;
			readyJew1.transform.localScale = new Vector3(.8f,.8f,.8f);
		}
		
		if (tready2 != 0) {
			readyJew2 = Resources.Load("j" + tready2 + "_" + GameData.mapType) as GameObject;
			readyJew2 = Instantiate (readyJew2, ready2.transform.position,Quaternion.identity) as GameObject;		
			ready2No = tready2;
			readyJew2.transform.localScale = new Vector3(.8f,.8f,.8f);
		}
		
		if (cJewNo == 0) {
			ClearCreateNew ();
		} else {
			readyJew0 = Resources.Load("j" + cJewNo + "_" + GameData.mapType) as GameObject;
			readyJew0 = Instantiate (readyJew0, ready0.transform.position,Quaternion.identity) as GameObject;
			
			
			previewJew = Resources.Load("j" + cPreviewNo + "_" + GameData.mapType) as GameObject;
			previewJew = Instantiate (previewJew, preview.transform.position,Quaternion.identity) as GameObject;	
			previewJew.transform.localScale = new Vector3(.5f,.5f,.5f);
		}
		
		//init board
		
		for (int i = 0; i<36; i++) {
			int trow = Mathf.FloorToInt(i/6);
			int tcol = i % 6;
			int tno = mapData[trow][tcol];
			if(tno != 0){
				cameraOffstY = bg.transform.position.y;
				
				float toffsetX = (gridwidth - .64f)/2+.64f/2;
				float toffsetY = (gridheight - .64f)/2+.64f/2;
				Vector3 jpos = new Vector3((trow-6)*gridwidth+gridwidth*3,-gridheight*tcol+gridheight*3+cameraOffstY,0);
				
				GameObject tjew = Resources.Load("j" + tno + "_" + GameData.mapType) as GameObject;
				tjew = Instantiate(tjew,jpos+new Vector3(toffsetX,toffsetY,0),Quaternion.identity) as GameObject;
				tjew.name = "jew_"+trow+"_"+tcol;
				tjew.tag = "jew";
				tjew.transform.parent = container.transform;
				if(tno >= 1000){
					tjew.tag = "monster";
					MonsterAction ma = tjew.GetComponentInChildren<MonsterAction>();
					ma.touchGame = this;
					ma.xx = trow;ma.yy = tcol;
					
				}
				mapData[trow][tcol] = tno;
				
			}
			
		}
		
		
		//if nothing,create some random
		GameObject[] cnjews = GameObject.FindGameObjectsWithTag("jew");
		GameObject[] cnmonsters = GameObject.FindGameObjectsWithTag("monster");
		if(cnjews.Length+cnmonsters.Length == 0)
			createJews();
		
		initGrid ();
		refreshEage ();

		//other
		finger = GameObject.Find("hand");
//		spHelp = GameObject.Find ("helpFrame");
		if (GameData.isTutorial) {
			finger.transform.position = setPos(finger,1,5,true);		
			spHelp.SetActive (true);
		}

		setTutorText ();
		
	}
	void initGrid(){
		
		for (int i = 0; i<36; i++) {
			int trow = Mathf.FloorToInt (i / 6);
			int tcol = i % 6;
			//			int tno = mapData[trow][tcol];
			
			if(mapData[trow][tcol] > 0 && mapData[trow][tcol] < 1000){
				createAnGrid(trow,tcol);
			}
		}
	}
	
	void createAnGrid(int trow,int tcol){
		
		//		GameObject tcgrid = GameObject.Find ("grid_" + trow + "_" + tcol);
		//		if(tcgrid == null){
		float toffsetX = (gridwidth - .64f)/2+.64f/2;
		float toffsetY = (gridheight - .64f)/2+.64f/2;
		Vector3 jpos = new Vector3((trow-6)*gridwidth+gridwidth*3,-gridheight*tcol+gridheight*3+cameraOffstY,0);
		
		GameObject tgrid = Resources.Load("g"+10+"_"+GameData.mapType) as GameObject;
		tgrid = Instantiate(tgrid,jpos+new Vector3(toffsetX,toffsetY,0),Quaternion.identity) as GameObject;
		tgrid.name = "grid_"+trow+"_"+tcol;
		tgrid.tag = "grid";
		//		}
	}
	
	void removeCGrid(int cx,int cy){
		GameObject tGrid = GameObject.Find ("grid_" + cx + "_" + cy);
		Destroy (tGrid);
	}
	
	void createAnEage(int type,int cx,int cy,int rotation){
		Vector3 jpos = new Vector3((cx-6)*gridwidth+gridwidth*3,-gridheight*cy+gridheight*3+cameraOffstY,0);
		GameObject teage = Resources.Load("g"+type+"_"+GameData.mapType) as GameObject;
		float toffsetX = (gridwidth - .64f)/2+.64f/2;
		float toffsetY = (gridheight - .64f)/2+.64f/2;

		teage = Instantiate(teage,jpos+new Vector3(toffsetX,toffsetY,0),Quaternion.identity) as GameObject;
		teage.transform.localEulerAngles = new Vector3 (0, 0, rotation);
		teage.transform.parent = grideage.transform;



		
	}
	
	void refreshEage(){
		foreach (Transform t in grideage.transform) {
			Destroy(t.gameObject);		
		}
		for (int i = 0; i<36; i++) {
			int trow = Mathf.FloorToInt (i / 6);
			int tcol = i % 6;
			int tno = mapData [trow] [tcol];
			if(tno == 0 || tno > 1000){//check each empth block and enemy block
				int[] teages = {0,0,0,0};
				//if empty or is enemy(mean empty)
				if(tcol > 0 && mapData[trow][tcol - 1] != 0 &&  mapData[trow][tcol - 1] < 1000){//up
					teages[0] = 1;
				}else if(tcol == 0){
					teages[0] = 1;
				}
				if(tcol < 5 && mapData[trow][tcol + 1] != 0 && mapData[trow][tcol + 1] < 1000){//down
					teages[1] = 1;
				}else if(tcol == 5){
					teages[1] = 1;
				}
				if(trow > 0 && mapData[trow - 1][tcol] != 0 && mapData[trow - 1][tcol] < 1000){//left
					teages[2] = 1;
				}else if(trow == 0){
					teages[2] = 1;
				}
				if(trow < 5 && mapData[trow+1][tcol] != 0 && mapData[trow+1][tcol] < 1000){//right
					teages[3] = 1;
				}else if(trow == 5){
					teages[3] = 1;
				}
				
				
				
				//fix eages
				
				string teagetype = teages[0].ToString() + teages[1].ToString()+teages[2].ToString()+teages[3].ToString();
				switch(teagetype){
				case "0000":
					
					break;
				case "1000":
					createAnEage(13,trow,tcol,-90);
					break;
				case "0100":
					createAnEage(16,trow,tcol,-90);
					break;
				case "0010":
					createAnEage(13,trow,tcol,0);
					break;
				case "0001":
					createAnEage(13,trow,tcol,180);
					break;
				case "1100":
					createAnEage(14,trow,tcol,0);
					break;
				case "1010":
					createAnEage(7,trow,tcol,0);
					break;
				case "1001":
					createAnEage(2,trow,tcol,0);
					break;
				case "0110":
					createAnEage(5,trow,tcol,0);
					break;
				case "0101":
					createAnEage(2,trow,tcol,-90);
					break;
				case "0011":
					createAnEage(11,trow,tcol,0);
					break;
				case "0111":
					createAnEage(6,trow,tcol,90);
					break;
				case "1101":
					createAnEage(1,trow,tcol,0);
					break;
				case "1110":
					createAnEage(6,trow,tcol,0);
					break;
				case "1011":
					createAnEage(6,trow,tcol,-90);
					break;
				case "1111":
					createAnEage(3,trow,tcol,0);
					break;
				}
				
				
				//fix corners
				//left up coner
				if((teages[0] == 0 && teages[0] < 1000) && (teages[2] == 0 && teages[2] < 1000)){
					if(trow > 0 && tcol > 0 && mapData[trow-1][tcol-1] != 0 && mapData[trow-1][tcol-1] < 1000){
						createAnEage(111,trow,tcol,0);
					}
				}
				
				//right up coner
				if((teages[0] == 0 && teages[0] < 1000) && (teages[3] == 0 && teages[3] < 1000)){
					if(trow < 5 && tcol > 0 && mapData[trow+1][tcol-1] != 0 && mapData[trow+1][tcol-1] < 1000){
						createAnEage(112,trow,tcol,0);
					}
				}
				
				//left down coner
				if((teages[1] == 0 && teages[1] < 1000) && (teages[2] == 0 && teages[2] < 1000)){
					if(trow > 0 && tcol < 5 && mapData[trow-1][tcol+1] != 0 && mapData[trow-1][tcol+1] < 1000){
						createAnEage(111,trow,tcol,90);
					}
				}
				
				
				//right down  coner
				if((teages[1] == 0 && teages[1] < 1000) && (teages[3] == 0 && teages[3] < 1000)){
					if(trow < 5 && tcol < 5 && mapData[trow+1][tcol+1] != 0 && mapData[trow+1][tcol+1] < 1000){
						createAnEage(112,trow,tcol,-90);
					}
				}
				
			}
		}
	}
	
	void saveReadyJew(){
		if (GameData.isTutorial)
						return;
		PlayerPrefs.SetInt ("cpreview", cPreviewNo);
		PlayerPrefs.SetInt ("cjew", cJewNo);
		PlayerPrefs.SetInt ("ready1", ready1No);
		PlayerPrefs.SetInt ("ready2", ready2No);
	}
	
	public void saveAllJew(){
		if (GameData.isTutorial)
			return;
		saveReadyJew ();
		saveOthers ();
		string jewMap = "";
		
		for (int i = 0; i<36; i++) {
			int trow = Mathf.FloorToInt(i/6);
			int tcol = i % 6;
			jewMap += mapData[trow][tcol]+"_";		
		}
		PlayerPrefs.SetString ("jewMap", jewMap);
		
	}
	
	//energy,score,coin
	void saveOthers(){
		if (GameData.isTutorial)
			return;
//		PlayerPrefs.SetFloat ("energy", engerybar.Value);
		PlayerPrefs.SetString ("score", GameData.getInstance().cScore.ToString());
		PlayerPrefs.SetString ("coin", GameData.getInstance().cCoin.ToString());
		
		
	}
	
	void createJews(){
		List<int> allEmptys = new List<int> ();
		for (int i = 0; i< 36; i++) {
			allEmptys.Add(i);		
		}
		allEmptys = Util.ListRandomInt (allEmptys);
		for (int  i = 0; i<6; i++) {
			int tjewNo = (allEmptys[i]);	
			
			int xx = tjewNo % 6;
			int yy = Mathf.FloorToInt(tjewNo/6);
			cameraOffstY = bg.transform.position.y;
			
			float toffsetX = (gridwidth - .64f)/2+.64f/2;
			float toffsetY = (gridheight - .64f)/2+.64f/2;
			Vector3 jpos = new Vector3((xx-6)*gridwidth+gridwidth*3,-gridheight*yy+gridheight*3+cameraOffstY,0);
			
			
			int trnd = (int)Random.Range(1,4);
			
			
			
			GameObject tjew = Resources.Load("j" + trnd + "_" + GameData.mapType) as GameObject;//GameObject.Find("j"+trnd);
			tjew = Instantiate(tjew,jpos+new Vector3(toffsetX,toffsetY,0),Quaternion.identity) as GameObject;
			tjew.name = "jew_"+xx+"_"+yy;
			tjew.tag = "jew";
			if(trnd >= 1000){
				tjew.tag = "monster";
			}
			mapData[xx][yy] = trnd;
		}
		saveAllJew ();
	}
	
	public List<List<int>> mapData = new List<List<int>>();
	int cJewNo = 0,cPreviewNo = 0,ready1No = 0,ready2No = 0;
	//	Tweener readyTween1,readyTween2;
	public void generateNew(){
		
		
		
		
		if (readyJew0 == null) {
			
			while(cPreviewNo <= 0){
				cPreviewNo = getRnd();
			}
			
			
			GameObject tJewrey;//
			
			tJewrey = Resources.Load("j" + cPreviewNo + "_" + GameData.mapType) as GameObject;
//			print ("j" + cPreviewNo + "_" + GameData.mapType+"xxx");
			
			tJewrey = Instantiate (tJewrey, preview.transform.position, Quaternion.identity) as GameObject;
			readyJew0 = tJewrey;
			cJewNo = cPreviewNo;
			readyJew0.transform.localScale = new Vector3(.5f,.5f,1);
			
			//				try{
			//				if(readyJew0 == null)return;
			//				if(ready0 == null)return;
			
			//				HOTween.To (readyJew0.transform, .2f, new TweenParms ().Prop ("position",ready0.transform.position,false).Prop ("localScale", new Vector3(1f,1f,1)));//.OnComplete(textOver,lbcScoreg));
			readyJew0.transform.DOMove(ready0.transform.position,.2f);
			readyJew0.transform.DOScale(Vector3.one,.2f);
			//				readyTween2 = HOTween.To (readyJew0.transform, .2f, new TweenParms ().Prop ("localScale", new Vector3(1f,1f,1), false));
			//				}catch(UnityException e){
			//					
			//					readyJew0.transform.position = ready0.transform.position;
			//					readyJew0.transform.localScale = new Vector3(1,1,1);
			//				}
			
			// now create a preveiew
			
			int trnd  = getRnd();
			//				readyJew0.GetComponent<SpriteRenderer> ().enabled = true;
			//				
			
			tJewrey = Resources.Load("j" + trnd + "_" + GameData.mapType) as GameObject;
			
			
			
			
			previewJew = Instantiate (tJewrey, preview.transform.position, Quaternion.identity) as GameObject;
			previewJew.transform.localScale = new Vector3(.5f,.5f,1);
			cPreviewNo = trnd;
			previewJew.SetActive(false);
			StartCoroutine("showPreview",previewJew);
			
			cJew = null;	
			
			
		}
		//		}
		
		
	}
	
	int getRnd(){
		int trnd = (int)Random.Range (1, 100);	
		//		while (previewJew == null) {
		if(trnd < 30){
			trnd = 1;
		}else if(trnd < 50){
			trnd = 2;
		}else if(trnd < 60){
			GameObject[] nmonsters = GameObject.FindGameObjectsWithTag("monster");
			trnd = 1001;
			for(int i = 0;i< nmonsters.Length;i++){
				int trnd2 = (int)Random.Range(0,3);
				if(trnd2 == 0){
					trnd = 1;
					break;
				}
			}

		}else if(trnd < 63){
			trnd = (int)Random.Range(3,6);
		}else if(trnd < 64){
			trnd = (int)Random.Range(101,103);
		}else {
			trnd = 1;
		}
	

//		trnd = (int)Random.Range(3,6);

//	trnd = 7;//test house

//		int trnd2 = (int)Random.Range (1, 100);	
//		if (trnd2 < 30) {
//			trnd = 1001;		
//		}

		if (GameData.isTutorial) {
			if(tutorStep < 10){
				trnd = 1001;
			}
		}






//		if(isCrazy > 0){
//			trnd =  (int)Random.Range(2,5);
//		}
		//			trnd = 12;//temp
		return trnd;
	}
	
	void setTutorText(){
		switch (tutorStep) {
		case 1:
			if(lang == "TIP_CN"){
				tutorContext.text = "欢迎观看入门教程。\n 右上方框中指示您的当前物品。\n当前您选择的是小禾苗。\n现在请点击指示位置。\n(屏幕其他区域暂时已锁定)\n";
			}else if(lang == "en"){
				tutorContext.text = "Welcome to the quick tutorial. \n The frames on the top of screen \nshows your current item.\nCurrent choose is seedlings.\nNow touch the position \nwhere the finger is.\n(Other places were locked now)\n";
			}
			break;
		case 2:
			if(lang == "TIP_CN"){
				tutorContext.text = "再次点击该位置。\n你能发现当前植物被种植在了地面上后,\n三个临近的相同植物合成了一棵新的植物。\n";
			}else if(lang == "en"){
				tutorContext.text = "Touch the place again to confirm.\n After doing this.\nYou would see 3 same plants \nnearby combined together \nand upgrade to a new one.";
			}
			break;
		case 3:
			if(lang == "TIP_CN"){
				tutorContext.text = "当前作物变成了小叶藤，\n请按照指示放在这里。\n";
			}else if(lang == "en"){
				tutorContext.text = "Now touch here.\n The current choose is \na level 2 plant. \nPut it where the finger is.";
			}
			break;
		case 4:
			if(lang == "TIP_CN"){
				tutorContext.text = "再次点击放下。\n看看能合成出什么新鲜玩意儿。\n";
			}else if(lang == "en"){
				tutorContext.text = "Touch again to settle down. \nSee what new thing would \nbe created.";
			}
			break;
		case 5:
			if(lang == "TIP_CN"){
				tutorContext.text = "现在您的当前对象是一个小动物。\n按照指示点击这里。\n";
			}else if(lang == "en"){
				tutorContext.text = "Now you are holding an animal.\n Touch the screen as follows.";
			}

			break;
		case 6:
			if(lang == "TIP_CN"){
				tutorContext.text = "现在再次点击确认放下。\n";
			}else if(lang == "en"){
				tutorContext.text = "Now touch again.\n";
			}
			break;
		case 7:
			if(lang == "TIP_CN"){
				tutorContext.text = "您发现刚放下的动物自己走动了,\n现在这里又能放东西了。\n";
			}else if(lang == "en"){
				tutorContext.text = "You found the animal has\n walked a step. \n Now this place is empty again.";
			}
			break;
		case 8:
			if(lang == "TIP_CN"){
				tutorContext.text = "现在再次点击确定放下\n再在这里放下一个小动物会怎样呢？\n";
			}else if(lang == "en"){
				tutorContext.text = "Touch again to confirm. \n If we drop another animal here. \nWhat would happen then?";
			}
			break;
		case 9:
			if(lang == "TIP_CN"){
				tutorContext.text = "捣乱的动物已经无路,变成了小坟墓。\n小坟墓能合成大坟墓,然后又能合出宝箱哦。\n游戏就是不断的合成各种东西。简单不?\n(点击屏幕中央继续...)";
			}else if(lang == "en"){
				tutorContext.text = "Animals turned into tombs.\n They die because they\n have no way to move. \nSmall tombs can be combined\n into a big one. \nThen would be tresure boxes.\n The game is composing\n variety of things \ncontinuous. Quite easy,huh? \n (Touch screen to continue...)";
			}
			break;

		}
	}


	void showScore(string tscore,Vector3 pos,int type = 0){
		
		if(type < 2){
			int tscore1 = int.Parse (tscore);
			if (tscore1 > 3) {
				tscore1 = cCombineResult * tscore1;
			}
		}
		GameObject lbcScoreg = null;
		if (type == 0) {
			//is score,not message
			lbcScore0.text = "+" + tscore;
			lbcScoreg = lbcScoreg0;
			GameData.getInstance().cScore += int.Parse(tscore);
		} else if (type == 1) {
			//engery
			lbcScore1.text = "+" + tscore;	
			lbcScoreg = lbcScoreg1;
		} else if (type == 2) {
			//message
			lbcScore2.text = tscore;	
			lbcScoreg = lbcScoreg2;
		}
		Transform tparent = lbcScoreg.transform.parent;
		lbcScoreg = Instantiate (lbcScoreg, pos, Quaternion.identity) as GameObject;
		lbcScoreg.transform.parent = tparent;
		lbcScoreg.transform.localScale = new Vector3 (lbcScoreg.transform.localScale.x / 70, lbcScoreg.transform.localScale.y / 70, lbcScoreg.transform.localScale.z);
		//		HOTween.To (lbcScoreg.transform, 1.2f, new TweenParms ().Prop ("position", new Vector3 (0, .1f, 0), true));//.OnComplete(textOver,lbcScoreg));
		lbcScoreg.transform.DOMove (new Vector3 (lbcScoreg.transform.position.x, lbcScoreg.transform.position.y+.1f, 0), 1.2f);
		lb_scoreTxt.text = GameData.getInstance ().cScore.ToString ();
		Destroy (lbcScoreg, 1.3f);
	}
	

	
	
	IEnumerator showPreview(GameObject tjew){
		yield return new WaitForSeconds (.2f);
		if (tjew != null) {
			tjew.SetActive(true);	
		}
	}
	
	void generateSpecial(int itemNo){
		GameObject tjew = Resources.Load ("j" + itemNo + "_" + GameData.mapType) as GameObject;
		tjew = Instantiate (tjew, ready0.transform.position, Quaternion.identity) as GameObject;
		Destroy (readyJew0);
		
		
		readyJew0 = tjew;
		cJewNo = itemNo;
		
		GameObject tExplodeAnim = Instantiate (explodeAnim, ready0.transform.position, Quaternion.identity) as GameObject;
		tExplodeAnim.name = "texplode";
		Destroy (tExplodeAnim, 1);
		syncCJew ();
	}
	
	void checkMonster(){
		GameObject[] allMonster = GameObject.FindGameObjectsWithTag("monster");
		foreach (GameObject tmonster in allMonster) {
			if(tmonster != null && tmonster.tag == "monster"){//after each check ,the tag maybe removed
				string[] tname = tmonster.name.Split ("_"[0]);
				int tx =int.Parse(tname [1]);
				int ty = int.Parse(tname [2]);
				checkCombine(tx,ty,mapData[tx][ty],true); 
				//combineJews(tmonster);
				GameObject newTomb = null;
				int cMonsterNo = 0;
				//turn all to tomb,not combine it,after all turned,check the first tomb to combine
					foreach(GameObject tm in combineObjects){//maybe < 3
						if(tm != null && tm.tag != "Untagged"){
							tname = tm.name.Split ("_"[0]);
							tx =int.Parse(tname [1]);
							ty = int.Parse(tname [2]);

							//ingore something may have been changed into not a monster(unkonwn,not well code)
							if(mapData[tx][ty] < 1000)continue;
							cMonsterNo = mapData[tx][ty] ;
							
							GameObject ttomb = Resources.Load ("j" + 200 + "_" + GameData.mapType) as GameObject;
							ttomb = Instantiate (ttomb, tm.transform.position, Quaternion.identity) as GameObject;
							ttomb.transform.position = setPos(ttomb,tx,ty,true);//correction postion while in high speed;
							ttomb.transform.parent = container.transform;
							ttomb.name = tm.name;
							ttomb.tag = "jew";
							
							if(newTomb == null){
								newTomb = ttomb;
							}

						
							mapData[tx][ty] = 200;
							
							createAnGrid(tx,ty);
							
							
							DestroyImmediate(tm);
							
							//add tomb
							GameData.getInstance().addJewNo(200);
							
						}
					}
					//add kill
					if(cMonsterNo >= 1000){
						GameData.getInstance().addKill(cMonsterNo,combineObjects.Count);
					}
					combineObjects.Clear ();
					cCombineResult = 0;



				//now check new tomb combine
				
				
				if(newTomb!= null){
					tname = newTomb.name.Split ("_"[0]);
					tx =int.Parse(tname [1]);
					ty = int.Parse(tname [2]);
					checkCombine(tx,ty,mapData[tx][ty],true);
					
					if(combineObjects.Count >= 3){
						
						//only create result,the old is remove automatically
						GameObject tresultjew = Resources.Load ("j" + cCombineResult + "_" + GameData.mapType) as GameObject;
						tresultjew = Instantiate (tresultjew, newTomb.transform.position, Quaternion.identity) as GameObject;
						tresultjew.transform.position = setPos(tresultjew,tx,ty,true);//correction postion while in high speed;
						tresultjew.transform.parent = container.transform;
						
						tresultjew.tag = "jew";
						
						mapData[tx][ty] = cCombineResult; 
						
						//add tomb result
						GameData.getInstance().addJewNo(cCombineResult);

						
						combineJews(newTomb);
						tresultjew.name = newTomb.name;
						Jew jewc = tresultjew.GetComponent<Jew>();
						if(jewc)jewc.delayShow();
						createAnGrid(tx,ty);
						
						
						combineObjects.Clear ();
						cCombineResult = 0;
						//axis correction
						Vector3 tpos = new Vector3(newTomb.transform.position.x/Camera.main.orthographicSize - .1f,newTomb.transform.position.y/Camera.main.orthographicSize,0);
						showScore(combineScore.ToString(),tpos);
					}
//					
//					
				}
				
				//now check new tomb end
				
			}//for each !null

		}//for each
		cJew = null;
		cBlock = "";
		refreshEage();
		stopZooms();
	}

	
	Dictionary<string,int> checkedDick;
	
	List<GameObject>combineObjects;
	int cCombineResult = 0;
	int combineScore = 0;
	int[] cCombinedJews;
	
	void checkCombine(int xx,int yy,int isSpecial = -1,bool isAutoCheck = false){
		int cSpecify = isSpecial;
		combineScore = 0;
		int ori = 0;
		if (cSpecify == -1) {
			ori	= cJewNo;//mapData [xx] [yy];
		} else {
			ori = cSpecify;

		}
		checkedDick = new Dictionary<string,int > ();
		cCombinedJews = new int[2000];
		
		
		
		wait4check = new List<int[]> ();
		stopZooms ();
		//need use for stop zoom.so clear it after
		combineObjects = new List<GameObject> ();
		List<GameObject> tCombineObjects;//just record the same,if <3 clear
		
		GameObject orijew = GameObject.Find ("jew_" + xx + "_" + yy);	
		bool isAllFit = false;
		if (ori == 101) {
			ori = 1;
			isAllFit = true;
		}
		int max;//

		if (ori <= maxN) {
			max = maxN;	

		}else{
			max = ori+5;
			if(max < 1000){
				max = 202;
			}
		}
		bool alreadyhas1Combine = false;
		while (ori < max){//12 can't combine
			tCombineObjects = new List<GameObject> ();
			
			check4 (xx, yy, ori);
			bool canCombine = false;
			while (wait4check!=null && wait4check.Count > 0) {
				canCombine = true;
				int txx = wait4check [0] [0];
				int tyy = wait4check [0] [1];

				int tPosType = mapData [txx] [tyy];
				check4 (txx, tyy, tPosType);



				wait4check.RemoveAt (0);
				
				GameObject tjew = GameObject.Find ("jew_" + txx + "_" + tyy);
				tCombineObjects.Add (tjew);
				
				
			}
			
			if (canCombine || cSpecify != -1) {
				
				tCombineObjects.Add (orijew);
				
			}





			int minCombineReport = 3;
			if(cSpecify != -1)minCombineReport = 1;
			//if is check monster (1 or 2 numbers) dead combination also should be reported
			if (tCombineObjects.Count >= minCombineReport) {
				foreach(GameObject tjew in tCombineObjects){
					if(tjew!=null){
						string[] tname = tjew.name.Split ("_"[0]);
						int tjewPosX =int.Parse(tname [1]);
						int tjewPosY = int.Parse(tname [2]);
						bool isdead = checkDead(tjewPosX,tjewPosY,mapData[tjewPosX][tjewPosY]);
						if(isdead){
							if(alreadyhas1Combine && tCombineObjects.Count < 3){
								//if already has one combine and the !!combo!! more has only 1 or 2 addon won't really cause combo
								//for exp. a dead monster with 2 200 tomb and 1 201 tomb should not cause a combo
							}else{
								combineObjects.Add(tjew);
							}
							
							cCombinedJews[ori]++; 
						}else{
							combineObjects = new List<GameObject>();
							//if another check if after this ,the clear is useless.So must break for
							return;
						}
					}
				}

				if(tCombineObjects.Count < 3)return;
				//combine score 100 grade 1 200 grade 2,then x n

				int scorebase = ori;
				if(scorebase >= 200){
					scorebase = scorebase - 200 +1;
				}

				combineScore+=scorebase*100*tCombineObjects.Count;
				
				
				
				
				
				if(ori == 1001){//
					ori = 200;
					max = 202;
				}
				
				ori++;
				//reopen this node to check; continue check
				checkedDick[xx + "_" + yy] = 0;
				
				cCombineResult = ori;

				alreadyhas1Combine = true;



			}else{
				//not found answer(if all fit can check next round.if normal jew,end)
				if (isAllFit) {//all fit jewley,continue test;
					if(combineObjects.Count < 3){
						//have not found any combine yet
						ori++;
						//reopen this node to check;
						checkedDick[xx + "_" + yy] = 0;


						//check normal over,conitue check special

						if(ori == maxN && combineObjects.Count < 3){
							max = 202;
							ori = 200;
						}
						
					}else{
						//already found one answer
						break;
					}
					
					
				}else{
					break;
				}
				
			}
			



			
			
		}//while
		
		if ((combineObjects != null) && combineObjects.Count >= 3) {
			foreach (GameObject tjew in combineObjects) {
				if (tjew){
					Jew tjewc = tjew.GetComponent<Jew> ();
					if(tjewc !=null)
						if(!isAutoCheck){
						//auto check is quick only show ends ,show need not show zoom
							tjewc.setZoom (true);
					}
				}
			}
			
			
			
		} else {
			//self always zooming;
			Jew tjewc = orijew.GetComponent<Jew> ();
			if(tjewc != null)
			if(!isAutoCheck){
				tjewc.setZoom (true);
			}
		}
	}
	
	
	
	void stopZooms(){
		if (combineObjects != null) {
			
			foreach (GameObject tjew in combineObjects) {
				if(tjew!=null){
					Jew tjewc = tjew.GetComponent<Jew> ();
					if(tjewc != null)
						tjewc.setZoom (false);
				}
			}
			
			
		}
	}
	
	void gameOver(){
		GameObject gameoverobj = GameObject.Find("gameover");
		gameoverobj.transform.position = Vector3.zero;
		gameoverobj.transform.localScale = new Vector3 (.5f, .5f, .5f);
		//		HOTween.To (gameoverobj.transform, 2f, new TweenParms ().Prop ("localScale", Vector3.one, false).Ease(EaseType.EaseOutElastic).OnComplete(gameovered));
		gameoverobj.transform.DOScale (new Vector3(.75f,.75f,.75f), 2f).SetEase(Ease.OutElastic).OnComplete (gameovered);
		GameData.getInstance ().isFail = true;
		
		StartCoroutine("waitlastjewadded");
		//		GameManager.getInstance ().showInterestitial ();
		GameManager.getInstance().playSfx("gameover");
		
	}
	
	IEnumerator waitlastjewadded(){
		yield return new WaitForSeconds (.1f);
		panelScoreBoard.SetActive (true);
		panelScoreBoard.GetComponent<PanelScoreBoard> ().refreshView ();
		//clear data
		
		GameData.getInstance ().clearGame ();
		if (testmode) {
			Application.LoadLevel(Application.loadedLevelName);		
		}
	}
	
	void gameovered(){
		panelScoreBoard.SetActive (true);
		
		
	}
	
	int combineJews(GameObject desJew_ = null){
		int combined = 0;
		if ((combineObjects != null) && combineObjects.Count >= 3) {
			if(cCombineResult <= 2){
				GameManager.getInstance().playSfx("level1");
			}else if(cCombineResult <= 4){
				GameManager.getInstance().playSfx("level3");
			}else if(cCombineResult <= maxN){
				GameManager.getInstance().playSfx("level4");			
			}else{//tomb
				GameManager.getInstance().playSfx("level3");
			}
			GameObject desjew = cJew;
			if(desJew_ != null)desjew = desJew_;
			foreach (GameObject tjew in combineObjects) {
				if (tjew){
					string[] tjewParams = tjew.name.Split ("_"[0]);
					int tjewPosX =int.Parse(tjewParams [1]);
					int tjewPosY = int.Parse(tjewParams [2]);
	
					tjew.BroadcastMessage("stopMove",SendMessageOptions.DontRequireReceiver);
					if(desjew.transform.position == tjew.transform.position){
						//combine to self,actually not move,show a float up action
						tjew.transform.DOMove(desjew.transform.position+new Vector3(0,.5f,0), 1f);
						SpriteRenderer tsp = tjew.GetComponent<SpriteRenderer>();
						if(tsp){
							tsp.color = new Color(1,1,1,.5f);
							tsp.sortingOrder = 1000;
						}
						Destroy(tjew,.5f);
						mapData [tjewPosX] [tjewPosY] = cCombineResult;
					}else{
						tjew.transform.DOMove(desjew.transform.position, .2f).SetEase(Ease.InBack).SetLoops(1);
						Destroy(tjew,.2f);
					}
					
					//clear data immidiently;

					if (tjew.name != desjew.name) {
						//not clear combine position's data;
						mapData [tjewPosX] [tjewPosY] = 0;
					}
					tjew.tag = "Untagged";
					removeCGrid (tjewPosX,tjewPosY);
				}
			}
			//			GameObject cCombineAnim;
			//			if(isCrazy > 0){
			//				cCombineAnim = GameObject.Instantiate(combineAnim2,desjew.transform.position,Quaternion.identity) as GameObject;
			//			}else{
			//				cCombineAnim = GameObject.Instantiate(combineAnim,desjew.transform.position,Quaternion.identity) as GameObject;
			//			}
			//			StartCoroutine("combineAnimOver",cCombineAnim);
			combined = combineObjects.Count;
			//			Destroy(cCombineAnim,1);
		}
		combineObjects = new List<GameObject> ();
		return combined;
	}
	
	
	

	
	List<int[]> wait4check;
	void check4(int xx,int yy,int type){
		//check 4 directions
		int tdicValue = 0;
		checkedDick.TryGetValue(xx + "_" + yy,out tdicValue);
		if (tdicValue != 0)
			return;
		
		
		//check up;
		if (yy - 1 >= 0) {
			string tdicname = xx + "_" +(yy - 1).ToString();
			tdicValue = 0;
			checkedDick.TryGetValue(tdicname,out tdicValue);
			if (tdicValue == 0) {
				
				int up = mapData [xx] [yy - 1];
				if (up == type) {
				
				
						int[] trightPos = {xx,yy-1};
						wait4check.Add (trightPos);

					
					//					print ("up detect");
				}
			}
		}
		//check down
		if (yy + 1 <= 5) {
			string tdicname = xx + "_" +(yy + 1).ToString();
			tdicValue = 0;
			checkedDick.TryGetValue(tdicname,out tdicValue);
			if (tdicValue == 0) {
				
				int down = mapData [xx] [yy + 1];
				if (down == type) {


						int[] trightPos = {xx,yy+1};
						wait4check.Add (trightPos);

					//					print ("down detect");
				}
			}
		}
		
		//check left
		if (xx - 1 >= 0) {
			string tdicname = (xx-1).ToString() + "_" +yy;
			tdicValue = 0;
			checkedDick.TryGetValue(tdicname,out tdicValue);
			if (tdicValue == 0) {
				
				int left = mapData [xx-1] [yy];
				if (left == type) {
				
						int[] trightPos = {xx-1,yy};
						wait4check.Add (trightPos);

					//					print ("left detect");
				}
			}
		}
		
		//check right
		if (xx + 1 <= 5) {
			string tdicname = (xx+1).ToString() + "_" +yy;
			tdicValue = 0;
			checkedDick.TryGetValue(tdicname,out tdicValue);
			if (tdicValue == 0) {
				
				int right = mapData [xx+1] [yy];
				if (right == type) {
					bool tIsDead = checkDead(xx+1,yy,type);

						int[] trightPos = {xx+1,yy};
						wait4check.Add (trightPos);

					//					print ("right detect");
				}
			}
		}
		
		checkedDick [xx + "_" + yy] = 1;
	}
	
	
	bool checkDead(int xx,int yy,int type){
		bool isdead = true;
		if (type >= 1000) {//only check monsters
			if ((xx > 0 && mapData [xx - 1] [yy] == 0) || (xx < 5 && mapData [xx + 1] [yy] == 0) ||
			    (yy > 0 && mapData [xx] [yy - 1] == 0) || (yy < 5 && mapData [xx] [yy + 1] == 0)) {
				
				isdead = false;
			}
		} 
		return isdead;
	}
	
	public Vector3 setPos(GameObject g,int xx,int yy,bool normal = false){
		float toffsetX = (gridwidth - .64f)/2+.64f/2;
		float toffsetY = (gridheight - .64f)/2+.64f/2;
		
		cameraOffstY = bg.transform.position.y;
		Vector3 jpos = new Vector3((xx-6)*gridwidth+gridwidth*3,-gridheight*yy+gridheight*3+cameraOffstY,0) + new Vector3(toffsetX,toffsetY,0);
		if (!normal) {
			//		g.transform.position = jpos;
			g.name = "jew_" + xx + "_" + yy;
			cBlock = "";
		}
		return jpos;
	}
	
}
