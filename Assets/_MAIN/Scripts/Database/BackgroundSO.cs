using UnityEngine;
using UnityEngine.UI;

namespace DIALOGUE.Database
{
    [CreateAssetMenu(fileName = "New Background", menuName = "Visual Novel/Background SO")]
    public class BackgroundSO : ScriptableObject
    {
        public string backgroundID; // VD: "bg_school_morning"
        public string backgroundName; // Tên gợi nhớ
        public Texture2D backgroundSprite;
        public bool isUnlockableCG; // Đánh dấu nếu đây là CG cảnh đẹp cần lưu vào Gallery
    }
}
