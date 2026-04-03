using UnityEngine;
using UnityEngine.InputSystem;

namespace DIALOGUE
{
    public class PlayerInputManager : MonoBehaviour
    {
        private bool missingDialogueSystemLogged = false;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
                PromptAdvance();
        }

        public void PromptAdvance()
        {
            if (DialogueSystem.instance == null)
            {
                if (!missingDialogueSystemLogged)
                {
                    Debug.LogWarning("PlayerInputManager: DialogueSystem.instance is null. Ensure a DialogueSystem exists and is initialized before prompting advance.");
                    missingDialogueSystemLogged = true;
                }
                return;
            }

            missingDialogueSystemLogged = false;
            DialogueSystem.instance.OnUserPrompt_Next();
        }
    }
}
