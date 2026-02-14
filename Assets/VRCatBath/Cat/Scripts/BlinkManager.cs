using UnityEngine;
using System.Collections;
using UnityEngine.Events;

namespace Cat{
    public class BlinkManager : MonoBehaviour {

        public UnityEvent onBlinkStart = new UnityEvent();
        public UnityEvent onBlinkEnd = new UnityEvent();
        public float blinkProbability = 0.05f;
        private float swp;
        private float ctime = 0;
        private float change = 0.1f;
        protected bool blinkEnabled = true;
        
        public void DisableBlink(bool disabled){
            blinkEnabled = !disabled;
            //Debug.Log($"Disable Blink: {disabled}");
            //onBlinkEnd.Invoke();
        }

        public void EnableBlink(){
            blinkEnabled = true;
            //Debug.Log("Enable Blink");
        }

        public void DisableBlink(){
            blinkEnabled = false;
            //Debug.Log("Disable Blink");
            //onBlinkEnd.Invoke();
        }

        protected void Update () {
            if(blinkEnabled){
                if (ctime < change){
                    ctime += Time.deltaTime;
                }else{
                    swp = Random.Range(0f,1f);
                    if (swp <= blinkProbability) {
                        onBlinkStart.Invoke();
                    } else {
                        onBlinkEnd.Invoke();
                    }
                    ctime =0;
                }
            }
        }
    }
}
