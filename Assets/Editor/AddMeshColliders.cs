using UnityEngine;
using UnityEditor;

public class AddMeshColliders
{
    [MenuItem("Tools/Add Mesh Colliders To Selected")]
    static void AddColliders()
    {
        GameObject selected = Selection.activeGameObject;

        if (selected == null)
        {
            Debug.LogError("Please select a GameObject in the Hierarchy.");
            return;
        }

        int count = 0;

        MeshFilter[] meshFilters = selected.GetComponentsInChildren<MeshFilter>(true);

        foreach (MeshFilter meshFilter in meshFilters)
        {
            GameObject obj = meshFilter.gameObject;

            if (obj.GetComponent<MeshCollider>() == null)
            {
                MeshCollider collider = obj.AddComponent<MeshCollider>();
                collider.sharedMesh = meshFilter.sharedMesh;
                count++;
            }
        }

        Debug.Log($"Added Mesh Colliders to {count} objects.");
    }
}