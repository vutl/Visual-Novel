using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEditor.ProjectWindowCallback;

public class JsonCreator
{
    [MenuItem("Assets/Create/JSON File", false, 80)]
    public static void CreateJsonFile()
    {
        // Nội dung mặc định của file JSON khi mới tạo
        string initialContent = "{\n  \"name\": \"new_scenario\",\n  \"content\": \"\"\n}";
        
        // Icon mặc định (lấy icon text file của Unity cho đẹp)
        Texture2D icon = EditorGUIUtility.IconContent("TextAsset Icon").image as Texture2D;

        // Gọi hàm tạo file có chức năng cho phép đổi tên ngay lập tức (giống như tạo Script hay Folder)
        ProjectWindowUtil.StartNameEditingIfProjectWindowExists(
            0, 
            ScriptableObject.CreateInstance<DoCreateJsonFile>(), 
            "NewData.json", 
            icon, 
            null);
    }
}

// Lớp phụ trợ để xử lý việc lưu file sau khi người dùng gõ tên xong
class DoCreateJsonFile : EndNameEditAction
{
    public override void Action(int instanceId, string pathName, string resourceFile)
    {
        string initialContent = "{\n  \"id\": 0,\n  \"dialogue\": \"...\"\n}";
        File.WriteAllText(pathName, initialContent);
        AssetDatabase.ImportAsset(pathName);
        Object obj = AssetDatabase.LoadAssetAtPath<DefaultAsset>(pathName);
        ProjectWindowUtil.ShowCreatedAsset(obj);
    }
}