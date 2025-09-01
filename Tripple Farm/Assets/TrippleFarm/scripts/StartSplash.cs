using UnityEngine;
using System.Collections;
//using MadLevelManager;

public class StartSplash : MonoBehaviour {

	// Use this for initialization
	void Start () {
		DontDestroyOnLoad(gameObject);
//		PlayerPrefs.DeleteAll();
//		MadLevelProfile.Reset ();
//		bool istrial = UnityPluginForWindowsPhone.Class1.SwitchTrialMode();//comment this when on real version.
//		bool istrial = UnityPluginForWindowsPhone.Class1.IsTrial;//use this for real version.
		if(Application.platform != RuntimePlatform.WP8Player)
		{
//			istrial = false;//no trial no other device
		}
		
//		GameData.isTrial = istrial;
		
		Application.LoadLevel("mainMenu");
	}



}
