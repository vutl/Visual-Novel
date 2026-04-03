using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DIALOGUE;
using DIALOGUE.Database;

public class SceneRunner : MonoBehaviour
{
    [Header("Data Input")]
    public TextAsset sceneJsonFile;
    public string targetSceneID = "";

    [Header("Database (Tạm thời)")]
    public List<CharacterSO> characterDatabase = new List<CharacterSO>();

    private SceneData.SceneDataCollection cachedCollection;
    private SceneData currentSceneData;

    void Start()
    {
        if (sceneJsonFile == null)
            return;

        CacheSceneCollection();
        if (cachedCollection == null || cachedCollection.Scenes == null || cachedCollection.Scenes.Count == 0)
        {
            Debug.LogError("Could not load scene collection from JSON.");
            return;
        }

        if (string.IsNullOrWhiteSpace(targetSceneID))
            targetSceneID = cachedCollection.Scenes[0].SceneID;

        PlayScene(targetSceneID);
    }

    public void PlayScene()
    {
        PlayScene(targetSceneID);
    }

    public void PlayScene(string sceneID)
    {
        if (cachedCollection == null)
            CacheSceneCollection();

        currentSceneData = GetSceneByID(sceneID);
        if (currentSceneData == null)
        {
            Debug.LogError($"SceneID not found: {sceneID}");
            return;
        }

        StopAllCoroutines();
        StartCoroutine(RunScene(currentSceneData));
    }

    private IEnumerator RunScene(SceneData sceneData)
    {
        if (sceneData.SceneTitleCard != null && sceneData.SceneTitleCard.Enabled)
        {
            TitleCardController controller = TitleCardController.instance;
            if (controller == null)
                controller = FindFirstObjectByType<TitleCardController>();

            if (controller != null)
            {
                Color bg = TitleCardController.ParseHtmlColor(sceneData.SceneTitleCard.BackgroundColor, Color.white);
                Color fg = TitleCardController.ParseHtmlColor(sceneData.SceneTitleCard.TextColor, Color.black);

                yield return controller.PlayRoutine(
                    sceneData.SceneTitleCard.Text,
                    bg,
                    fg,
                    sceneData.SceneTitleCard.FadeDuration,
                    sceneData.SceneTitleCard.HoldDuration
                );
            }
        }

        List<DialogueLineData> linesToPlay = BuildRuntimeLines(sceneData);

        DialogueSystem.instance.Say(linesToPlay);

        yield return new WaitUntil(() => !DialogueSystem.instance.isRunningConversation);

        HandleSceneEnd(sceneData);
    }

    private void CacheSceneCollection()
    {
        if (sceneJsonFile == null)
            return;

        string rawJson = NormalizeSpeakerIdValues(sceneJsonFile.text);
        if (string.IsNullOrWhiteSpace(rawJson))
            return;

        string trimmed = rawJson.TrimStart();

        if (trimmed.StartsWith("{"))
        {
            SceneData singleScene = JsonUtility.FromJson<SceneData>(rawJson);
            cachedCollection = new SceneData.SceneDataCollection
            {
                Scenes = new List<SceneData> { singleScene }
            };
            return;
        }

        if (trimmed.StartsWith("["))
        {
            string wrappedJson = "{\"Scenes\":" + rawJson + "}";
            cachedCollection = JsonUtility.FromJson<SceneData.SceneDataCollection>(wrappedJson);
        }
    }

    private List<DialogueLineData> BuildRuntimeLines(SceneData sceneData)
    {
        List<DialogueLineData> linesToPlay = new List<DialogueLineData>();
        if (sceneData == null || sceneData.Lines == null)
            return linesToPlay;

        foreach (DialogueLineData lineData in sceneData.Lines)
        {
            DialogueLineData newLine = new DialogueLineData
            {
                Dialogue = lineData.Dialogue,
                Commands = lineData.Commands,
                Expression = lineData.Expression
            };

            // New schema: explicit Name in JSON wins.
            if (!string.IsNullOrWhiteSpace(lineData.Name))
            {
                newLine.SpeakerName = lineData.Name;
            }
            // Old/new schema fallback: map SpeakerID to CharacterSO.
            else if (!string.IsNullOrWhiteSpace(lineData.SpeakerID))
            {
                CharacterSO character = GetCharacterByID(lineData.SpeakerID);
                if (character != null)
                {
                    newLine.SpeakerName = character.displayName;
                    newLine.speakerColor = character.nameColor;
                    newLine.characterSprite = character.GetSprite(GetExpressionConvertedByString(newLine.Expression));
                }
            }

            if (string.IsNullOrWhiteSpace(newLine.Dialogue) && string.IsNullOrWhiteSpace(newLine.Commands))
                continue;

            linesToPlay.Add(newLine);
        }

        return linesToPlay;
    }

    private void HandleSceneEnd(SceneData sceneData)
    {
        if (sceneData?.OnSceneEnd == null)
            return;

        if (sceneData.OnSceneEnd.Action == "LoadNextScene" && !string.IsNullOrWhiteSpace(sceneData.OnSceneEnd.TargetSceneID))
        {
            targetSceneID = sceneData.OnSceneEnd.TargetSceneID;
            PlayScene(targetSceneID);
        }
    }

    private SceneData GetSceneByID(string sceneID)
    {
        if (cachedCollection == null || cachedCollection.Scenes == null)
            return null;

        return cachedCollection.Scenes.FirstOrDefault(s => s.SceneID == sceneID);
    }

    private string NormalizeSpeakerIdValues(string rawJson)
    {
        if (string.IsNullOrWhiteSpace(rawJson))
            return rawJson;

        // Converts numeric SpeakerID to string so JsonUtility can parse both old and new schemas.
        return Regex.Replace(rawJson, "\"SpeakerID\"\\s*:\\s*(\\d+)", "\"SpeakerID\": \"$1\"");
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