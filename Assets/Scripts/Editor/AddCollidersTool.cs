using UnityEngine;
using UnityEditor;

public class AddAndRemoveCollidersTool
{
    [MenuItem("Tools/碰撞体工具/批量添加 MeshCollider %#k")] // Ctrl+Shift+K
    public static void AddCollidersToSelection()
    {
        foreach (GameObject obj in Selection.gameObjects)
        {
            AddColliderRecursive(obj.transform);
        }

        Debug.Log("已为选中物体及其子物体添加 MeshCollider！");
    }

    [MenuItem("Tools/碰撞体工具/批量删除 BoxCollider %#l")] // Ctrl+Shift+L
    public static void RemoveCollidersFromSelection()
    {
        foreach (GameObject obj in Selection.gameObjects)
        {
            RemoveColliderRecursive(obj.transform);
        }

        Debug.Log("已删除选中物体及其子物体上的所有 BoxCollider！");
    }

    private static void AddColliderRecursive(Transform t)
    {
        if (t.GetComponent<Collider>() == null)
        {
            if (t.GetComponent<Renderer>() != null)
            {
                t.gameObject.AddComponent<MeshCollider>();
            }
        }

        foreach (Transform child in t)
        {
            AddColliderRecursive(child);
        }
    }

    private static void RemoveColliderRecursive(Transform t)
    {
        Collider col = t.GetComponent<Collider>();
        if (col != null)
        {
            Object.DestroyImmediate(col);
        }

        foreach (Transform child in t)
        {
            RemoveColliderRecursive(child);
        }
    }
}

