using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Shapes;
using Pixelplacement;


namespace VRCatBath.UI
{
    [RequireComponent(typeof(Disc))]
    public class FlashingDisc : MonoBehaviour
    {

        [SerializeField] public Disc disc;
        [SerializeField][ColorUsageAttribute(true, true)] protected Color flashingColor = Color.white;
        [SerializeField] protected float flashingPeriod = 0.1f;

        protected float timer = 0f;

        protected void Start(){
            disc = GetComponent<Disc>();
        }
        protected void Update()
        {
            timer += Time.deltaTime;
            if (timer >= flashingPeriod/2f)
            {
                disc.Color = Color.clear;
            }
            if (timer >= flashingPeriod)
            {
                disc.Color = flashingColor;
                timer = 0f;
            }

        }

    }

}
