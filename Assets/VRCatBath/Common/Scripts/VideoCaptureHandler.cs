using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Evereal.VideoCapture;

namespace VRCatBath.Common{
    public class VideoCaptureHandler : MonoBehaviour
    {
        [SerializeField] protected VideoCapture videoCapture;

        protected void Start(){
            if(videoCapture == null){
                videoCapture = GetComponent<VideoCapture>();
            }
        }

        public void StartVideoCapture(){
            videoCapture.StartCapture();
        }

        public void StopVideoCapture(){
            videoCapture.StopCapture();
        }
    }
}

