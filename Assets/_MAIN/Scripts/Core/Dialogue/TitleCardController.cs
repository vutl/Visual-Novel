using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DIALOGUE
{
    public class TitleCardController : MonoBehaviour
    {
        public static TitleCardController instance { get; private set; }

        [Header("Refs")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform root;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private Image panelImage;

        [Header("Timing")]
        [SerializeField] private float defaultFadeDuration = 0.35f;
        [SerializeField] private float defaultHoldDuration = 1.0f;
        [SerializeField] private float defaultTransitionHold = 0.15f;
        [SerializeField] private Color defaultPanelColor = Color.white;

        public bool IsPlaying { get; private set; }

        private void Awake()
        {
            Debug.Log("TitleCardController Awake called");

            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;

            if (root == null)
                root = GetComponent<RectTransform>();
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();
            if (titleText == null)
                titleText = GetComponentInChildren<TextMeshProUGUI>(true);
            if (panelImage == null)
                panelImage = GetComponent<Image>();

            InitializeHidden();
        }

        private void OnDestroy()
        {
            if (instance == this)
                instance = null;
        }

        private void InitializeHidden()
        {
            if (root != null)
            {
                root.gameObject.SetActive(true);
                StretchToFullscreen(root);
                root.SetAsLastSibling();

                if (panelImage == null)
                    panelImage = root.GetComponent<Image>();
                if (panelImage == null)
                    panelImage = root.gameObject.AddComponent<Image>();

                panelImage.color = defaultPanelColor;
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.blocksRaycasts = false;
                canvasGroup.interactable = false;
            }
        }

        private void StretchToFullscreen(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
            rect.anchoredPosition3D = Vector3.zero;
            rect.localScale = Vector3.one;
        }

        public IEnumerator PlayRoutine(string text)
        {
            yield return PlayRoutine(text, defaultPanelColor, defaultFadeDuration, defaultHoldDuration);
        }

        public IEnumerator PlayRoutine(string text, float fadeDuration, float holdDuration)
        {
            yield return PlayRoutine(text, defaultPanelColor, fadeDuration, holdDuration);
        }

        public IEnumerator PlayRoutine(string text, Color panelColor)
        {
            yield return PlayRoutine(text, panelColor, defaultFadeDuration, defaultHoldDuration);
        }

        public IEnumerator PlayRoutine(string text, Color panelColor, Color textColor, float fadeDuration, float holdDuration)
        {
            if (canvasGroup == null || titleText == null)
            {
                Debug.LogWarning("TitleCardController missing refs.");
                yield break;
            }

            IsPlaying = true;

            ApplyPanelColor(panelColor);

            titleText.text = text;
            titleText.color = textColor;
            titleText.gameObject.SetActive(true);
            canvasGroup.blocksRaycasts = true;

            if (DialogueSystem.instance != null && DialogueSystem.instance.dialogueContainer.root != null)
                DialogueSystem.instance.dialogueContainer.root.SetActive(false);

            yield return Fade(0f, 1f, fadeDuration);
            yield return new WaitForSeconds(holdDuration);
            yield return Fade(1f, 0f, fadeDuration);

            if (DialogueSystem.instance != null && DialogueSystem.instance.dialogueContainer.root != null)
                DialogueSystem.instance.dialogueContainer.root.SetActive(true);

            canvasGroup.blocksRaycasts = false;
            titleText.gameObject.SetActive(true);
            IsPlaying = false;
        }

        public IEnumerator PlayRoutine(string text, Color panelColor, float fadeDuration, float holdDuration)
        {
            if (canvasGroup == null || titleText == null)
            {
                Debug.LogWarning("TitleCardController missing refs.");
                yield break;
            }

            IsPlaying = true;

            ApplyPanelColor(panelColor);

            titleText.text = text;
            titleText.gameObject.SetActive(true);
            canvasGroup.blocksRaycasts = true;

            if (DialogueSystem.instance != null && DialogueSystem.instance.dialogueContainer.root != null)
                DialogueSystem.instance.dialogueContainer.root.SetActive(false);

            yield return Fade(0f, 1f, fadeDuration);
            yield return new WaitForSeconds(holdDuration);
            yield return Fade(1f, 0f, fadeDuration);

            if (DialogueSystem.instance != null && DialogueSystem.instance.dialogueContainer.root != null)
                DialogueSystem.instance.dialogueContainer.root.SetActive(true);

            canvasGroup.blocksRaycasts = false;
            titleText.gameObject.SetActive(true);
            IsPlaying = false;
        }

        public IEnumerator PlayFadeOnlyRoutine()
        {
            yield return PlayFadeOnlyRoutine(defaultPanelColor, defaultFadeDuration, defaultTransitionHold);
        }

        public IEnumerator PlayFadeOnlyRoutine(float fadeDuration, float holdDuration)
        {
            yield return PlayFadeOnlyRoutine(defaultPanelColor, fadeDuration, holdDuration);
        }

        public IEnumerator PlayFadeOnlyRoutine(Color panelColor)
        {
            yield return PlayFadeOnlyRoutine(panelColor, defaultFadeDuration, defaultTransitionHold);
        }

        public IEnumerator PlayFadeOnlyRoutine(Color panelColor, float fadeDuration, float holdDuration)
        {
            if (canvasGroup == null)
            {
                Debug.LogWarning("TitleCardController missing canvasGroup.");
                yield break;
            }

            IsPlaying = true;
            canvasGroup.blocksRaycasts = true;
            ApplyPanelColor(panelColor);

            if (titleText != null)
            {
                titleText.text = "";
                titleText.gameObject.SetActive(false);
            }

            yield return Fade(0f, 1f, fadeDuration);
            yield return new WaitForSeconds(holdDuration);
            yield return Fade(1f, 0f, fadeDuration);

            if (titleText != null)
                titleText.gameObject.SetActive(true);

            canvasGroup.blocksRaycasts = false;
            IsPlaying = false;
        }

        private void ApplyPanelColor(Color color)
        {
            if (panelImage == null && root != null)
                panelImage = root.GetComponent<Image>();
            if (panelImage != null)
                panelImage.color = color;
        }

        public static Color ParseHtmlColor(string html, Color fallback)
        {
            if (!string.IsNullOrWhiteSpace(html) && ColorUtility.TryParseHtmlString(html, out Color c))
                return c;

            return fallback;
        }

        private IEnumerator Fade(float from, float to, float duration)
        {
            float time = 0f;
            canvasGroup.alpha = from;

            if (duration <= 0f)
            {
                canvasGroup.alpha = to;
                yield break;
            }

            while (time < duration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                canvasGroup.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }

            canvasGroup.alpha = to;
        }
    }
}
