using UnityEngine;
using Dexmo.Unity.Model;
using Dexmo.Unity.Interaction;
using UnityEngine.Events;
using MalbersAnimations.Events;
using VRCatBath.UI;
using Dexmo.Unity;

namespace VRCatBath.Interaction{

    [RequireComponent(typeof(GraspableRigidbodyObject))]
    public class SnackCube : MonoBehaviour
    {
        [SerializeField] protected GraspableRigidbodyObject graspableObject;
        [SerializeField] protected UnityHandModel handModel;
        [SerializeField] protected HandPinchStrength handPinchStrength;
        [SerializeField] protected StrengthBar handPinchStrengthBar;
        [SerializeField] protected Vector2 strengthRange = new Vector2(0f, 1f);
        [SerializeField] protected Vector2 strengthThresholds = new Vector2(0.1f, 0.9f);
        [SerializeField] protected float confirmationTime = 1.0f;
        [SerializeField] protected ParticleSystem crushedEffect;
        [SerializeField] protected ParticleSystem ateEffect;
        [SerializeField] protected TransformEvent onBeingGrasped = new TransformEvent();
        [SerializeField] protected TransformEvent onBeingMoved = new TransformEvent();
        [SerializeField] protected TransformEvent onBeingDropped = new TransformEvent();
        [SerializeField] protected TransformEvent onBeingCrushed = new TransformEvent();
        [SerializeField] protected TransformEvent onBeingPlaced = new TransformEvent();
        [SerializeField] protected TransformEvent onBeingAte = new TransformEvent();

        protected float decisionTimer = 0f;
        protected bool graspSubscribed = false;
        protected bool grasping = false;
        protected bool moving = false;
        protected float currentPinchStrength = 0f;
        protected float currentPinchStrengthIncrease = 0f;
        protected float initialPinchStrength = 0.00001f;

        protected FeedbackBridge _feedback;
        
        public bool isGrasped{
            get{
                return grasping;
            }
        }

        protected void OnEnable()
        {
            if (graspableObject == null)
            {
                graspableObject = GetComponent<GraspableRigidbodyObject>();
            }

            SubscribeGraspEvents();
        }

        protected void OnDisable()
        {
            UnsubscribeGraspEvents();
        }

        protected void Start(){
            DisableMoving();
            _feedback = FeedbackBridge.Instance;
        }

        protected void FixedUpdate()
        {
            if(grasping){
                currentPinchStrength = handPinchStrength.PinchStrength;
                currentPinchStrengthIncrease = (currentPinchStrength - initialPinchStrength) / initialPinchStrength;
                handPinchStrengthBar.TargetValue =  currentPinchStrength;//currentPinchStrengthIncrease;
                if(moving){
                    if(currentPinchStrength >= strengthThresholds[1]){
                        ExecuteHandVibrationFeedBack(handModel.Handedness, VibrationPos.Thumb, Waveform.Rough, VibrationCycle.Loop, 1f);
                    }else{
                        ReleaseVirabtionFeedBack();
                    }
                    decisionTimer += Time.fixedDeltaTime;
                    if(decisionTimer >= confirmationTime){
                        decisionTimer = 0f;
                        if(currentPinchStrength >= strengthThresholds[1]) {
                            moving = false;
                            grasping = false;
                            DisableMoving();
                            onBeingCrushed.Invoke(transform);
                            handPinchStrengthBar.Hide();
                            GameObject.Instantiate(crushedEffect, transform.position, transform.rotation);
                            gameObject.SetActive(false);
                        }else if (currentPinchStrength >= strengthThresholds[0]){
                            moving = true;
                            grasping = true;
                            EnableMoving();
                        }else{
                            moving = false;
                            grasping = true;
                            DisableMoving();
                        }
                    }
                }else{
                    if (currentPinchStrength >= strengthThresholds[0])
                    {
                        moving = true;
                        onBeingMoved.Invoke(transform);
                        EnableMoving();
                        ExecuteHandVibrationFeedBack(handModel.Handedness, VibrationPos.Index, Waveform.Button, VibrationCycle.Twice, 0.8f);
                    }
                    else
                    {
                        moving = false;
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
            handPinchStrength = handModel.GetComponent<HandPinchStrength>();
            initialPinchStrength = handPinchStrength.PinchStrength;

            handPinchStrengthBar = handPinchStrength.ConnectedStrengthBar;
            handPinchStrengthBar.Range = strengthRange;
            handPinchStrengthBar.Thresholds = strengthThresholds;
            handPinchStrengthBar.Show();
            grasping = true;
            DisableMoving();
            onBeingGrasped.Invoke(transform);
        }
        protected void OnGraspStay(GraspInteractionData data)
        {
        }
        protected void OnGraspExit(GraspInteractionData data)
        {
            ReleaseVirabtionFeedBack();
            handPinchStrengthBar.Hide();
            handModel = null;
            handPinchStrength = null;
            handPinchStrengthBar = null;
            initialPinchStrength = 0f;
            grasping = false;
            DisableMoving();
            onBeingDropped.Invoke(transform);
        }

        protected void DisableMoving()
        {
            graspableObject.EnableRotate = false;
            graspableObject.EnableTranslate = false;
            graspableObject.IsKinematicReleased = false;
            graspableObject.GravityReleased = true;
        }

        protected void EnableMoving()
        {
            graspableObject.EnableRotate = true;
            graspableObject.EnableTranslate = true;
            graspableObject.IsKinematicReleased = true;
            graspableObject.GravityReleased = false;
        }

        public void InvokeBeingPlaced()
        {
            onBeingPlaced.Invoke(transform);
        }

        public void InvokeBeingAte(Transform beingAteTransform){
            if(transform == beingAteTransform){
                onBeingAte.Invoke(transform);
                Instantiate(ateEffect, transform.position, transform.rotation);
                gameObject.SetActive(false);  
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
