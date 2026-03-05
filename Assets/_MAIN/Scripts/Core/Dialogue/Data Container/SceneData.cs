using System.Collections.Generic;
using DIALOGUE.Database;
using UnityEngine;

[System.Serializable]
public class SceneData
{
    public string SceneID;
    public string InitialBackgroundID;
    public string InitialBGM;
    public List<DialogueLineData> Lines;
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
    public string RawFormat 
        {
            get {
                string namePart = string.IsNullOrEmpty(SpeakerName) ? "" : SpeakerName + " ";
                return $"{namePart}\"{Dialogue}\" {Commands}".Trim();
            }
        }


}