using System.Collections.Generic;
using UnityEngine;

namespace DIALOGUE.Database
{
    [System.Serializable]
    public class CharacterGroupExpression
    {
        public CharacterExpressionType expressionName;
        public List<Sprite> expressionSprites = new List<Sprite>();
    }

    [CreateAssetMenu(fileName = "New Character Group", menuName = "Visual Novel/Character Group SO")]
    public class CharacterGroupSO : ScriptableObject
    {
        public string speakerID;
        public string displayName;
        public Color nameColor = Color.white;

        [Header("Group Sprites")]
        public List<CharacterGroupExpression> expressions = new List<CharacterGroupExpression>();

        public List<Sprite> GetSprites(CharacterExpressionType expression)
        {
            List<Sprite> sprites = GetExactSprites(expression);
            if (HasSprites(sprites))
                return sprites;

            if (expression != CharacterExpressionType.Happy)
            {
                sprites = GetExactSprites(CharacterExpressionType.Happy);
                if (HasSprites(sprites))
                    return sprites;
            }

            foreach (CharacterGroupExpression exp in expressions)
            {
                if (HasSprites(exp.expressionSprites))
                    return exp.expressionSprites;
            }

            return new List<Sprite>();
        }

        private List<Sprite> GetExactSprites(CharacterExpressionType expression)
        {
            foreach (CharacterGroupExpression exp in expressions)
            {
                if (exp.expressionName == expression)
                    return exp.expressionSprites;
            }

            return new List<Sprite>();
        }

        private bool HasSprites(List<Sprite> sprites)
        {
            if (sprites == null)
                return false;

            for (int i = 0; i < sprites.Count; i++)
            {
                if (sprites[i] != null)
                    return true;
            }

            return false;
        }
    }
}
