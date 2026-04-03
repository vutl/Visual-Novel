using UnityEngine;

namespace DIALOGUE
{
    public class DialogueParser
    {
        public static DIALOGUE_LINE Parse(string rawLine)
        {
            Debug.Log($"Parsing line: {rawLine}");

            (string speaker, string dialogue, string commands) = RipContent(rawLine);

            Debug.Log($"Speaker = '{speaker}'\nDialogue = '{dialogue}'\nCommands = '{commands}'");

            return new DIALOGUE_LINE(speaker, dialogue, commands);
        }

        private static (string speaker, string dialogue, string commands) RipContent(string rawLine)
        {
            if (string.IsNullOrWhiteSpace(rawLine))
                return ("", "", "");

            string speaker = "";
            string dialogue = "";
            string commands = "";

            int dialogueStart = -1;
            int dialogueEnd = -1;
            bool isEscaped = false;

            for (int i = 0; i < rawLine.Length; i++)
            {
                char current = rawLine[i];
                if (current == '\\')
                {
                    isEscaped = !isEscaped;
                }
                else if (current == '"' && !isEscaped)
                {
                    if (dialogueStart == -1)
                        dialogueStart = i;
                    else
                    {
                        dialogueEnd = i;
                        break;
                    }
                }
                else
                {
                    isEscaped = false;
                }
            }

            // Parse canonical format: speaker "dialogue" commands
            if (dialogueStart != -1 && dialogueEnd != -1 && dialogueEnd > dialogueStart)
            {
                speaker = rawLine.Substring(0, dialogueStart).Trim();
                dialogue = rawLine.Substring(dialogueStart + 1, dialogueEnd - dialogueStart - 1).Replace("\\\"", "\"");
                commands = rawLine.Substring(dialogueEnd + 1).Trim();

                return (speaker, dialogue, commands);
            }

            // No dialogue quotes => treat as command-only line.
            commands = rawLine.Trim();

            return (speaker, dialogue, commands);
        }
    }
}
