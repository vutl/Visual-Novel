using System.Collections.Generic;

namespace DIALOGUE.SaveSystem
{
    [System.Serializable]
    public class GameSaveData
    {
        public string saveSlotID;       // VD: "Slot_01"
        public string saveDate;         // Thời gian thực lúc save game
        public const int maxSlot = 5;

        public StoryProgressData storyProgress = new StoryProgressData();
        public VisualStateData visualState = new VisualStateData();
        public PlayerVariablesData playerVariables = new PlayerVariablesData();
    }

    // --- 1. LƯU TIẾN ĐỘ CỐT TRUYỆN ---
    [System.Serializable]
    public class StoryProgressData
    {
        public string currentScriptFile; // File kịch bản đang chạy (VD: "Chapter_1_Scene_2")
        public int currentLineIndex;     // Đang đọc đến dòng thứ mấy trong file (VD: 45)
    }

    // --- 2. LƯU TRẠNG THÁI MÀN HÌNH (Để khi load game, hình ảnh y nguyên) ---
    [System.Serializable]
    public class VisualStateData
    {
        public string currentBackgroundID; // Lưu ID của Background đang hiển thị
        public string currentBGM_ID;       // Nhạc nền đang phát

        // Danh sách các nhân vật đang đứng trên màn hình
        public List<CharacterOnScreenData> charactersOnScreen = new List<CharacterOnScreenData>();
    }

    [System.Serializable]
    public class CharacterOnScreenData
    {
        public string characterID;    // Ai đang trên màn hình?
        public string currentExpression; // Đang mang biểu cảm gì? (Để load đúng Sprite)
        public int positionIndex;     // Đứng ở đâu? (VD: 0 = Trái, 1 = Giữa, 2 = Phải)
    }

    // --- 3. LƯU BIẾN SỐ, ĐIỂM HẢO CẢM, RẼ NHÁNH ---
    [System.Serializable]
    public class PlayerVariablesData
    {
        // Unity JsonUtility mặc định không hỗ trợ Dictionary, 
        // nên ta dùng List của một struct tự định nghĩa chứa Key-Value
        public List<StringIntPair> affectionPoints = new List<StringIntPair>();
        public List<StringBoolPair> storyFlags = new List<StringBoolPair>();
    }

    [System.Serializable]
    public class StringIntPair
    {
        public string key;   // VD: "Affection_GirlA"
        public int value;    // VD: 15
    }

    [System.Serializable]
    public class StringBoolPair
    {
        public string key;   // VD: "HasMetBoss"
        public bool value;   // VD: true
    }
}