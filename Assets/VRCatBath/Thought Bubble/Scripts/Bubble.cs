using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


namespace VRCatBath.UI{
    public class Bubble : MonoBehaviour
    {
        [HideInInspector]
        public float offset = 5f;
        [Header("General Variables")]
        public float movementDampening = 0.3F;
        private Vector3 velocity = Vector3.zero;
        public SpriteRenderer imageRend;
        [Header("Bubble line Renderers (line2 optional)")]
        public LineRenderer line1;
        public LineRenderer line2;
        [HideInInspector]
        public GameObject Target;
        [Header("Thought bubble dots (both optional)")]
        public GameObject dotOne;
        public GameObject dotTwo;
        [HideInInspector]
        public string text;
        private AudioSource source;
        [Header("Speech Audio Clips")]
        public AudioClip[] talkingSounds;

        string message;
        [Tooltip("TextMeshPro GameObject")]
        public TextMeshPro tmPro;
        private SpriteRenderer spriteRend;
        private SpriteRenderer dotOneRend;
        private SpriteRenderer dotTwoRend;
        [HideInInspector]
        public bool inRichTextTags;
        [HideInInspector]
        public bool bracket1Passed;
        [HideInInspector]
        public List<char> hangingLetters;
        private void OnEnable()
        {
            source = GetComponent<AudioSource>();
            spriteRend = GetComponent<SpriteRenderer>();
            if (dotOne != null || dotTwo != null)
            {
                dotOneRend = dotOne.GetComponent<SpriteRenderer>();
                dotTwoRend = dotTwo.GetComponent<SpriteRenderer>();
            }
        }
        private void Update()
        {
            //set position of thought bubble
            transform.position = Vector3.SmoothDamp(transform.position, new Vector3(Target.transform.position.x, Target.transform.position.y + offset, Target.transform.position.z), ref velocity, movementDampening);

            //set line positions
            line1.SetPosition(0, transform.position);
            line1.SetPosition(1, Target.transform.position);

            if (line2 != null)
            {
                line2.SetPosition(0, transform.position);
                line2.SetPosition(1, Target.transform.position);
            }

            if (dotOne != null || dotTwo != null)
            {
                //position dots between target and thought bubble using line positions
                dotTwo.transform.position = line1.GetPosition(1) + (line1.GetPosition(0) - line1.GetPosition(1)) / 4f;
                dotOne.transform.position = line1.GetPosition(0) + (line1.GetPosition(1) - line1.GetPosition(0)) / 2f;
            }
        }
        public void FadeIn(float time)
        {
            StartCoroutine(FadeSelfIn(time));
            if (dotOne != null || dotTwo != null)
            {
                StartCoroutine(FadeDotOneIn(time));
                StartCoroutine(FadeDotTwoIn(time));
            }
            if (line1 != null)
            {
                StartCoroutine(FadeLineIn(time, line1));
            }
            if (line2 != null)
            {
                StartCoroutine(FadeLineIn(time,line2));
            }
        }
        IEnumerator FadeLineIn(float time, LineRenderer line)
        {
            float elapsedTime = 0;
            Color myColor = line.startColor;

            myColor.a = 0;

            while (elapsedTime < time)
            {
                line.startColor = myColor;
                line.endColor = myColor;
                myColor.a = Mathf.Lerp(myColor.a, 1, (elapsedTime / time));
                elapsedTime += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }

        }
        IEnumerator FadeSelfIn(float time)
        {
            float elapsedTime = 0;
            Color myColor = spriteRend.color;

            myColor.a = 0;

            while (elapsedTime < time)
            {
                spriteRend.color = myColor;
                myColor.a = Mathf.Lerp(myColor.a, 1, (elapsedTime / time));
                elapsedTime += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
        }
        IEnumerator FadeDotOneIn(float time)
        {
            float elapsedTime = 0;
            Color myColor = dotOneRend.color;

            myColor.a = 0;

            while (elapsedTime < time)
            {
                dotOneRend.color = myColor;
                myColor.a = Mathf.Lerp(myColor.a, 1, (elapsedTime / time));
                elapsedTime += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
        }
        IEnumerator FadeDotTwoIn(float time)
        {
            float elapsedTime = 0;
            Color myColor = dotOneRend.color;

            myColor.a = 0;

            while (elapsedTime < time)
            {
                dotOneRend.color = myColor;
                myColor.a = Mathf.Lerp(myColor.a, 1, (elapsedTime / time));
                elapsedTime += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
        }
        public void ScaleIn(float time)
        {
            StartCoroutine(ScaleSelfIn(time));
            if (dotOne != null || dotTwo != null)
            {
                StartCoroutine(ScaleDotOneIn(time));
                StartCoroutine(ScaleDotTwoIn(time));
            }
            if (line1 != null)
            {
                StartCoroutine(ScaleLineIn(time, line1));
            }
            if (line2 != null)
            {
                StartCoroutine(ScaleLineIn(time, line2));
            }
        }
        IEnumerator ScaleSelfIn(float time)
        {
            Vector3 m_scale = gameObject.transform.localScale;
            float progress = 0;
            while (progress <= 1)
            {
                gameObject.transform.localScale = Vector3.Lerp(Vector3.zero, m_scale, progress);
                progress += Time.deltaTime * (time * 0.2f);
                yield return null;
            }
            gameObject.transform.localScale = m_scale;
        }
        IEnumerator ScaleLineIn(float time,LineRenderer line)
        {
            float line_scale = line.widthMultiplier;
            float progress = 0;
            while (progress <= 1)
            {
                line.widthMultiplier = Mathf.Lerp(0, line_scale, progress);
                progress += Time.deltaTime * (time * 0.2f);
                yield return null;
            }
            line.widthMultiplier = line_scale;
        }
        IEnumerator ScaleDotOneIn(float time)
        {
            Vector3 m_scale = dotOne.transform.localScale;
            float progress = 0;
            while (progress <= 1)
            {
                dotOne.transform.localScale = Vector3.Lerp(Vector3.zero, m_scale, progress);
                progress += Time.deltaTime * (time * 0.2f);
                yield return null;
            }
            dotOne.transform.localScale = m_scale;
        }
        IEnumerator ScaleDotTwoIn(float time)
        {
            Vector3 m_scale = dotTwo.transform.localScale;
            float progress = 0;
            while (progress <= 1)
            {
                dotTwo.transform.localScale = Vector3.Lerp(Vector3.zero, m_scale, progress);
                progress += Time.deltaTime * (time * 0.2f);
                yield return null;
            }
            dotTwo.transform.localScale = m_scale;
        }
        public void ChangeImageFade(Sprite image, float time)
        {
            tmPro.gameObject.SetActive(false);
            imageRend.sprite = image;
            StartCoroutine(FadeImageIn(time));
        }
        IEnumerator FadeImageIn(float time)
        {
            float elapsedTime = 0;
            Color myColor = imageRend.color;

            myColor.a = 0;

            while (elapsedTime < time)
            {
                imageRend.color = myColor;
                myColor.a = Mathf.Lerp(myColor.a, 1, (elapsedTime / time));
                elapsedTime += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
        }
        public void ChangeImageGrow(Sprite image, float time)
        {
            tmPro.gameObject.SetActive(false);
            imageRend.sprite = image;
            StartCoroutine(GrowImage(time));
        }
        IEnumerator GrowImage(float time)
        {
            Vector3 m_scale = imageRend.gameObject.transform.localScale;
            float progress = 0;
            while (progress <= 1)
            {
                imageRend.gameObject.transform.localScale = Vector3.Lerp(Vector3.zero, m_scale, progress);
                progress += Time.deltaTime * (time * 0.2f);
                yield return null;
            }
            imageRend.gameObject.transform.localScale = m_scale;
        }
        public void ChangeTextFade(string newText, float time)
        {
            tmPro.text = newText;
            StartCoroutine(FadeTextIn(time));
        }
        IEnumerator FadeTextIn(float time)
        {
            float elapsedTime = 0;
            Color myColor = tmPro.color;

            myColor.a = 0;

            while (elapsedTime < time)
            {
                tmPro.color = myColor;
                myColor.a = Mathf.Lerp(myColor.a, 1, (elapsedTime / time));
                elapsedTime += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
            source.clip = talkingSounds[Random.Range(0, talkingSounds.Length)];
            source.Play();
        }
        public void ChangeTextTyping(string newText, float time)
        {
            message = newText;
            tmPro.text = "";
            StartCoroutine(TypeText(time));
        }
        IEnumerator TypeText(float time)
        {      
            foreach (char letter in message.ToCharArray())
            {            
                if (letter.Equals('>') && !bracket1Passed)
                {
                    bracket1Passed = true;
                    hangingLetters.Add(letter);
                }
                else if (letter.Equals('>') && bracket1Passed)
                {
                    inRichTextTags = false;
                    bracket1Passed = false;
                    hangingLetters.Add(letter);

                    tmPro.text += new string(hangingLetters.ToArray());
                    source.clip = talkingSounds[Random.Range(0, talkingSounds.Length)];
                    source.Play();
                    hangingLetters.Clear();
                }
                else if (letter.Equals('<') || inRichTextTags)
                {
                    inRichTextTags = true;
                    hangingLetters.Add(letter);
                }
                else if (!inRichTextTags)
                {
                    tmPro.text += letter;
                    if (talkingSounds.Length > 0 && letter.Equals(' '))
                        //do sound FX here
                        source.clip = talkingSounds[Random.Range(0, talkingSounds.Length)];
                    source.Play();
                    yield return 0;
                    yield return new WaitForSeconds(time * 0.1f);
                }
            }
        }
        public void ChangeTextGrow(string newText, float time)
        {
            print("Growing Text");
            tmPro.text = newText;
            StartCoroutine(GrowText(time));
        }
        IEnumerator GrowText(float time)
        {
            Vector3 m_scale = tmPro.transform.localScale;
            float progress = 0;
            while (progress <= 1)
            {
                tmPro.transform.localScale = Vector3.Lerp(Vector3.zero, m_scale, progress);
                progress += Time.deltaTime * (time * 0.2f);
                yield return null;
            }
            source.clip = talkingSounds[Random.Range(0, talkingSounds.Length)];
            source.Play();
            tmPro.transform.localScale = m_scale;
        }
        public void FadeOut(float time)
        {
            print("Fade out called");
            StartCoroutine(FadeSelfOut(time));
            if (dotOne != null || dotTwo != null)
            {
                StartCoroutine(FadeDotOneOut(time));
                StartCoroutine(FadeDotTwoOut(time));
            }
            if (line1 != null)
            {
                StartCoroutine(FadeLineOut(time, line1));
            }
            if (line2 != null)
            {
                StartCoroutine(FadeLineOut(time, line2));
            }
        }
        IEnumerator FadeSelfOut(float time)
        {
            float elapsedTime = 0;
            Color myColor = spriteRend.color;

            myColor.a = 1;

            while (elapsedTime < time)
            {
                spriteRend.color = myColor;
                myColor.a = Mathf.Lerp(myColor.a, 0, (elapsedTime / time));
                elapsedTime += Time.deltaTime;
                yield return new WaitForEndOfFrame();
                if (myColor.a <= 0.1f)
                {
                    Destroy(gameObject);
                }
            }
        }
        IEnumerator FadeLineOut(float time, LineRenderer line)
        {
            float elapsedTime = 0;
            Color myColor = line.startColor;

            myColor.a = 1;

            while (elapsedTime < time)
            {
                line.startColor = myColor;
                line.endColor = myColor;
                myColor.a = Mathf.Lerp(myColor.a, 0, (elapsedTime / time));
                elapsedTime += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }

        }
        IEnumerator FadeDotOneOut(float time)
        {
            float elapsedTime = 0;
            Color myColor = dotOneRend.color;

            myColor.a = 1;

            while (elapsedTime < time)
            {
                dotOneRend.color = myColor;
                myColor.a = Mathf.Lerp(myColor.a, 0, (elapsedTime / time));
                elapsedTime += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }

        }
        IEnumerator FadeDotTwoOut(float time)
        {
            float elapsedTime = 0;
            Color myColor = dotTwoRend.color;

            myColor.a = 1;

            while (elapsedTime < time)
            {
                dotTwoRend.color = myColor;
                myColor.a = Mathf.Lerp(myColor.a, 0, (elapsedTime / time));
                elapsedTime += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }

        }
        public void ScaleOut(float time)
        {
            StartCoroutine(ScaleSelfOut(time));
            if (dotOne != null || dotTwo != null)
            {
                StartCoroutine(ScaleDotOneOut(time));
                StartCoroutine(ScaleDotTwoOut(time));
            }
            if (line1 != null)
            {
                StartCoroutine(ScaleLineOut(time, line1));
            }
            if (line2 != null)
            {
                StartCoroutine(ScaleLineOut(time, line2));
            }
        }
        IEnumerator ScaleSelfOut(float time)
        {
            Vector3 m_scale = gameObject.transform.localScale;
            float progress = 0;
            while (progress <= 1)
            {
                gameObject.transform.localScale = Vector3.Lerp(m_scale, Vector3.zero, progress);
                progress += Time.deltaTime * (time * 0.2f);
                yield return null;
            }
            Destroy(gameObject);
        }
        IEnumerator ScaleLineOut(float time, LineRenderer line)
        {
            float line_scale = line.widthMultiplier;
            float progress = 0;
            while (progress <= 1)
            {
                line.widthMultiplier = Mathf.Lerp(line_scale, 0, progress);
                progress += Time.deltaTime * (time * 0.2f);
                yield return null;
            }
            Destroy(gameObject);
        }
        IEnumerator ScaleDotOneOut(float time)
        {
            Vector3 m_scale = dotOne.transform.localScale;
            float progress = 0;
            while (progress <= 1)
            {
                dotOne.transform.localScale = Vector3.Lerp(m_scale, Vector3.zero, progress);
                progress += Time.deltaTime * (time * 0.2f);
                yield return null;
            }
            dotOne.transform.localScale = Vector3.zero;
        }
        IEnumerator ScaleDotTwoOut(float time)
        {
            Vector3 m_scale = dotTwo.transform.localScale;
            float progress = 0;
            while (progress <= 1)
            {
                dotTwo.transform.localScale = Vector3.Lerp(m_scale, Vector3.zero, progress);
                progress += Time.deltaTime * (time * 0.2f);
                yield return null;
            }
            dotTwo.transform.localScale = Vector3.zero;
        }
        public void ImageFadeOut(float time)
        {
            tmPro.gameObject.SetActive(false);
            StartCoroutine(FadeImageOut(time));
        }
        IEnumerator FadeImageOut(float time)
        {
            float elapsedTime = 0;
            Color myColor = imageRend.color;

            myColor.a = 1;

            while (elapsedTime < time)
            {
                imageRend.color = myColor;
                myColor.a = Mathf.Lerp(myColor.a, 0, (elapsedTime / time));
                elapsedTime += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
        }
        public void ImageShrink(float time)
        {
            tmPro.gameObject.SetActive(false);
            StartCoroutine(ShrinkImage(time));
        }
        IEnumerator ShrinkImage(float time)
        {
            Vector3 m_scale = imageRend.gameObject.transform.localScale;
            float progress = 0;
            while (progress <= 1)
            {
                imageRend.gameObject.transform.localScale = Vector3.Lerp(m_scale, Vector3.zero, progress);
                progress += Time.deltaTime * (time * 0.2f);
                yield return null;
            }
            imageRend.gameObject.transform.localScale = Vector3.zero;
        }
        public void TextFadeOut(float time)
        {
            StartCoroutine(TextFaderOut(time));
        }
        IEnumerator TextFaderOut(float time)
        {
            float elapsedTime = 0;
            Color myColor = tmPro.color;

            myColor.a = 1;

            while (elapsedTime < time)
            {
                tmPro.color = myColor;
                myColor.a = Mathf.Lerp(myColor.a, 0, (elapsedTime / time));
                elapsedTime += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
        }
        public void ShrinkText(float time)
        {
            StartCoroutine(TextShrinker(time));
        }
        IEnumerator TextShrinker(float time)
        {
            Vector3 m_scale = tmPro.transform.localScale;
            float progress = 0;
            while (progress <= 1)
            {
                tmPro.transform.localScale = Vector3.Lerp(m_scale, Vector3.zero, progress);
                progress += Time.deltaTime * (time * 0.2f);
                yield return null;
            }
            tmPro.transform.localScale = Vector3.zero;
        }
    }

}
