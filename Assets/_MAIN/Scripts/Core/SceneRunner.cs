using UnityEngine;
using System.Collections.Generic;
using DIALOGUE;
using DIALOGUE.Database;

public class SceneRunner : MonoBehaviour
{
    [Header("Data Input")]
    public TextAsset sceneJsonFile;

    [Header("Database (Tạm thời)")]
    public List<CharacterSO> characterDatabase = new List<CharacterSO>();

    void Start()
    {
        if (sceneJsonFile != null)
        {
            PlayScene();
        }
    }

    public void PlayScene()
    {
        SceneData sceneData = JsonUtility.FromJson<SceneData>(sceneJsonFile.text);
        List<DialogueLineData> linesToPlay = new List<DialogueLineData>();

        foreach (DialogueLineData lineData in sceneData.Lines)
        {
            DialogueLineData newLine = new DialogueLineData();
            newLine.Dialogue = lineData.Dialogue;
            newLine.Commands = lineData.Commands;

            // Tra cứu SO bằng ID
            if (!string.IsNullOrEmpty(lineData.SpeakerID))
            {
                CharacterSO character = GetCharacterByID(lineData.SpeakerID);
                if (character != null)
                {
                    newLine.SpeakerName = character.displayName;
                    newLine.speakerColor = character.nameColor;
                    newLine.Expression = lineData.Expression;
                    newLine.characterSprite = character.GetSprite(GetExpressionConvertedByString(newLine.Expression));
                }
            }
            linesToPlay.Add(newLine);
        }

        DialogueSystem.instance.Say(linesToPlay);
    }

    // Hàm hỗ trợ tìm kiếm nhân vật trong Database
    private CharacterSO GetCharacterByID(string targetID)
    {
        foreach (CharacterSO character in characterDatabase)
        {
            if (character.characterID == targetID)
            {
                return character;
            }
        }
        return null;
    }
    private CharacterExpressionType GetExpressionConvertedByString(string expressionStr)
    {
        if(expressionStr == "Normal")
            return CharacterExpressionType.Normal;
        else if(expressionStr == "Happy")
            return CharacterExpressionType.Happy;
        else if(expressionStr == "Sad")
            return CharacterExpressionType.Sad;
        else if(expressionStr == "Angry")
            return CharacterExpressionType.Angry;
        else if(expressionStr == "Surprised")
            return CharacterExpressionType.Surprised;
        else if(expressionStr == "Sleepy")
            return CharacterExpressionType.Sleepy;
        else
            return CharacterExpressionType.Normal; // Mặc định nếu không khớp
    }
}