using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace DIALOGUE
{
    public class ConversationManager
    {
        private DialogueSystem dialogueSystem => DialogueSystem.instance;

        private Coroutine process = null;
        public bool isRunning => process != null;

        private TextArchitect architect = null;

        private bool userPrompt = false;

        public ConversationManager(TextArchitect architect)
        {
            this.architect = architect;
            dialogueSystem.onUserPrompt_Next += OnUserPrompt_Next;
        }

        private void OnUserPrompt_Next()
        {
            userPrompt = true;
        }

        public void StartConversation(List<DialogueLineData> conversation)
        {
            StopConversation(); // Stop any existing conversation before starting a new one

            process = dialogueSystem.StartCoroutine(RunningConversation(conversation));
        }

        public void StopConversation()
        {
            if (!isRunning)
                return;

            // Stop the conversation
            dialogueSystem.StopCoroutine(process);
            process = null;
        }

        IEnumerator RunningConversation(List<DialogueLineData> conversation)
        {
            for (int i = 0; i < conversation.Count; i++)
            {
                DialogueLineData lineData = conversation[i];
                if (string.IsNullOrWhiteSpace(lineData.RawFormat))
                    continue; // Skip empty lines
                dialogueSystem.ShowSpeakerName(lineData.SpeakerName, lineData.speakerColor);
                dialogueSystem.ShowCharacterDisplay(lineData);

                DIALOGUE_LINE line = DialogueParser.Parse(lineData.RawFormat);
                // Show dialogue
                if (line.hasDialogue)
                    yield return Line_RunDialogue(line);

                //Run any commands
                if (line.hasCommands)
                    yield return Line_RunCommands(line);
            }

            process = null;
        }

        IEnumerator Line_RunDialogue(DIALOGUE_LINE line)
        {
            //Build dialogue
            yield return BuildLineSegments(line.dialogue);

            //Wait for user input
            yield return WaitForUserInput();
        }

        IEnumerator Line_RunCommands(DIALOGUE_LINE line)
        {
            if (string.IsNullOrWhiteSpace(line.commands))
                yield break;

            string[] commands = line.commands.Split('+');

            for (int i = 0; i < commands.Length; i++)
            {
                string cmd = commands[i].Trim();
                if (string.IsNullOrWhiteSpace(cmd))
                    continue;

                TitleCardController controller = TitleCardController.instance;
                if (controller == null)
                    controller = Object.FindFirstObjectByType<TitleCardController>();

                if (cmd.StartsWith("ShowTitleCard("))
                {
                    string[] args = GetCommandArguments(cmd);
                    string titleText = args.Length > 0 ? args[0] : "";
                    Color panelColor = ParseColorOrDefault(args, 1, Color.white);
                    float fadeDuration = ParseFloatOrDefault(args, 2, -1f);
                    float holdDuration = ParseFloatOrDefault(args, 3, -1f);

                    if (controller != null)
                    {
                        if (fadeDuration > 0f && holdDuration >= 0f)
                            yield return controller.PlayRoutine(titleText, panelColor, fadeDuration, holdDuration);
                        else
                            yield return controller.PlayRoutine(titleText, panelColor);
                    }
                    else
                        Debug.LogWarning("Could not find TitleCardController in scene.");

                    continue;
                }

                if (cmd == "TransitionFade" || cmd.StartsWith("TransitionFade("))
                {
                    string[] args = GetCommandArguments(cmd);
                    Color panelColor = ParseColorOrDefault(args, 0, Color.white);
                    float fadeDuration = ParseFloatOrDefault(args, 1, -1f);
                    float holdDuration = ParseFloatOrDefault(args, 2, -1f);

                    if (controller != null)
                    {
                        if (fadeDuration > 0f && holdDuration >= 0f)
                            yield return controller.PlayFadeOnlyRoutine(panelColor, fadeDuration, holdDuration);
                        else
                            yield return controller.PlayFadeOnlyRoutine(panelColor);
                    }
                    else
                        Debug.LogWarning("Could not find TitleCardController in scene.");

                    continue;
                }

                if (cmd.StartsWith("PlaySFX("))
                {
                    string[] args = GetCommandArguments(cmd);
                    string sfxName = args.Length > 0 ? args[0] : "";
                    Debug.Log($"PlaySFX: {sfxName}");
                    continue;
                }

                Debug.Log($"Unhandled command: {cmd}");
            }
        }

        private string[] GetCommandArguments(string command)
        {
            int start = command.IndexOf('(');
            int end = command.LastIndexOf(')');

            if (start < 0 || end <= start)
                return new string[0];

            string inside = command.Substring(start + 1, end - start - 1).Trim();
            if (string.IsNullOrWhiteSpace(inside))
                return new string[0];

            string[] tokens = inside.Split(',');
            for (int i = 0; i < tokens.Length; i++)
                tokens[i] = tokens[i].Trim();

            return tokens;
        }

        private float ParseFloatOrDefault(string[] args, int index, float fallback)
        {
            if (args == null || index < 0 || index >= args.Length)
                return fallback;

            if (float.TryParse(args[index], out float value))
                return value;

            return fallback;
        }

        private Color ParseColorOrDefault(string[] args, int index, Color fallback)
        {
            if (args == null || index < 0 || index >= args.Length)
                return fallback;

            if (ColorUtility.TryParseHtmlString(args[index], out Color parsed))
                return parsed;

            return fallback;
        }

        IEnumerator BuildLineSegments(DL_DIALOGUE_DATA line)
        {
            for (int i = 0; i < line.segments.Count; i++)
            {
                DL_DIALOGUE_DATA.DIALOGUE_SEGMENT segment = line.segments[i];

                yield return WaitForDialogueSegmentSignalToBeTriggered(segment);

                yield return BuildDialogue(segment.dialogue, segment.appendText);
            }
        }

        IEnumerator WaitForDialogueSegmentSignalToBeTriggered(DL_DIALOGUE_DATA.DIALOGUE_SEGMENT segment)
        {
            switch (segment.startSignal)
            {
                case DL_DIALOGUE_DATA.DIALOGUE_SEGMENT.StartSignal.C:
                case DL_DIALOGUE_DATA.DIALOGUE_SEGMENT.StartSignal.A:
                    yield return WaitForUserInput(); // Wait for user input to continue
                    break;
                case DL_DIALOGUE_DATA.DIALOGUE_SEGMENT.StartSignal.WC:
                case DL_DIALOGUE_DATA.DIALOGUE_SEGMENT.StartSignal.WA:
                    yield return new WaitForSeconds(segment.signalDelay); // Wait for the specified delay
                    break;
                default:
                    break;

            }
        }

        IEnumerator BuildDialogue(string dialogue, bool append = false)
        {
            List<string> pages = architect.Paginate(dialogue, append);

            for (int pageIndex = 0; pageIndex < pages.Count; pageIndex++)
            {
                architect.Build(pages[pageIndex]);

                while (architect.isBuilding)
                {
                    if (userPrompt)
                    {
                        if (!architect.hurryUp)
                            architect.hurryUp = true; // Set hurry up to true if user prompts
                        else
                            architect.ForceComplete(); // Force complete if already hurrying up

                        userPrompt = false; // Reset user prompt
                    }
                    yield return null; // Wait for the next frame
                }

                if (pageIndex < pages.Count - 1)
                {
                    yield return WaitForUserInput();
                    architect.tmpro.pageToDisplay = 1;
                }
            }
        }

        IEnumerator WaitForUserInput()
        {
            while (!userPrompt)
                yield return null; // Wait for user input
                
            userPrompt = false; // Reset user prompt after processing
        }
    }
}

