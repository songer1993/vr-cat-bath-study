using System.Collections;
using UnityEngine;

namespace VRCatBath.Common{
    public class PlayAreaController : MonoBehaviour
    {
        [Tooltip("Desired head position of player when seated")]
        public Transform desiredHeadPosition;
        public OVRCameraRig cameraRig = null;
        public float autoAdjustSeconds = 5.0f;

        IEnumerator Start()
        {
            yield return new WaitForSeconds(autoAdjustSeconds);

            if (desiredHeadPosition != null)
            {
                ResetSeatedPos(desiredHeadPosition);
            }
            else
            {
                Debug.LogError("Target Transform required. Assign in inspector.", gameObject);
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                if (desiredHeadPosition != null)
                {
                    ResetSeatedPos(desiredHeadPosition);
                }
                else
                {
                    Debug.LogError("Target Transform required. Assign in inspector.", gameObject);
                }
            }
        }

        private void ResetSeatedPos(Transform desiredHeadPos)
        {
            if ((cameraRig != null))
            {
                cameraRig.trackingSpace.position = desiredHeadPos.position;
                OVRManager.display.RecenterPose();
            }
        }

        public void ResetSeatedPosition(){
            if (desiredHeadPosition != null)
            {
                ResetSeatedPos(desiredHeadPosition);
            }
            else
            {
                Debug.LogError("Target Transform required. Assign in inspector.", gameObject);
            }  
        }
    }

}
