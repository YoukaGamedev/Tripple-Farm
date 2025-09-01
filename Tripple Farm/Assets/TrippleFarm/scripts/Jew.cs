using UnityEngine;
using System.Collections;
using DG.Tweening;
public class Jew : MonoBehaviour {
	
	// Use this for initialization
	SpriteRenderer sp;

	void Start () {
//		playZoom ();

	}
	
	// Update is called once per frame
	void Update () {

	}
	
	Sequence mySeq;

	public void playZoom(){
		if (stoped) {
//			mySeq = new Sequence ();
//			mySeq.Append (HOTween.To (transform, .5f, new TweenParms ().Prop ("localScale", new Vector3 (.7f, .7f, 1), false).Ease (EaseType.Linear)));
//			mySeq.Append (HOTween.To (transform, .5f, new TweenParms ().Prop ("localScale", new Vector3 (1f, 1f, 1), false).Ease (EaseType.Linear).OnComplete (zoomOver)));
//			mySeq.Play ();
			mySeq = DOTween.Sequence();
			mySeq.Append(transform.DOScale(new Vector3(.7f,.7f,1),.5f).SetEase(Ease.Linear));
			mySeq.Append(transform.DOScale(new Vector3(1,1,1),.5f).SetEase(Ease.Linear).OnComplete(zoomOver));

			stoped = false;
		}
	}
	bool isZoom = false;
	bool stoped = true;
	void zoomOver(){
		stoped = true;		
		if (isZoom) {
			playZoom();
		}
		
	}
	
	public void setZoom(bool _isZoom){
		isZoom = _isZoom;
		if(mySeq!=null)mySeq.Complete ();
		if (isZoom) {
			playZoom();
		}
	}

	public void delayShow(){
		setZoom (false);
		sp = GetComponent<SpriteRenderer> ();
		sp.enabled = false;
		StartCoroutine("showme");
	}
	IEnumerator showme(){
		yield return new WaitForSeconds(.2f);
		sp.enabled = true;
	}
}
