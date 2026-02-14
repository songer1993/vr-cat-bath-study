using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Shapes;
using Pixelplacement;


namespace VRCatBath.UI
{
    [ExecuteInEditMode]
    public class StrengthBar : DisplayObject
    {
        public Line BackgroundBar;
        public Line ValueBar;
        public ValuePointer[] ThresholdBars;
        public float Length = 0.12f;
        public float Thickness = 0.02f;
        public Color BackgroundColor = new Color(0f, 0f, 0f, 0.1f);
        public Color ThresholdColor = Color.red;
        public Color ColorStart = Color.white;
        public Color ColorEnd = Color.green;
        [SerializeField] protected float targetValue = 0f;
        public Vector2 Range;
        public Vector2 Thresholds;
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


        protected void OnValidate()
        {
            TargetValue = targetValue;
        }

        // Start is called before the first frame update
        protected void Start()
        {
            //UpdateSliderShape();
            UpdateSliderValue(targetValue);
        }


        protected void Update()
        {

            currentValue = Mathf.Lerp(currentValue, targetValue, 10f * Time.deltaTime);
            UpdateSliderValue(currentValue);
          
        }

        protected void UpdateSliderValue(float value)
        {
            BackgroundBar.Start = Vector3.zero;
            BackgroundBar.End = new Vector3(Length, 0f, 0f);
            BackgroundBar.Thickness = Thickness;
            BackgroundBar.Color = BackgroundColor;
            ThresholdBars[0].Length = 0.9f* Thickness;
            ThresholdBars[1].Length = 0.9f*Thickness;
            ThresholdBars[0].LineColor = ThresholdColor;
            ThresholdBars[1].LineColor = ThresholdColor;
            ThresholdBars[0].Show();
            ThresholdBars[1].Show();
            ValueBar.Thickness = 0.9f * Thickness;

            float percent = Mathf.InverseLerp(Range[0], Range[1], value);
            Color currentColor;
            if(value > Thresholds[1])
            {
                currentColor = Color.Lerp(ColorStart, ThresholdColor, percent);
            }
            else
            {
                currentColor = Color.Lerp(ColorStart, ColorEnd, percent);

            }
            ValueBar.ColorStart = ColorStart;
            ValueBar.ColorEnd = currentColor;
            ValueBar.Start = Vector3.zero;
            ValueBar.End = new Vector3(percent * Length, 0f, 0f);
            float lowPosX = Mathf.InverseLerp(Range[0], Range[1], Thresholds[0]) * Length;
            ThresholdBars[0].transform.localPosition = new Vector3(lowPosX, 0f, 0f);
            float highPosX = Mathf.InverseLerp(Range[0], Range[1], Thresholds[1]) * Length;
            ThresholdBars[1].transform.localPosition = new Vector3(highPosX, 0f, 0f);
        }


        public void Show()
        {
            SetActive(true);
        }

        public void Hide()
        {
            SetActive(false);
        }
    }

}

