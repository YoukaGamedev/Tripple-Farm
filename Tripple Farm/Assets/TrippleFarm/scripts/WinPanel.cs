using UnityEngine;
using System.Collections;

public class WinPanel : MonoBehaviour {
	
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}
	//	public delegate void PanelChangedEventHandler();
	//	public event PanelChangedEventHandler showPanel;
	bool isShowed;
	bool canShow = true;
	//continue
//	public void OnContinueEventHandler( dfControl control, dfMouseEventArgs mouseEvent )
//	{
//		GameManager.getInstance ().playSfx ("click");
//		showHidePanel ();
//
//		if (GameData.getInstance ().cLevel < GameData.totalLevel-1) {
//			GameData.getInstance ().cLevel++;
//		} else {
//			GameData.getInstance ().cLevel = 0;	
//		}
//
//
//		Application.LoadLevel ("Game");
//	}
//	
//	public void OnRetryEventHandler( dfControl control, dfMouseEventArgs mouseEvent )
//	{
//		GameManager.getInstance ().playSfx ("click");
//		showHidePanel ();
//		Application.LoadLevel ("Game");
//	}
//	public dfTweenVector3 showTween;
//	public dfTweenVector3 hideTween;
//	public dfTweenFloat FadeInTween;
//	public dfTweenFloat FadeOutTween;
//	public void OnShowCompleted( dfTweenPlayableBase sender )
//	{
//		// Add event handler code here
//		//		print ("showOver");
//		isShowed = true;
//		canShow = true;
//	}
//	
//	public void OnHideCompleted( dfTweenPlayableBase sender )
//	{
//		//		print ("hideOver");	
//		isShowed = false;
//		canShow = true;
//		GameObject.Find ("btnRetryB").GetComponent<dfButton> ().Enable();
//	}
//	
//	
//	public void showHidePanel(int nStarGet = 0){
//		if (!canShow)
//			return;
//		
//		// Add event handler code here
//		if (!isShowed) {
//			if (showTween) {
//				showTween.Play ();
//				GameObject.Find ("btnRetryB").GetComponent<dfButton> ().Disable ();
//				canShow = false;
//				
//				GameObject starScore = gameObject.transform.Find("star"+nStarGet.ToString()).gameObject;
//				starScore.GetComponent<dfSprite>().IsVisible = true;
//				
//			}
//			if(FadeOutTween)FadeOutTween.Play();
//		} else {
//			if (hideTween) {
//				hideTween.Play();
//				canShow = false;
//			}		
//			if(FadeInTween)FadeInTween.Play();
//		}
//	}
}
 