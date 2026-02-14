using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


namespace VRCatBath.UI
{
    public class CatThoughts : MonoBehaviour
    {
        public SpeechAndThought sat;
        public string[] thoughts;
        public UnityEvent onFiniteSetComplete = new UnityEvent();

        protected int currentIndex = 0;

        protected void Start()
        {
            if (sat == null)
            {
                sat = GetComponentInChildren<SpeechAndThought>();
            }
        }

        public void Bubble(string thought)
        {
            sat.NewBubble(false, thought);
        }


        public void BubbleNextThoughtInFiniteSet()
        {
            if(currentIndex >= thoughts.Length)
            {
                onFiniteSetComplete.Invoke();
            }else{
                sat.NewBubble(false, thoughts[currentIndex]);
                currentIndex++;
            }
        }

        public void BubbleNextThoughtWithLikelihood(float likelihood)
        {
            if (Random.Range(0f, 1f) <= likelihood)
            {
                sat.NewBubble(false, thoughts[currentIndex]);
                currentIndex++;
                if(currentIndex >= thoughts.Length)
                {
                    currentIndex = 0;
                }
            }
        }

        public void BubbleRandomThoughtWithLikelihood(float likelihood)
        {
            if (Random.Range(0f, 1f) <= likelihood)
            {
                sat.NewBubble(false, thoughts[Random.Range(0, thoughts.Length-1)]);
            }
        }

    }

}
