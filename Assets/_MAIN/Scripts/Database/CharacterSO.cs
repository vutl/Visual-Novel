using UnityEngine;
using System.Collections.Generic;

namespace DIALOGUE.Database
{
    public enum CharacterExpressionType
    {
        Normal,
        Happy,
        Sad,
        Angry,
        Surprised,
        Sleepy
        // Thêm các biểu cảm khác nếu cần
    }
    [System.Serializable]
    public struct CharacterExpression
    {
        public CharacterExpressionType expressionName; // VD: "Normal", "Happy", "Sad"
        public Sprite expressionSprite;
    }

    [CreateAssetMenu(fileName = "New Character", menuName = "Visual Novel/Character SO")]
    public class CharacterSO : ScriptableObject
    {
        public string characterID; // VD: "char_main_01" (Dùng để tra cứu ngầm)
        public string displayName; // VD: "Dương" (Hiện lên NameContainer)
        public Color nameColor = Color.white;

        [Header("Sprites")]
        public List<CharacterExpression> expressions = new List<CharacterExpression>();

        // Hàm hỗ trợ lấy Sprite theo tên cảm xúc
        public Sprite GetSprite(CharacterExpressionType expression)
        {
            foreach (var exp in expressions)
            {
                if (exp.expressionName == expression)
                    return exp.expressionSprite;
            }
            return null; // Trả về null nếu không tìm thấy
        }
        public string GetNameByID(string targetID)
        {
            if (characterID == targetID)
                return displayName;
            return null; // Trả về null nếu không tìm thấy
        }
    }
}