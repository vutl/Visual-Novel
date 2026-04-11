using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SceneData
{
    public string SceneID;
    public string InitialBackgroundID;
    public string InitialBGM;
    public SceneTitleCardData SceneTitleCard;
    public List<DialogueLineData> Lines;
    public SceneEndData OnSceneEnd;

    [System.Serializable]
    public class SceneDataCollection
    {
        public List<SceneData> Scenes;
    }
}

[System.Serializable]
public class SceneTitleCardData
{
    public bool Enabled = false;
    public string Text = "";
    public string BackgroundColor = "#FFFFFF";
    public string TextColor = "#000000";
    public float FadeDuration = 0.35f;
    public float HoldDuration = 1.0f;
}

[System.Serializable]
public class SceneEndData
{
    public string Action;
    public string TargetSceneID;
    public string TargetArc;
}

public enum CharacterDisplayMode
{
    None,
    Single,
    Group
}

[System.Serializable]
public class DialogueLineData
{
    public string SpeakerID;
    public string SpeakerName;
    public string Expression;
    public string Dialogue;
    public string Commands;
    public Color speakerColor = Color.white;
    public Sprite characterSprite;
    public CharacterDisplayMode characterDisplayMode = CharacterDisplayMode.None;
    public List<Sprite> groupCharacterSprites = new List<Sprite>();
    public string RawFormat
    {
        get
        {
            string result = "";

            if (!string.IsNullOrWhiteSpace(SpeakerName))
                result += SpeakerName.Trim();

            if (!string.IsNullOrWhiteSpace(Dialogue))
            {
                if (result.Length > 0)
                    result += " ";
                result += $"\"{Dialogue}\"";
            }

            if (!string.IsNullOrWhiteSpace(Commands))
            {
                if (result.Length > 0)
                    result += " ";
                result += Commands.Trim();
            }

            return result.Trim();
        }
    }
}
