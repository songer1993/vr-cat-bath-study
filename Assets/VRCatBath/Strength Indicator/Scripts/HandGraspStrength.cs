using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Dexmo.Unity.Interaction;
using Dexmo.Unity.Model;
using UnityEngine.Events;
using Dexmo.Unity;
using VRCatBath.UI;

namespace VRCatBath.Interaction{
    [System.Serializable] public class FloatUnityEvent : UnityEvent<float> { }

    public class HandGraspStrength : MonoBehaviour
    {
        [SerializeField] protected UnityHandModel hand = null;
        [SerializeField] protected float graspStrength = 0f;
        [SerializeField] protected StrengthBar strengthBar;
        [SerializeField] protected float stepSize = 0.05f;
        [SerializeField] protected FloatUnityEvent onGraspStrengthChange = new FloatUnityEvent();

        protected float lastGraspStrength = 0f;

        public UnityHandModel Hand
        {
            get { return hand; }
            set { hand = value; }
        }
        public float GraspStrength
        {
            get
            {
                return graspStrength;
            }
        }
        public StrengthBar ConnectedStrengthBar{
            get{
                return strengthBar;
            }
        }
        
        public FloatUnityEvent OnGraspStrengthChange
        {
            get
            {
                return onGraspStrengthChange;
            }
        }

        protected void Start()
        {
            if (hand == null)
            {
                hand = GetComponent<UnityHandModel>();
            }
        }


        protected void Update()
        {
            if (hand != null)
            {
                graspStrength = RoundDownToNearest(CalculateGraspStrength(hand), stepSize);
                if (graspStrength != lastGraspStrength)
                {
                    onGraspStrengthChange.Invoke(graspStrength);
                }
                lastGraspStrength = graspStrength;
            }
        }


        protected float CalculateGraspStrength(UnityHandModel handModel)
        {
            JointData[] thumbJointDatas = DexmoManager.Instance.DexmoDataReader.GetDexmoDeviceFingerData(handModel.Handedness, FingerType.THUMB).JointDatas;
            JointData[] indexJointDatas = DexmoManager.Instance.DexmoDataReader.GetDexmoDeviceFingerData(handModel.Handedness, FingerType.INDEX).JointDatas;
            JointData[] middleJointDatas = DexmoManager.Instance.DexmoDataReader.GetDexmoDeviceFingerData(handModel.Handedness, FingerType.MIDDLE).JointDatas;
            JointData[] ringJointDatas = DexmoManager.Instance.DexmoDataReader.GetDexmoDeviceFingerData(handModel.Handedness, FingerType.RING).JointDatas;
            JointData[] pinkyJointDatas = DexmoManager.Instance.DexmoDataReader.GetDexmoDeviceFingerData(handModel.Handedness, FingerType.PINKY).JointDatas;

            int numJoints = 0;
            float bendSum = 0f;
            foreach(JointData jd in thumbJointDatas)
            {
                bendSum += jd.BendValue;
                numJoints++;
            }

            foreach(JointData jd in indexJointDatas)
            {
                bendSum += jd.BendValue;
                numJoints++;
            }

            foreach (JointData jd in middleJointDatas)
            {
                bendSum += jd.BendValue;
                numJoints++;
            }

            foreach (JointData jd in ringJointDatas)
            {
                bendSum += jd.BendValue;
                numJoints++;
            }

            foreach (JointData jd in pinkyJointDatas)
            {
                bendSum += jd.BendValue;
                numJoints++;
            }
            float bendAverage = bendSum / numJoints;


            return bendAverage;

        }

        protected float RoundUpToNearest(float passednumber, float roundto)
        {
            // 105.5 up to nearest 1 = 106
            // 105.5 up to nearest 10 = 110
            // 105.5 up to nearest 7 = 112
            // 105.5 up to nearest 100 = 200
            // 105.5 up to nearest 0.2 = 105.6
            // 105.5 up to nearest 0.3 = 105.6

            //if no rounto then just pass original number back
            if (roundto == 0)
            {
                return passednumber;
            }
            else
            {
                return Mathf.Ceil(passednumber / roundto) * roundto;
            }
        }

        protected float RoundDownToNearest(float passednumber, float roundto)
        {
            // 105.5 down to nearest 1 = 105
            // 105.5 down to nearest 10 = 100
            // 105.5 down to nearest 7 = 105
            // 105.5 down to nearest 100 = 100
            // 105.5 down to nearest 0.2 = 105.4
            // 105.5 down to nearest 0.3 = 105.3

            //if no rounto then just pass original number back
            if (roundto == 0)
            {
                return passednumber;
            }
            else
            {
                return Mathf.Floor(passednumber / roundto) * roundto;
            }
        }
    }
}

