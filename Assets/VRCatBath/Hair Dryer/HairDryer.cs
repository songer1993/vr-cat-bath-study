using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Dexmo.Unity.Model;
using Dexmo.Unity.Interaction;
using UnityEngine.Events;
using MalbersAnimations.Utilities;
using MalbersAnimations.Events;
using VRCatBath.UI;
using Pixelplacement;
using Dexmo.Unity;


namespace VRCatBath.Interaction
{
    [RequireComponent(typeof(GraspableObject))]
    public class HairDryer : MonoBehaviour
    {
        [SerializeField] protected GraspableObject graspableObject;
        [SerializeField] protected UnityHandModel handModel;
        [SerializeField] protected HandGraspStrength handGraspStrength;
        [SerializeField] protected StrengthBar handGraspStrengthBar;
        [SerializeField] protected Transform targetTransform;
        [SerializeField] protected TriggerProxy windTrigger;
        [SerializeField] protected ParticleSystem windEffect;
        [SerializeField] protected Vector2 distanceRange = new Vector2(0.01f, 0.8f);
        [SerializeField] protected Vector2 graspRange = new Vector2(0f, 1f);
        [SerializeField] protected Vector2 graspThresholds = new Vector2(0.1f, 0.9f);
        [SerializeField] protected float confirmationTime = 1.0f;
        [SerializeField] protected TransformEvent onBeingGrasped = new TransformEvent();
        [SerializeField] protected TransformEvent onBeingDropped = new TransformEvent();
        [SerializeField] protected TransformEvent onWindOn = new TransformEvent();
        [SerializeField] protected TransformEvent onWindOff = new TransformEvent();
        [SerializeField] protected TransformEvent onWindHit = new TransformEvent();
        [SerializeField] protected TransformEvent onWarmWindHit = new TransformEvent();
        [SerializeField] protected TransformEvent onHotWindHit = new TransformEvent();
        [SerializeField] protected TransformEvent onWindLeave = new TransformEvent();


        protected float decisionTimer = 0f;
        protected bool graspSubscribed = false;
        protected bool grasping = false;
        protected bool windOn = false;
        protected float currentGraspStrength = 0f;
        protected float currentGraspStrengthIncrease = 0f;
        protected float lastGraspStrength = 0f;
        protected float initialGraspStrength = 0.00001f;
        protected bool windTriggerSubscribed = false;
        protected bool windTriggerColliding = false;

        protected FeedbackBridge _feedback;


        protected void OnEnable()
        {
            if (graspableObject == null)
            {
                graspableObject = GetComponent<GraspableObject>();
            }

            SubscribeGraspEvents();
        }

        protected void OnDisable()
        {
            UnsubscribeGraspEvents();
        }
        
        protected void Start(){
            DisableWind();
            _feedback = FeedbackBridge.Instance;
        }

        protected void FixedUpdate()
        {
            if (grasping)
            {
                currentGraspStrength = handGraspStrength.GraspStrength;
                currentGraspStrengthIncrease = (currentGraspStrength - initialGraspStrength) / initialGraspStrength;
                float currentDistance = Vector3.Distance(targetTransform.position, transform.position);
                float currentDistancePercent = Mathf.InverseLerp(distanceRange[0], distanceRange[1], currentDistance);
                float thresholdDisplacement = Mathf.Lerp(-(graspThresholds[0] - graspRange[0]), (graspRange[1] - graspThresholds[1]), currentDistancePercent);
                graspThresholds = new Vector2(graspThresholds[0] + thresholdDisplacement, graspThresholds[1] + thresholdDisplacement);
                handGraspStrengthBar.TargetValue = currentGraspStrengthIncrease;
                handGraspStrengthBar.Thresholds = graspThresholds;

                if(windOn){
                    if(currentGraspStrengthIncrease >= graspThresholds[1]){
                        ExecuteHandVibrationFeedBack(handModel.Handedness, VibrationPos.Thumb, Waveform.Rough, VibrationCycle.Loop, 1f);
                    }else{
                        ReleaseVirabtionFeedBack();
                    }
                    decisionTimer += Time.fixedDeltaTime;
                    if(decisionTimer >= confirmationTime){
                        decisionTimer = 0f;
                        if(currentGraspStrengthIncrease >= graspThresholds[1]) {
                            if(windTriggerColliding){
                                onHotWindHit.Invoke(transform);
                            }
                        }else if (currentGraspStrengthIncrease >= graspThresholds[0]){
                            if(windTriggerColliding){
                                onWarmWindHit.Invoke(transform);
                            }
                        }else{
                            windOn = false;
                            onWindOff.Invoke(transform);
                            DisableWind();
                        }
                    }
                }else{
                    if(currentGraspStrengthIncrease >= graspThresholds[0]){
                        windOn = true;
                        onWindOn.Invoke(transform);
                        EnableWind();
                        ExecuteHandVibrationFeedBack(handModel.Handedness, VibrationPos.Index, Waveform.Button, VibrationCycle.Twice, 0.5f);
                    }else{
                        windOn = false;
                    }
                }
            }
        }


