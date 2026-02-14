using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace VRCatBath.Common
{
    [ExecuteInEditMode]
    public class QuickFollow : MonoBehaviour
    {
        [SerializeField] protected Transform target;
        void Update()
        {
            if(target){
                transform.position = target.position;
                transform.rotation = target.rotation;
            }
        }
    }
}

