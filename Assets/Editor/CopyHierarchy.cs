
using System.Text;
using UnityEditor;
using UnityEngine;

public static class CopyHierarchy
{
    [MenuItem("Tools/Copy Selected Hierarchy")]
    private static void CopySelectedHierarchy()
    {
        GameObject selected = Selection.activeGameObject;

        if (selected == null)
        {
            Debug.LogWarning("Select a GameObject first.");
            return;
        }

        StringBuilder result = new StringBuilder();
        AppendHierarchy(selected.transform, result, 0);

        EditorGUIUtility.systemCopyBuffer = result.ToString();

        Debug.Log("Hierarchy copied to clipboard:\n" + result);
    }

    private static void AppendHierarchy(
        Transform current,
        StringBuilder result,
        int depth)
    {
        result.Append(' ', depth * 2);
        result.AppendLine(current.name);

        foreach (Transform child in current)
        {
            AppendHierarchy(child, result, depth + 1);
        }
    }
}
