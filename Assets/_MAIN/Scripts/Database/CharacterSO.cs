using System.Collections.Generic;
using UnityEngine;

namespace DIALOGUE.Database
{
    public enum CharacterExpressionType
    {
        Normal,
        Happy,
        Sad,
        Angry,
        Surprised,
        Sleepy,
        Serious,
        Blank,
        Shy
    }

    [System.Serializable]
    public struct CharacterExpression
    {
        public CharacterExpressionType expressionName;
        public Sprite expressionSprite;
    }

    [CreateAssetMenu(fileName = "New Character", menuName = "Visual Novel/Character SO")]
    public class CharacterSO : ScriptableObject
    {
        public string characterID;
        public string displayName;
        public Color nameColor = Color.white;

        [Header("Sprites")]
        public List<CharacterExpression> expressions = new List<CharacterExpression>();

        public Sprite GetSprite(CharacterExpressionType expression)
        {
            Sprite sprite = GetExactSprite(expression);
            if (sprite != null)
                return sprite;

            if (expression != CharacterExpressionType.Normal)
            {
                sprite = GetExactSprite(CharacterExpressionType.Normal);
                if (sprite != null)
                    return sprite;
            }

            foreach (CharacterExpression exp in expressions)
            {
                if (exp.expressionSprite != null)
                    return exp.expressionSprite;
            }

            return null;
        }

        public string GetNameByID(string targetID)
        {
            if (characterID == targetID)
                return displayName;

            return null;
        }

        private Sprite GetExactSprite(CharacterExpressionType expression)
        {
            foreach (CharacterExpression exp in expressions)
            {
                if (exp.expressionName == expression)
                    return exp.expressionSprite;
            }

            return null;
        }
    }
}
