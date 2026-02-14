using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;


namespace VRCatBath.UI{
public class SpeechAndThought : MonoBehaviour
{
    public enum BubbleTransitionType { Fade, Scale };
    public enum TextTransitionType { Typed, Fade, Scale };
    public enum ImageTransitionType { Fade, Scale };

    [Header("General Variables")]
    [Tooltip("Vertical offset from THIS GameObject.")]
    public float yOffset = 5f;
    [Header("Transition Settings")]
    [Tooltip("How fast text & bubbles grow / shrink.")]
    public float scaleSpeed = 2.5f;
    [Tooltip("How long text & bubbles take to fade in / out.")]
    public float fadeLength = 2.5f;
    [Tooltip("The time between each letter being " + "\"" + "typed" + "\"" + " out.")]
    public float typingLetterPause = 2.5f;

    [Tooltip("Bubble Prefabs")]
    public GameObject thoughtBubble;
    public GameObject speechBubble;


    [Tooltip("Transition Types")]
    public BubbleTransitionType bubbleTransition;
    public ImageTransitionType imageTransition;
    public TextTransitionType textTransition;

    [Header("Automatic Disable Methods")]
    public bool disableAfterTime;
    public float time = 5f;

    private Bubble thoughtScript;
    //Text version
    public void NewBubble(bool isSpeech, string text = default)
    {
        if (thoughtScript != null)
        {
            //Transition out
            if (bubbleTransition == BubbleTransitionType.Fade)
            {
                thoughtScript.FadeOut(scaleSpeed);
            }
            else if (bubbleTransition == BubbleTransitionType.Scale)
            {
                thoughtScript.ScaleOut(scaleSpeed);
            }
            if (text != default)
            {
                if (textTransition == TextTransitionType.Typed)
                {
                    if (bubbleTransition == BubbleTransitionType.Fade)
                    {
                        thoughtScript.TextFadeOut(fadeLength);
                    }
                    else
                    {
                        thoughtScript.ShrinkText(scaleSpeed);
                    }
                }
                else if (textTransition == TextTransitionType.Fade)
                {
                    thoughtScript.TextFadeOut(fadeLength);
                }
                else if (textTransition == TextTransitionType.Scale)
                {
                    thoughtScript.ShrinkText(scaleSpeed);
                }
            }
        }
        if (!isSpeech)
        {
            GameObject thought = Instantiate(thoughtBubble, new Vector3(transform.position.x, transform.position.y + yOffset, transform.position.z), transform.rotation);
            thoughtScript = thought.GetComponent<Bubble>();
            if (disableAfterTime)
            {
                StartCoroutine(text_DisableAfter(time, thought));
            }
            thoughtScript.offset = yOffset;
            thoughtScript.Target = gameObject;
            if (bubbleTransition == BubbleTransitionType.Fade)
            {
                thoughtScript.FadeIn(fadeLength);
            }
            else if (bubbleTransition == BubbleTransitionType.Scale)
            {
                thoughtScript.ScaleIn(scaleSpeed);
            }
            if (text != default)
            {
                if (textTransition == TextTransitionType.Typed)
                {
                    thoughtScript.ChangeTextTyping(text, typingLetterPause);
                }
                else if (textTransition == TextTransitionType.Fade)
                {
                    thoughtScript.ChangeTextFade(text, fadeLength);
                }
                else if (textTransition == TextTransitionType.Scale)
                {
                    thoughtScript.ChangeTextGrow(text, scaleSpeed);
                }
            }
        }
        else
        {
            GameObject speech = Instantiate(speechBubble, new Vector3(transform.position.x, transform.position.y + yOffset, transform.position.z), transform.rotation);
            thoughtScript = speech.GetComponent<Bubble>();
            if (disableAfterTime)
            {
                StartCoroutine(text_DisableAfter(time, speech));
            }
            thoughtScript.offset = yOffset;
            thoughtScript.Target = gameObject;
            if (bubbleTransition == BubbleTransitionType.Fade)
            {
                thoughtScript.FadeIn(fadeLength);
            }
            else if (bubbleTransition == BubbleTransitionType.Scale)
            {
                thoughtScript.ScaleIn(scaleSpeed);
            }
            if (text != default)
            {
                if (textTransition == TextTransitionType.Typed)
                {
                    thoughtScript.ChangeTextTyping(text, typingLetterPause);
                }
                else if (textTransition == TextTransitionType.Fade)
                {
                    thoughtScript.ChangeTextFade(text, fadeLength);
                }
                else if (textTransition == TextTransitionType.Scale)
                {
                    thoughtScript.ChangeTextGrow(text, scaleSpeed);
                }
            }
        }
    }
    //Image version
    public void NewBubble(bool isSpeech, Sprite image = default)
    {
        if (thoughtScript != null)
        {
            //Transition out
            if (bubbleTransition == BubbleTransitionType.Fade)
            {
                thoughtScript.FadeOut(scaleSpeed);
            }
            else if (bubbleTransition == BubbleTransitionType.Scale)
            {
                thoughtScript.ScaleOut(scaleSpeed);
            }
            if (image != default)
            {
                if (imageTransition == ImageTransitionType.Fade)
                {
                    thoughtScript.ImageFadeOut(scaleSpeed);
                }
                else if (imageTransition == ImageTransitionType.Scale)
                {
                    thoughtScript.ImageShrink(scaleSpeed);
                }
            }
        }
        if (!isSpeech)
        {
            GameObject thought = Instantiate(thoughtBubble, new Vector3(transform.position.x, transform.position.y + yOffset, transform.position.z), transform.rotation);
            thoughtScript = thought.GetComponent<Bubble>();
            if (disableAfterTime)
            {
                StartCoroutine(image_DisableAfter(time, thought));
            }
            thoughtScript.offset = yOffset;
            thoughtScript.Target = gameObject;
            if (bubbleTransition == BubbleTransitionType.Fade)
            {
                thoughtScript.FadeIn(fadeLength);
            }
            else if (bubbleTransition == BubbleTransitionType.Scale)
            {
                thoughtScript.ScaleIn(scaleSpeed);
            }
            if (image != default)
            {
                if (imageTransition == ImageTransitionType.Fade)
                {
                    thoughtScript.ChangeImageFade(image, fadeLength);
                }
                else if (imageTransition == ImageTransitionType.Scale)
                {
                    thoughtScript.ChangeImageGrow(image, scaleSpeed);
                }
            }
        }
        else
        {
            GameObject speech = Instantiate(speechBubble, new Vector3(transform.position.x, transform.position.y + yOffset, transform.position.z), transform.rotation);
            thoughtScript = speech.GetComponent<Bubble>();
            if (disableAfterTime)
            {
                StartCoroutine(image_DisableAfter(time, speech));
            }
            thoughtScript.offset = yOffset;
            thoughtScript.Target = gameObject;
            if (bubbleTransition == BubbleTransitionType.Fade)
            {
                thoughtScript.FadeIn(fadeLength);
            }
            else if (bubbleTransition == BubbleTransitionType.Scale)
            {
                thoughtScript.ScaleIn(scaleSpeed);
            }
            if (image != default)
            {
                if (imageTransition == ImageTransitionType.Fade)
                {
                    thoughtScript.ChangeImageFade(image, fadeLength);
                }
                else if (imageTransition == ImageTransitionType.Scale)
                {
                    thoughtScript.ChangeImageGrow(image, scaleSpeed);
                }
            }
        }
        
    }



