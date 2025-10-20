using UnityEngine;
using UnityEditor;

public class CopyComponentsWindow : EditorWindow
{
    private GameObject sourcePrefab;
    private GameObject targetPrefab;

    [MenuItem("Tools/Copy Components from Prefab")]
    public static void ShowWindow()
    {
        GetWindow<CopyComponentsWindow>("Copy Components");
    }

    void OnGUI()
    {
        GUILayout.Label("Copy Components from One Prefab to Another", EditorStyles.boldLabel);

        sourcePrefab = (GameObject)EditorGUILayout.ObjectField("Source Prefab", sourcePrefab, typeof(GameObject), false);
        targetPrefab = (GameObject)EditorGUILayout.ObjectField("Target Prefab", targetPrefab, typeof(GameObject), false);

        if (GUILayout.Button("Copy Components"))
        {
            if (sourcePrefab != null && targetPrefab != null)
            {
                CopyComponentsFromOnePrefabToAnother();
            }
            else
            {
                EditorUtility.DisplayDialog("Error", "Please assign both Source Prefab and Target Prefab.", "OK");
            }
        }
    }

    void CopyComponentsFromOnePrefabToAnother()
    {
        // 获取源Prefab上的所有组件
        Component[] components = sourcePrefab.GetComponents<Component>();

        // 打开Prefab的编辑模式
        GameObject targetInstance = PrefabUtility.InstantiatePrefab(targetPrefab) as GameObject;

        // 移除目标Prefab上现有的组件
        foreach (Component component in targetInstance.GetComponents<Component>())
        {
            if (!(component is Transform))
            {
                DestroyImmediate(component);
            }
        }

        // 复制组件
        foreach (Component component in components)
        {
            if (!(component is Transform))
            {
                UnityEditorInternal.ComponentUtility.CopyComponent(component);
                UnityEditorInternal.ComponentUtility.PasteComponentAsNew(targetInstance);
            }
        }

        // 应用更改并保存Prefab
        PrefabUtility.SaveAsPrefabAsset(targetInstance, AssetDatabase.GetAssetPath(targetPrefab));
        DestroyImmediate(targetInstance);

        EditorUtility.DisplayDialog("Success", "Components copied successfully.", "OK");
        Debug.Log("Components copied successfully.");
    }
}