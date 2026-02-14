using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Shapes;
using TMPro;


namespace VRCatBath.UI
{
    [ExecuteInEditMode]
    public class ValuePointer : MonoBehaviour
    {
        public Line Bar;
        public Triangle Triangle;
        public TMP_Text Text;
        public Color LineColor = Color.red;
        public Color TextColor = Color.black;
        [SerializeField] protected float length = 0.1f;
        [SerializeField] protected float thickness = 0.02f;
        [SerializeField] protected string textString = "Max";

        public float Length
        {
            get
            {
                return length;
            }
            set
            {
                length = value;
                UpdateComponent();
            }
        }

        public float Thickness
        {
            get
            {
                return thickness;
            }
            set
            {
                thickness = value;
                UpdateComponent();
            }
        }

        public string TextString
        {
            get
            {
                return textString;
            }
            set
            {
                textString = value;
                UpdateComponent();
            }
        }

        protected void UpdateComponent()
        {
            Bar.transform.localPosition = Vector3.zero;
            Bar.Start = new Vector3(-Thickness / 3f, 0f, 0f);
            Bar.End = new Vector3(Thickness / 3f, 0f, 0f);
            Bar.Thickness = Length;
            Triangle.transform.localPosition = new Vector3(0f, Length * 0.7f, 0f);
            Triangle.A = new Vector3(-Thickness / 2f, 0f, 0f);
            Triangle.B = new Vector3(0f, -Thickness / 2f, 0f);
            Triangle.C = new Vector3(Thickness / 2f, 0f, 0f);
            Text.GetComponent<RectTransform>().localScale = Vector3.one * Thickness;
            Text.GetComponent<RectTransform>().localPosition = new Vector3(0f, Length * 1.2f, 0f);
            Text.text = textString;
        }

        protected void OnValidate()
        {
            Length = length;
            Thickness = thickness;
            TextString = textString;
        }


        public void Show()
        {
            Bar.Color = LineColor;
            Triangle.Color = LineColor;
            Text.color = TextColor;
        }

        public void Hide()
        {
            Bar.Color = Color.clear;
            Triangle.Color = Color.clear;
            Text.color = Color.clear;
        }

    }

}