    IEnumerator text_DisableAfter(float time, GameObject obj)
    {
        GameObject i_obj = obj;
        yield return new WaitForSeconds(time);
        if (i_obj != null)
        {
            Bubble i_thoughtScript = i_obj.GetComponent<Bubble>();
            if (thoughtScript != null)
            {
                //Transition out
                if (bubbleTransition == BubbleTransitionType.Fade)
                {
                    i_thoughtScript.FadeOut(scaleSpeed);
                }
                else if (bubbleTransition == BubbleTransitionType.Scale)
                {
                    i_thoughtScript.ScaleOut(scaleSpeed);
                }
                if (textTransition == TextTransitionType.Typed)
                {
                    if (bubbleTransition == BubbleTransitionType.Fade)
                    {
                        i_thoughtScript.TextFadeOut(fadeLength);
                    }
                    else
                    {
                        i_thoughtScript.ShrinkText(scaleSpeed);
                    }
                }
                else if (textTransition == TextTransitionType.Fade)
                {
                    i_thoughtScript.TextFadeOut(fadeLength);
                }
                else if (textTransition == TextTransitionType.Scale)
                {
                    i_thoughtScript.ShrinkText(scaleSpeed);
                }
            }
        }
        
    }
    IEnumerator image_DisableAfter(float time, GameObject obj)
    {
        GameObject i_obj = obj;
        yield return new WaitForSeconds(time);
        if (i_obj != null)
        {
            Bubble i_thoughtScript = i_obj.GetComponent<Bubble>();
            if (i_thoughtScript != null)
            {
                //Transition out
                if (bubbleTransition == BubbleTransitionType.Fade)
                {
                    i_thoughtScript.FadeOut(scaleSpeed);
                }
                else if (bubbleTransition == BubbleTransitionType.Scale)
                {
                    i_thoughtScript.ScaleOut(scaleSpeed);
                }
                if (imageTransition == ImageTransitionType.Fade)
                {
                    i_thoughtScript.ImageFadeOut(fadeLength);
                }
                else if (imageTransition == ImageTransitionType.Scale)
                {
                    i_thoughtScript.ImageShrink(scaleSpeed);
                }
            }
        }
    }
}


}
