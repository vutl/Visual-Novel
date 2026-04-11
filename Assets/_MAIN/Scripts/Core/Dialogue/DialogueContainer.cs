using System.Collections.Generic;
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
        public GameObject groupCharacterRoot;
        public List<Image> groupCharacterPortraits = new List<Image>();

        public RawImage backgroundImage;
    }
    
}
