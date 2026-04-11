using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using DIALOGUE;
using DIALOGUE.Database;
using UnityEngine;

public class SceneRunner : MonoBehaviour
{
    [System.Serializable]
    private class SpeakerMapData
    {
        public List<SpeakerMapEntry> Speakers = new List<SpeakerMapEntry>();

        public SpeakerMapEntry GetByID(string speakerID)
        {
            if (string.IsNullOrWhiteSpace(speakerID) || Speakers == null)
                return null;

            return Speakers.FirstOrDefault(s => s.SpeakerID == speakerID);
        }
    }

    [System.Serializable]
    private class SpeakerMapEntry
    {
        public string SpeakerID = "";
        public string DisplayName = "";
        public bool HideNameBox = false;
    }

    private static readonly string SpeakerMapFilePath = Path.Combine(Application.dataPath, "gameData", "CharacterInfor", "SpeakerMap.json");

    [Header("Data Input")]
    public TextAsset sceneJsonFile;
    public string targetSceneID = "";

    [Header("Database (Tam thoi)")]
    public List<CharacterSO> characterDatabase = new List<CharacterSO>();
    public List<CharacterGroupSO> characterGroupDatabase = new List<CharacterGroupSO>();

    private SceneData.SceneDataCollection cachedCollection;
    private SpeakerMapData cachedSpeakerDatabase;
    private SceneData currentSceneData;

    private void Start()
    {
        if (sceneJsonFile == null)
            return;

        CacheSpeakerDatabase();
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
        if (cachedSpeakerDatabase == null)
            CacheSpeakerDatabase();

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

    private void CacheSpeakerDatabase()
    {
        if (cachedSpeakerDatabase != null)
            return;

        cachedSpeakerDatabase = new SpeakerMapData();

        if (!File.Exists(SpeakerMapFilePath))
        {
            Debug.LogWarning($"Speaker map file not found at path: {SpeakerMapFilePath}");
            return;
        }

        string rawJson = File.ReadAllText(SpeakerMapFilePath);
        if (string.IsNullOrWhiteSpace(rawJson))
            return;

        SpeakerMapData parsedData = JsonUtility.FromJson<SpeakerMapData>(rawJson);
        if (parsedData != null && parsedData.Speakers != null)
            cachedSpeakerDatabase = parsedData;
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
                SpeakerID = lineData.SpeakerID,
                Dialogue = lineData.Dialogue,
                Commands = lineData.Commands,
                Expression = lineData.Expression
            };

            SpeakerMapEntry speakerEntry = GetSpeakerByID(lineData.SpeakerID);
            if (speakerEntry != null && !speakerEntry.HideNameBox)
                newLine.SpeakerName = speakerEntry.DisplayName;

            if (!string.IsNullOrWhiteSpace(lineData.SpeakerID))
            {
                CharacterExpressionType expression = GetExpressionConvertedByString(newLine.Expression);

                CharacterGroupSO characterGroup = GetCharacterGroupByID(lineData.SpeakerID);
                if (characterGroup != null)
                {
                    if (string.IsNullOrWhiteSpace(newLine.SpeakerName) && (speakerEntry == null || !speakerEntry.HideNameBox))
                        newLine.SpeakerName = characterGroup.displayName;

                    newLine.speakerColor = characterGroup.nameColor;
                    newLine.groupCharacterSprites = characterGroup
                        .GetSprites(expression)
                        .Where(sprite => sprite != null)
                        .ToList();

                    if (newLine.groupCharacterSprites.Count > 0)
                        newLine.characterDisplayMode = CharacterDisplayMode.Group;
                }
                else
                {
                    CharacterSO character = GetCharacterByID(lineData.SpeakerID);
                    if (character != null)
                    {
                        if (string.IsNullOrWhiteSpace(newLine.SpeakerName) && (speakerEntry == null || !speakerEntry.HideNameBox))
                            newLine.SpeakerName = character.displayName;

                        newLine.speakerColor = character.nameColor;
                        newLine.characterSprite = character.GetSprite(expression);

                        if (newLine.characterSprite != null)
                            newLine.characterDisplayMode = CharacterDisplayMode.Single;
                    }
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

        return Regex.Replace(rawJson, "\"SpeakerID\"\\s*:\\s*(\\d+)", "\"SpeakerID\": \"$1\"");
    }

    private SpeakerMapEntry GetSpeakerByID(string speakerID)
    {
        if (cachedSpeakerDatabase == null)
            CacheSpeakerDatabase();

        return cachedSpeakerDatabase?.GetByID(speakerID);
    }

    private CharacterSO GetCharacterByID(string targetID)
    {
        if (string.IsNullOrWhiteSpace(targetID))
            return null;

        foreach (CharacterSO character in characterDatabase)
        {
            if (character != null && character.characterID == targetID)
                return character;
        }

        return null;
    }

    private CharacterGroupSO GetCharacterGroupByID(string targetID)
    {
        if (string.IsNullOrWhiteSpace(targetID))
            return null;

        foreach (CharacterGroupSO characterGroup in characterGroupDatabase)
        {
            if (characterGroup != null && characterGroup.speakerID == targetID)
                return characterGroup;
        }

        return null;
    }

    private CharacterExpressionType GetExpressionConvertedByString(string expressionStr)
    {
        if (string.IsNullOrWhiteSpace(expressionStr))
            return CharacterExpressionType.Normal;

        if (System.Enum.TryParse(expressionStr.Trim(), true, out CharacterExpressionType parsedExpression))
            return parsedExpression;

        return CharacterExpressionType.Normal;
    }
}
