using UnityEngine;


namespace VRCatBath.Common{
	public class CameraFollow : MonoBehaviour {

		public Transform target;

		public float smoothSpeed = 0.125f;
		public Vector3 positionOffset;
		public Vector3 rotationOffset;

		void FixedUpdate ()
		{
			Vector3 desiredPosition = target.position + positionOffset;
			Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
			Vector3 desiredRotation = target.eulerAngles + rotationOffset;
			Vector3 smoothedRotation = Vector3.Lerp(transform.eulerAngles, desiredRotation, smoothSpeed);
			transform.position = smoothedPosition;
			transform.rotation = Quaternion.Euler(smoothedRotation);
			//transform.LookAt(target);
		}

	}
}
