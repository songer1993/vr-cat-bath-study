using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace VRCatBath.UI{
    [ExecuteInEditMode]
    public class RadialRandomPosition : MonoBehaviour
    {
        [SerializeField] protected Transform referenceTransform;
        [SerializeField] protected float distanceFromCenter = 0.2f;
        [SerializeField] protected Vector2 angleRange = new Vector2(-60f, 60f);
        [SerializeField] protected float posY = 0.05f;

        protected void OnEnable() {
            float rad = Random.Range(angleRange.x, angleRange.y)*Mathf.PI/180f;
            Vector3 pos =  new Vector3(referenceTransform.position.x + Mathf.Cos(rad) * distanceFromCenter,
            posY, referenceTransform.position.z + Mathf.Sin(rad)*distanceFromCenter);
            transform.position = pos;
        }
        
    }
}

