using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DIALOGUE.Database;

namespace DIALOGUE
{
    [System.Serializable]
    public class DialogueContainer
    {
        public GameObject root;
        public TextMeshProUGUI dialogueText;

        public NameContainer nameContainer = new NameContainer();
        public Image characterPortrait;

        public RawImage backgroundImage;
    }
    
}
