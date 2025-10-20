using UnityEngine;
using UnityEditor;

public class TagAllObjects : EditorWindow
{
    private string newTag = "Ground";

    [MenuItem("Tools/Tag All Objects")]
    public static void ShowWindow()
    {
        GetWindow<TagAllObjects>("Tag All Objects");
    }

    void OnGUI()
    {
        GUILayout.Label("Set Tag for All Objects in Scene", EditorStyles.boldLabel);

        newTag = EditorGUILayout.TagField("New Tag", newTag);

        if (GUILayout.Button("Set Tag"))
        {
            SetTagForAllObjects(newTag);
        }
    }

    private void SetTagForAllObjects(string tag)
    {
        if (!IsValidTag(tag))
        {
            Debug.LogError("Invalid tag: " + tag);
            return;
        }

        GameObject[] allObjects = FindObjectsOfType<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            obj.tag = tag;
        }

        Debug.Log("All objects have been tagged with: " + tag);
    }

    private bool IsValidTag(string tag)
    {
        foreach (string existingTag in UnityEditorInternal.InternalEditorUtility.tags)
        {
            if (existingTag == tag)
            {
                return true;
            }
        }
        return false;
    }
}