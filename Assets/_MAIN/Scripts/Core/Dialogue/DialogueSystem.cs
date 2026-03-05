using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace DIALOGUE
{
    public class DialogueSystem : MonoBehaviour
    {
        public DialogueContainer dialogueContainer = new DialogueContainer();
        private ConversationManager conversationManager;
        private TextArchitect architect;

        public static DialogueSystem instance { get; private set; }

        public delegate void DialogueSystemEvent();
        public event DialogueSystemEvent onUserPrompt_Next;

        public bool isRunningConversation => conversationManager.isRunning;

        private List<string> conversation = new List<string>();


        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                Initialize();
            }
            else
                DestroyImmediate(gameObject);
        }

        bool _initialized = false;
        private void Initialize()
        {
            if (_initialized)
                return;

            architect = new TextArchitect(dialogueContainer.dialogueText);
            conversationManager = new ConversationManager(architect);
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
        public void ShowCharacterPortrait(Sprite sprite)
        {
            if (sprite != null && dialogueContainer.characterPortrait != null)
            {
                dialogueContainer.characterPortrait.gameObject.SetActive(true);
                dialogueContainer.characterPortrait.sprite = sprite;
            }
            else HideCharacterPortrait();
        }

        public void HideCharacterPortrait()
        {
            if (dialogueContainer.characterPortrait != null)
                dialogueContainer.characterPortrait.gameObject.SetActive(false);
        }
    }
}

