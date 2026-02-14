using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace VRCatBath.UI{
    public class Billboard : MonoBehaviour
    {
        void Update()
        {
            transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);
        }
    }

}
