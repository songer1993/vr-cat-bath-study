using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VRCatBath.Common
{

    public class SimpleTimer : MonoBehaviour
    {
        [SerializeField] protected bool startOnAwake = false;
        [SerializeField] protected float duration = 60f;

        public UnityEvent onTimeStart;
        public UnityEvent onTimeOver;

        public float Duration
        {
            get
            {
                return duration;
            }
            set
            {
                duration = value;
                ClearTimer();
            }
        }

        protected float _timer = 0f;
        protected bool _counting = false;
        protected float _remaining = 0f;

        public void SetAndStartTimer(int inputTime)
        {
            duration = inputTime;
            StartTimer();
        }

        public void StartTimer()
        {
            _counting = true;
            ClearTimer();
        }

        public void StopTimer()
        {
            _counting = false;
            ClearTimer();
        }

        public void ClearTimer()
        {
            _timer = 0f;
            _remaining = duration - _timer;
        }

        protected void Start()
        {
            if (startOnAwake)
            {
                StartTimer();
            }
        }

        protected void Update()
        {
            if (Input.GetKeyDown(KeyCode.T))
            {
                if (_counting)
                {
                    StopTimer();
                }
                else
                {
                    StartTimer();
                }
            }
            if (_counting)
            {
                if (_remaining == duration)
                {
                    onTimeStart.Invoke();
                }
                // seconds in float
                _timer += Time.deltaTime;
                // turn seconds in float to int
                int pastSeconds = Convert.ToInt32(_timer % 60f);
                _remaining = duration - pastSeconds;
                if (_remaining == 0)
                {
                    StopTimer();
                    onTimeOver.Invoke();
                }
            }
        }

        protected void OnValidate()
        {
            Duration = duration;
        }
    }

}
