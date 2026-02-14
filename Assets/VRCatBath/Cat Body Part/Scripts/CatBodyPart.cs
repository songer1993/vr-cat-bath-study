using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Dexmo.Unity.Model;
using Dexmo.Unity.Interaction;
using UnityEngine.Events;
using MalbersAnimations.Events;
using VRCatBath.UI;
using Dexmo.Unity;

namespace VRCatBath.Interaction
{
    [RequireComponent(typeof(TouchableObject))]
    public class CatBodyPart : MonoBehaviour
    {
        [SerializeField] protected TouchableObject touchableObject;
        [SerializeField] protected UnityHandModel handModel;
        [SerializeField] protected HandGraspStrength handGraspStrength;
        [SerializeField] protected StrengthBar handGraspStrengthBar;
        [SerializeField] protected Vector2 graspRange = new Vector2(0f, 1f);
        [SerializeField] protected Vector2 graspThresholds = new Vector2(0.1f, 0.9f);
        [SerializeField] protected float confirmationTime = 1.0f;
        [SerializeField] protected ParticleSystem foamVFX;
        [SerializeField] protected TransformEvent onBeingTouchedStart = new TransformEvent();
        [SerializeField] protected TransformEvent onBeingTouchedEnd = new TransformEvent();
        [SerializeField] protected TransformEvent onBeingMassaged = new TransformEvent();
        [SerializeField] protected TransformEvent onBeingMassagedRight = new TransformEvent();
        [SerializeField] protected TransformEvent onBeingMassagedWrong = new TransformEvent();


        protected float decisionTimer = 0f;
        protected bool touchSubscribed = false;
        protected bool touching = false;
        protected bool massaging = false;
        protected float currentGraspStrength = 0f;
        protected float currentGraspStrengthIncrease = 0f;
        protected float lastGraspStrength = 0f;
        protected float initialGraspStrength = 0.00001f;

        protected FeedbackBridge _feedback;


        protected void OnEnable()
        {
            if (touchableObject == null)
            {
                touchableObject = GetComponent<TouchableObject>();
            }

            SubscribeTouchEvents();
        }

        protected void OnDisable()
        {
            UnsubscribeTouchEvents();

        }
        

        protected void Start(){
            _feedback = FeedbackBridge.Instance;
        }

        protected void FixedUpdate()
        {
            if (touching)
            {
                currentGraspStrength = handGraspStrength.GraspStrength;
                currentGraspStrengthIncrease = (currentGraspStrength - initialGraspStrength) / initialGraspStrength;
                //handGraspStrengthBar.TargetValue = currentGraspStrengthIncrease;
                handGraspStrengthBar.TargetValue = currentGraspStrength;


                if(massaging){
                    if(currentGraspStrength >= graspThresholds[1]){
                        ExecuteHandVibrationFeedBack(handModel.Handedness, VibrationPos.Thumb, Waveform.Rough, VibrationCycle.Loop, 1f);
                    }else{
                        ReleaseVirabtionFeedBack();
                    }
                    decisionTimer += Time.fixedDeltaTime;
                    if(decisionTimer >= confirmationTime){
                        decisionTimer = 0f;
                        if(currentGraspStrength >= graspThresholds[1]) {
                            onBeingMassagedWrong.Invoke(transform);
                        }else if (currentGraspStrengthIncrease >= graspThresholds[0]){
                            onBeingMassagedRight.Invoke(transform);
                            //ReleaseVirabtionFeedBack();
                        }else{
                            massaging = false;
                            //ReleaseVirabtionFeedBack();
                        }
                    }
                }else{
                    if(currentGraspStrength >= graspThresholds[0]){
                        massaging = true;
                        onBeingMassaged.Invoke(transform);
                        CreateFoam();
                        ExecuteHandVibrationFeedBack(handModel.Handedness, VibrationPos.Index, Waveform.Button, VibrationCycle.Twice, 0.8f);
                    }else{
                        massaging = false;
                    }
                }
            }

        }


        public void SubscribeTouchEvents()
        {
            if (!touchSubscribed)
            {
                touchableObject.OnTouchEnter.AddListener(OnTouchEnter);
                touchableObject.OnTouchStay.AddListener(OnTouchStay);
                touchableObject.OnTouchExit.AddListener(OnTouchExit);
            }
        }

        public void UnsubscribeTouchEvents()
        {
            if (touchSubscribed)
            {
                touchableObject.OnTouchEnter.RemoveListener(OnTouchEnter);
                touchableObject.OnTouchStay.RemoveListener(OnTouchStay);
                touchableObject.OnTouchExit.RemoveListener(OnTouchExit);
            }
        }


        protected void OnTouchEnter(TouchInteractionData data)
        {
            handModel = data.HandModelAttached;
            handGraspStrength = handModel.GetComponent<HandGraspStrength>();
            initialGraspStrength = handGraspStrength.GraspStrength;
            handGraspStrengthBar = handGraspStrength.ConnectedStrengthBar;
            handGraspStrengthBar.Range = graspRange;
            handGraspStrengthBar.Thresholds = graspThresholds;
            handGraspStrengthBar.Show();
            touching = true;
            onBeingTouchedStart.Invoke(transform);
        }
        protected void OnTouchStay(TouchInteractionData data)
        {
        }
        protected void OnTouchExit(TouchInteractionData data)
        {
            ReleaseVirabtionFeedBack();
            handGraspStrengthBar.Hide();
            handModel = null;
            handGraspStrength = null;
            handGraspStrengthBar = null;
            initialGraspStrength = 0.00001f;
            touching = false;
            onBeingTouchedEnd.Invoke(transform);
        }

        public void CreateFoam() { 
            GameObject.Instantiate(foamVFX, handModel.transform.position, transform.rotation);
        }

        protected void ExecuteHandVibrationFeedBack(Handedness handedneness, VibrationPos vibrationPos, Waveform waveform, VibrationCycle cycle, float intensity)
        {
            _feedback.ChangeVibrationPos(handedneness, vibrationPos, true);
            _feedback.ChangeVibrationWaveform(handedneness, vibrationPos, waveform, true);
            _feedback.ChangeVibrationCycle(handedneness, vibrationPos, cycle, true);
            _feedback.ChangeVibrationIntensity(handedneness, vibrationPos, intensity, true);
            _feedback.StartFeedback(true, FeedBackType.VIBRATION);
        }

        protected void ReleaseVirabtionFeedBack()
        {
            _feedback.StopFeedback(FeedBackType.VIBRATION);
        }

    }
}

