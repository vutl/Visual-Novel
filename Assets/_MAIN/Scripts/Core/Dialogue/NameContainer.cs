using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace DIALOGUE
{
    [System.Serializable]
    /// <summary>
    /// The box that holds the name text on screen. Part of the dialogue system
    /// </summary>
    public class NameContainer
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TextMeshProUGUI nameText;
        public void Show(string nameToShow = "", Color nameColor = default)
        {
            root.SetActive(true);

            if (nameToShow != string.Empty)
                nameText.text = nameToShow;
            if (nameColor != default)
                nameText.color = nameColor;
        }

        public void Hide()
        {
            root.SetActive(false);
        }
    }
}

