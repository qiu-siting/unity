using UnityEngine;
using UnityEditor;

/// <summary>
/// 校园创建器编辑器窗口
/// 在编辑模式下生成和清理校园场景
/// </summary>
public class CampusCreatorWindow : EditorWindow
{
    private CampusCreatorOptimized creator;
    private bool showDebugInfo = false;

    [MenuItem("Tools/校园创建器/打开控制面板")]
    public static void ShowWindow()
    {
        var window = GetWindow<CampusCreatorWindow>("校园创建器");
        window.minSize = new Vector2(300, 200);
    }

    void OnEnable()
    {
        CampusCreatorOptimized[] creators = FindObjectsOfType<CampusCreatorOptimized>();
        if (creators.Length > 0)
        {
            creator = creators[0];
        }
    }

    void OnGUI()
    {
        GUILayout.Space(10);
        GUILayout.Label("校园场景创建器", EditorStyles.boldLabel);
        GUILayout.Space(5);

        creator = EditorGUILayout.ObjectField("创建器组件", creator, typeof(CampusCreatorOptimized), true) as CampusCreatorOptimized;

        if (creator == null)
        {
            GUILayout.Space(10);
            EditorGUILayout.HelpBox("场景中未找到 CampusCreatorOptimized 组件。\n请在场景中创建一个空对象并添加该组件。", MessageType.Info);

            GUILayout.Space(10);
            if (GUILayout.Button("自动创建组件"))
            {
                GameObject creatorObj = new GameObject("校园创建器");
                creator = creatorObj.AddComponent<CampusCreatorOptimized>();
                creator.createOnStart = false;
                Selection.activeGameObject = creatorObj;
            }
            return;
        }

        GUILayout.Space(15);

        GUI.backgroundColor = new Color(0.4f, 0.8f, 0.4f);
        if (GUILayout.Button("▶ 生成校园场景", GUILayout.Height(40)))
        {
            GenerateCampus();
        }

        GUI.backgroundColor = Color.white;
        GUILayout.Space(10);

        GUILayout.BeginHorizontal();
        GUI.backgroundColor = new Color(0.8f, 0.4f, 0.4f);
        if (GUILayout.Button("清理场景"))
        {
            ClearCampus();
        }

        GUI.backgroundColor = new Color(0.4f, 0.6f, 0.9f);
        if (GUILayout.Button("重建场景"))
        {
            GenerateCampus();
        }
        GUI.backgroundColor = Color.white;
        GUILayout.EndHorizontal();

        GUILayout.Space(15);
        GUILayout.Label("设置", EditorStyles.boldLabel);
        creator.createOnStart = EditorGUILayout.Toggle("启动时自动生成", creator.createOnStart);
        showDebugInfo = EditorGUILayout.Foldout(showDebugInfo, "调试信息");

        if (showDebugInfo)
        {
            EditorGUI.indentLevel++;
            GUILayout.Label($"场景物体数量: {GameObject.FindObjectsOfType<GameObject>().Length}");
            GUILayout.Label($"CampusRoot: {(GameObject.Find("校园场景") != null ? "存在" : "不存在")}");
            EditorGUI.indentLevel--;
        }

        GUILayout.Space(10);
        EditorGUILayout.HelpBox("提示: 点击'生成校园场景'即可在编辑模式下创建校园。", MessageType.Info);
    }

    void GenerateCampus()
    {
        if (creator == null)
        {
            Debug.LogError("[校园创建器] 未找到组件！");
            return;
        }

        creator.ClearOldCampus();
        creator.CreateOptimizedCampus();
        Debug.Log("[校园创建器] 校园场景生成完成！");
        EditorApplication.ExecuteMenuItem("Window/General/Scene");
    }

    void ClearCampus()
    {
        if (creator == null)
        {
            Debug.LogError("[校园创建器] 未找到组件！");
            return;
        }

        creator.ClearOldCampus();
        Debug.Log("[校园创建器] 场景已清理！");
    }
}
