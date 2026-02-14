using UnityEngine;
using Shapes;

namespace VRCatBath.UI
{
    [ExecuteInEditMode]
    public class StatBar : MonoBehaviour
    {

        public Disc BackgroundBar;
        public Disc ValueBar;
        public GameObject Thumb;
        public ParticleSystem ThumbEffect;
        public float Radius = 0.12f;
        public float Thickness = 0.02f;
        public float AngleStart = 45f;
        public float AngleEnd = 135f;
        [ColorUsageAttribute(true, true)] public Color ColorStart = Color.blue;
        
        [ColorUsageAttribute(true, true)] public Color ColorEnd = Color.red;
        [SerializeField] protected float targetValue = 0f;
        public float Max = 100f;
        public float Min = 0f;

        protected float currentValue;

        public float TargetValue
        {
            get
            {
                return targetValue;
            }
            set
            {
                targetValue = value;
            }
        }

        protected void Start()
        {
            UpdateStatBar(targetValue);
        }


        protected void Update()
        {
            currentValue = Mathf.Lerp(currentValue, targetValue, 10f * Time.deltaTime);
            UpdateStatBar(currentValue);
            if(currentValue == Max){
                if(ThumbEffect != null){
                    ThumbEffect.Play();
                }
            }
        }
        

        protected void UpdateStatBar(float value)
        {
            BackgroundBar.Radius = Radius;
            BackgroundBar.Thickness = Thickness;
            ValueBar.Radius = Radius;
            ValueBar.Thickness = Thickness * 0.75f;
            BackgroundBar.AngRadiansStart = Mathf.PI * AngleStart / 180f;
            BackgroundBar.AngRadiansEnd = Mathf.PI * AngleEnd / 180f;
            float percent = Mathf.InverseLerp(Min, Max, value);
            Color currentColor = Color.Lerp(ColorStart, ColorEnd, percent);
            ValueBar.ColorStart = ColorStart;
            ValueBar.ColorEnd = currentColor;
            float angleRadiansStart = Mathf.PI * AngleStart / 180f;
            float angleRadiansCurrent = Mathf.Lerp(AngleStart, AngleEnd, percent) * Mathf.PI / 180f;
            ValueBar.AngRadiansStart = angleRadiansStart;
            ValueBar.AngRadiansEnd = angleRadiansCurrent;
            Vector3 thumbPos = Thumb.transform.localPosition;
            thumbPos.x = Mathf.Cos(angleRadiansCurrent) * Radius;
            thumbPos.y = Mathf.Sin(angleRadiansCurrent) * Radius;
            Thumb.transform.localPosition = thumbPos;
        }

    }

}