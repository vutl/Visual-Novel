using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DIALOGUE
{
    public class DialogueSystem : MonoBehaviour
    {
        [Header("Single Portrait Layout")]
        [SerializeField] private float portraitMaxWidthRatio = 0.72f;
        [SerializeField] private float portraitMaxHeightRatio = 1.14f;
        [SerializeField] private Vector2 portraitOffset = new Vector2(0f, -138f);

        [Header("Group Portrait Layout")]
        [SerializeField] private Vector2[] groupPortraitOffsets =
        {
            new Vector2(-250f, -168f),
            new Vector2(0f, -128f),
            new Vector2(250f, -168f)
        };
        [SerializeField] private float[] groupPortraitWidthRatios = { 0.28f, 0.34f, 0.28f };
        [SerializeField] private float[] groupPortraitHeightRatios = { 0.88f, 1.02f, 0.88f };

        public DialogueContainer dialogueContainer = new DialogueContainer();
        private ConversationManager conversationManager;
        private TextArchitect architect;

        public static DialogueSystem instance { get; private set; }

        public delegate void DialogueSystemEvent();
        public event DialogueSystemEvent onUserPrompt_Next;

        public bool isRunningConversation => conversationManager.isRunning;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                Initialize();
            }
            else
            {
                DestroyImmediate(gameObject);
            }
        }

        private bool _initialized = false;

        private void Initialize()
        {
            if (_initialized)
                return;

            architect = new TextArchitect(dialogueContainer.dialogueText);
            conversationManager = new ConversationManager(architect);
            EnsureGroupPortraitObjects();
            HideAllCharacterPortraits();
            _initialized = true;
        }

        public void OnUserPrompt_Next()
        {
            onUserPrompt_Next?.Invoke();
        }

        public void ShowSpeakerName(string speakerName = "", Color nameColor = default)
        {
            if (string.IsNullOrEmpty(speakerName) || speakerName.ToLower() != "narrator")
                dialogueContainer.nameContainer.Show(speakerName, nameColor);
            else
                HideSpeakerName();
        }

        public void HideSpeakerName() => dialogueContainer.nameContainer.Hide();

        public void Say(List<DialogueLineData> lines)
        {
            conversationManager.StartConversation(lines);
        }

        public void ShowCharacterDisplay(DialogueLineData lineData)
        {
            if (lineData == null)
            {
                HideAllCharacterPortraits();
                return;
            }

            switch (lineData.characterDisplayMode)
            {
                case CharacterDisplayMode.Single:
                    ShowCharacterPortrait(lineData.characterSprite);
                    break;
                case CharacterDisplayMode.Group:
                    ShowGroupCharacterPortraits(lineData.groupCharacterSprites);
                    break;
                default:
                    HideAllCharacterPortraits();
                    break;
            }
        }

        public void ShowCharacterPortrait(Sprite sprite)
        {
            if (sprite == null || dialogueContainer.characterPortrait == null)
            {
                HideAllCharacterPortraits();
                return;
            }

            HideGroupCharacterPortraits();

            Image portrait = dialogueContainer.characterPortrait;
            portrait.gameObject.SetActive(true);
            portrait.sprite = sprite;
            portrait.preserveAspect = true;
            FitPortraitToSafeBounds(portrait, portraitOffset, portraitMaxWidthRatio, portraitMaxHeightRatio);
        }

        public void HideCharacterPortrait()
        {
            if (dialogueContainer.characterPortrait != null)
                dialogueContainer.characterPortrait.gameObject.SetActive(false);
        }

        public void ShowGroupCharacterPortraits(List<Sprite> sprites)
        {
            EnsureGroupPortraitObjects();

            if (dialogueContainer.groupCharacterRoot == null || dialogueContainer.groupCharacterPortraits.Count == 0)
            {
                HideAllCharacterPortraits();
                return;
            }

            bool hasAtLeastOneSprite = false;
            for (int i = 0; i < dialogueContainer.groupCharacterPortraits.Count; i++)
            {
                Image portrait = dialogueContainer.groupCharacterPortraits[i];
                if (portrait == null)
                    continue;

                Sprite sprite = (sprites != null && i < sprites.Count) ? sprites[i] : null;
                if (sprite == null)
                {
                    portrait.gameObject.SetActive(false);
                    continue;
                }

                hasAtLeastOneSprite = true;
                portrait.gameObject.SetActive(true);
                portrait.sprite = sprite;
                portrait.preserveAspect = true;
                FitPortraitToSafeBounds(
                    portrait,
                    GetArrayValue(groupPortraitOffsets, i, Vector2.zero),
                    GetArrayValue(groupPortraitWidthRatios, i, 0.28f),
                    GetArrayValue(groupPortraitHeightRatios, i, 0.88f)
                );
            }

            HideCharacterPortrait();
            dialogueContainer.groupCharacterRoot.SetActive(hasAtLeastOneSprite);

            if (!hasAtLeastOneSprite)
                HideAllCharacterPortraits();
        }

        public void HideGroupCharacterPortraits()
        {
            if (dialogueContainer.groupCharacterRoot != null)
                dialogueContainer.groupCharacterRoot.SetActive(false);

            if (dialogueContainer.groupCharacterPortraits == null)
                return;

            for (int i = 0; i < dialogueContainer.groupCharacterPortraits.Count; i++)
            {
                if (dialogueContainer.groupCharacterPortraits[i] != null)
                    dialogueContainer.groupCharacterPortraits[i].gameObject.SetActive(false);
            }
        }

        public void HideAllCharacterPortraits()
        {
            HideCharacterPortrait();
            HideGroupCharacterPortraits();
        }

        private void FitPortraitToSafeBounds(Image portrait, Vector2 offset, float widthRatio, float heightRatio)
        {
            RectTransform portraitRect = portrait.rectTransform;
            if (portraitRect == null)
                return;

            portrait.SetNativeSize();
            portraitRect.anchoredPosition = offset;
            portraitRect.localScale = Vector3.one;

            RectTransform parentRect = portraitRect.parent as RectTransform;
            if (parentRect == null)
                return;

            Vector2 portraitSize = portraitRect.sizeDelta;
            if (portraitSize.x <= 0f || portraitSize.y <= 0f)
                return;

            float maxWidth = parentRect.rect.width * widthRatio;
            float maxHeight = parentRect.rect.height * heightRatio;
            if (maxWidth <= 0f || maxHeight <= 0f)
                return;

            float scale = Mathf.Min(maxWidth / portraitSize.x, maxHeight / portraitSize.y);
            if (scale <= 0f)
                return;

            portraitRect.sizeDelta = portraitSize * scale;
        }

        private void EnsureGroupPortraitObjects()
        {
            if (dialogueContainer.groupCharacterRoot != null && dialogueContainer.groupCharacterPortraits != null && dialogueContainer.groupCharacterPortraits.Count == 3)
                return;

            RectTransform charactersLayer = dialogueContainer.characterPortrait != null
                ? dialogueContainer.characterPortrait.transform.parent as RectTransform
                : null;

            if (charactersLayer == null)
                return;

            dialogueContainer.groupCharacterPortraits ??= new List<Image>();

            if (dialogueContainer.groupCharacterRoot == null)
            {
                GameObject root = new GameObject("Group Portrait Root", typeof(RectTransform));
                RectTransform rootRect = root.GetComponent<RectTransform>();
                rootRect.SetParent(charactersLayer, false);
                rootRect.anchorMin = Vector2.zero;
                rootRect.anchorMax = Vector2.one;
                rootRect.offsetMin = Vector2.zero;
                rootRect.offsetMax = Vector2.zero;
                dialogueContainer.groupCharacterRoot = root;
            }

            while (dialogueContainer.groupCharacterPortraits.Count < 3)
            {
                int index = dialogueContainer.groupCharacterPortraits.Count;
                GameObject portraitObject = new GameObject($"Group Portrait {index + 1}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                RectTransform portraitRect = portraitObject.GetComponent<RectTransform>();
                portraitRect.SetParent(dialogueContainer.groupCharacterRoot.transform, false);
                portraitRect.anchorMin = new Vector2(0.5f, 0.5f);
                portraitRect.anchorMax = new Vector2(0.5f, 0.5f);
                portraitRect.pivot = new Vector2(0.5f, 0.5f);

                Image portraitImage = portraitObject.GetComponent<Image>();
                portraitImage.preserveAspect = true;
                dialogueContainer.groupCharacterPortraits.Add(portraitImage);
            }

            HideGroupCharacterPortraits();
        }

        private T GetArrayValue<T>(T[] values, int index, T fallback)
        {
            if (values == null || index < 0 || index >= values.Length)
                return fallback;

            return values[index];
        }
    }
}
