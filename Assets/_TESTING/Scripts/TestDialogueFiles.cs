using UnityEngine;
using DIALOGUE;
using System.Collections.Generic;
public class TestDialogueFiles : MonoBehaviour
{
    [SerializeField] private TextAsset fileToRead = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
        {
            StartConversation();
        }

    void StartConversation()
    {
        List<string> lines = FileManager.ReadTextAsset(fileToRead);

        //DialogueSystem.instance.Say(lines);
    }
}