        public void SubscribeGraspEvents()
        {
            if (!graspSubscribed)
            {
                graspableObject.OnGraspEnter.AddListener(OnGraspEnter);
                graspableObject.OnGraspStay.AddListener(OnGraspStay);
                graspableObject.OnGraspExit.AddListener(OnGraspExit);
            }
        }

        public void UnsubscribeGraspEvents()
        {
            if (graspSubscribed)
            {
                graspableObject.OnGraspEnter.RemoveListener(OnGraspEnter);
                graspableObject.OnGraspStay.RemoveListener(OnGraspStay);
                graspableObject.OnGraspExit.RemoveListener(OnGraspExit);
            }
        }


        protected void OnGraspEnter(GraspInteractionData data)
        {
            handModel = data.HandModelAttached;
            handGraspStrength = handModel.GetComponent<HandGraspStrength>();
            initialGraspStrength = handGraspStrength.GraspStrength;
            handGraspStrengthBar = handGraspStrength.ConnectedStrengthBar;
            handGraspStrengthBar.Range = graspRange;
            handGraspStrengthBar.Thresholds = graspThresholds;
            handGraspStrengthBar.Show();
            grasping = true;
            DisableWind();
            onBeingGrasped.Invoke(transform);
        }
        protected void OnGraspStay(GraspInteractionData data)
        {
        }
        protected void OnGraspExit(GraspInteractionData data)
        {
            ReleaseVirabtionFeedBack();
            handGraspStrengthBar.Hide();
            handModel = null;
            handGraspStrength = null;
            handGraspStrengthBar = null;
            initialGraspStrength = 0.00001f;
            grasping = false;
            DisableWind();
            onBeingDropped.Invoke(transform);
        }

        protected void EnableWind()
        {
            windEffect.gameObject.SetActive(true);
            windTrigger.gameObject.SetActive(true);
            SubscribeWindTrigger();
        }

        protected void DisableWind()
        {
            windEffect.gameObject.SetActive(false);
            windTrigger.gameObject.SetActive(false);
            UnsubscribeWindTrigger();
        }


        protected void SubscribeWindTrigger(){
            if(!windTriggerSubscribed){
                windTrigger.OnTrigger_Enter.AddListener(OnWindTriggerEnter);
                windTrigger.OnTrigger_Exit.AddListener(OnWindTriggerExit);
                windTriggerSubscribed = true;
            }
        }
        protected void UnsubscribeWindTrigger(){
            if(windTriggerSubscribed){
                windTrigger.OnTrigger_Enter.RemoveListener(OnWindTriggerEnter);
                windTrigger.OnTrigger_Exit.RemoveListener(OnWindTriggerExit);
                windTriggerSubscribed = false;
            }
        }
        protected void OnWindTriggerEnter(Collider collider){
            windTriggerColliding = true;
            if(windOn){
                onWindHit.Invoke(transform);
            }            
        }

        protected void OnWindTriggerExit(Collider collider){
            windTriggerColliding = false;
            if(windOn){
                onWindLeave.Invoke(transform);
            }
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