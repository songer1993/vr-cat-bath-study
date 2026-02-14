using UnityEngine;
using UnityEngine.UI;
using Dexmo.Unity;
using System;
using System.Text;

public class Vibrations : MonoBehaviour
{
    private FeedbackBridge _feedback;


    private void Start()
    {
        _feedback = FeedbackBridge.Instance;
    }


    #region Set Hand Vibration Feedback Data

    public void SetHandVibrationIntensity(VibrationPos pos, Handedness hand, float intensity)
    {
        _feedback.ChangeVibrationIntensity(hand, pos, intensity, true);
    }

    public void SetHandVibrationWaveform(VibrationPos pos, Handedness hand, Waveform form)
    {
        _feedback.ChangeVibrationWaveform(hand, pos, form, true);
    }

    public void SetHandVibrationCycle(VibrationPos pos, Handedness hand, VibrationCycle cycle)
    {
        _feedback.ChangeVibrationCycle(hand, pos, cycle, true);
    }

    #endregion
    public void ExecuteHandVibrationFeedBack(Handedness handedneness, VibrationPos vibrationPos, Waveform waveform, VibrationCycle cycle, float intensity)
    {
        _feedback.ChangeVibrationPos(handedneness, vibrationPos, true);
        _feedback.ChangeVibrationWaveform(handedneness, vibrationPos, waveform, true);
        _feedback.ChangeVibrationCycle(handedneness, vibrationPos, cycle, true);
        _feedback.ChangeVibrationIntensity(handedneness, vibrationPos, intensity, true);
        _feedback.StartFeedback(true, FeedBackType.VIBRATION);
    }


    public void PinchVibrationOnce(){
        ExecuteHandVibrationFeedBack(Handedness.Left, VibrationPos.Thumb, Waveform.Button, VibrationCycle.Loop, 1f);
        ExecuteHandVibrationFeedBack(Handedness.Left, VibrationPos.Index, Waveform.Button, VibrationCycle.Loop, 1f);
    }

    public void ReleaseFeedBack()
    {
        _feedback.StopFeedback(FeedBackType.FORCE);
        _feedback.StopFeedback(FeedBackType.VIBRATION);
    }
}
