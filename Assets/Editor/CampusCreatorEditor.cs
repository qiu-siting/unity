using UnityEngine;
using UnityEditor;

/// <summary>
/// 校园创建器编辑器工具
/// 用于在Unity编辑器中快速清理和重建校园场景
/// </summary>
public class CampusCreatorEditor : EditorWindow
{
    /// <summary>
    /// 获取或创建 CampusCreatorOptimized 组件
    /// </summary>
    private static CampusCreatorOptimized GetOrCreateCreator()
    {
        CampusCreatorOptimized[] creators = Object.FindObjectsOfType<CampusCreatorOptimized>();
        
        if (creators.Length > 0)
        {
            return creators[0];
        }

        // 如果没有找到，创建一个新的
        GameObject creatorObj = new GameObject("校园创建器");
        CampusCreatorOptimized creator = creatorObj.AddComponent<CampusCreatorOptimized>();
        creator.createOnStart = false;
        Selection.activeGameObject = creatorObj;
        
        return creator;
    }

    [MenuItem("Tools/校园创建器/一键创建校园场景")]
    public static void CreateCampusScene()
    {
        // 清理旧的校园场景对象
        GameObject oldRoot = GameObject.Find("校园场景");
        if (oldRoot != null)
        {
            Object.DestroyImmediate(oldRoot);
        }

        // 获取或创建组件
        CampusCreatorOptimized creator = GetOrCreateCreator();

        // 生成校园场景
        creator.CreateOptimizedCampus();

        Debug.Log("[校园创建器] 校园场景创建完成！请查看Scene视图。");
        
        // 聚焦到Scene视图
        EditorApplication.ExecuteMenuItem("Window/General/Scene");
    }

    [MenuItem("Tools/校园创建器/清理并重建场景")]
    public static void CleanAndRebuild()
    {
        CampusCreatorOptimized creator = GetOrCreateCreator();
        
        creator.ClearOldCampus();
        creator.CreateOptimizedCampus();

        Debug.Log("[校园创建器] 完成！");
        EditorApplication.ExecuteMenuItem("Window/General/Scene");
    }

    [MenuItem("Tools/校园创建器/清理场景")]
    public static void CleanScene()
    {
        CampusCreatorOptimized creator = GetOrCreateCreator();
        creator.ClearOldCampus();

        Debug.Log("[校园创建器] 场景已清理！");
    }

    [MenuItem("Tools/校园创建器/重建场景")]
    public static void RebuildScene()
    {
        CampusCreatorOptimized creator = GetOrCreateCreator();
        creator.CreateOptimizedCampus();

        Debug.Log("[校园创建器] 场景已重建！");
        EditorApplication.ExecuteMenuItem("Window/General/Scene");
    }
}
