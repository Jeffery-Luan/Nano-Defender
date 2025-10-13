using UnityEngine;
using UnityEditor;
using System.IO;

public class BatchSetTextureSize : EditorWindow
{
    private string folderPath = "Assets/map"; // 修改为你要批量修改的文件夹

    [MenuItem("Tools/Batch Set Texture Max Size")]
    static void Init()
    {
        BatchSetTextureSize window = (BatchSetTextureSize)EditorWindow.GetWindow(typeof(BatchSetTextureSize));
        window.titleContent = new GUIContent("Batch Texture Max Size");
        window.Show();
    }

    void OnGUI()
    {
        GUILayout.Label("批量修改贴图导入设置", EditorStyles.boldLabel);
        folderPath = EditorGUILayout.TextField("目标文件夹:", folderPath);

        if (GUILayout.Button("将所有贴图 Max Size 改为 512"))
        {
            int count = 0;
            string[] guids = AssetDatabase.FindAssets("t:Texture", new[] { folderPath });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null)
                {
                    importer.maxTextureSize = 512;
                    importer.textureCompression = TextureImporterCompression.CompressedHQ;
                    importer.SaveAndReimport();
                    count++;
                }
            }
            Debug.Log($"✅ 已修改 {count} 张贴图 (Max Size=512)");
        }
    }
}
