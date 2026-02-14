using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class handGestures : MonoBehaviour {
	[SerializeField] protected Animator _handAnimator;
	[SerializeField] protected int _handGestureNo1;
	[SerializeField] protected int _handGestureNo2;
	[SerializeField] protected float playPeriod = 0.1f;


	public int handGestureNo1
    {
        get { return _handGestureNo1; }
        set { _handGestureNo1 = value; }
	}

	public int handGestureNo2
	{
		get { return _handGestureNo2; }
		set { _handGestureNo2 = value; }
	}
	// Use this for initialization
	void Start () {
		_handAnimator = GetComponentInChildren<Animator>();
	}
	
	protected float timer = 0f;

	protected void Update()
	{
		timer += Time.deltaTime;
		if (timer >= playPeriod)
		{
			_handAnimator.SetInteger("handStatus", _handGestureNo2);
		}
		if (timer >= 2f * playPeriod)
		{
			_handAnimator.SetInteger("handStatus", _handGestureNo1);
			timer = 0f;
		}

	}
}
