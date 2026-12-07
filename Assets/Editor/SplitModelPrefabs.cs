using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SplitModelPrefabs
{
    private const string Menu = "Assets/Create One Prefab per FBX Prop";

    [MenuItem(Menu, true)]
    private static bool CanExport()
    {
        return Selection.activeObject is GameObject model
            && AssetDatabase.IsMainAsset(model)
            && AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(model)) is ModelImporter;
    }

    [MenuItem(Menu)]
    private static void Export()
    {
        if (!CanExport())
            return;

        var model = (GameObject)Selection.activeObject;
        string assetPath = AssetDatabase.GetAssetPath(model);
        string parentFolder = Path.GetDirectoryName(assetPath).Replace('\\', '/');
        string folderName = Path.GetFileNameWithoutExtension(assetPath) + "_PropPrefabs";

        var preview = EditorSceneManager.NewPreviewScene();
        try
        {
            var imported = (GameObject)PrefabUtility.InstantiatePrefab(model, preview);
            PrefabUtility.UnpackPrefabInstance(
                imported, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

            var props = new List<Transform>();
            foreach (Transform child in imported.transform)
                FindProps(child, props);

            if (props.Count < 2)
            {
                Debug.LogWarning(
                    $"Found {props.Count} separate prop branches in {assetPath}. " +
                    "Expand the FBX hierarchy to check whether it contains independent " +
                    "renderers or one combined mesh.", model);
                return;
            }

            string outputFolder = parentFolder + "/" + folderName;
            if (!AssetDatabase.IsValidFolder(outputFolder))
            {
                string guid = AssetDatabase.CreateFolder(parentFolder, folderName);
                if (string.IsNullOrEmpty(guid))
                    throw new IOException("Could not create " + outputFolder);
                outputFolder = AssetDatabase.GUIDToAssetPath(guid);
            }

            int saved = 0;
            foreach (Transform prop in props)
            {
                string name = SafeFileName(prop.name);
                string prefabPath = AssetDatabase.GenerateUniqueAssetPath(
                    $"{outputFolder}/{name}.prefab");

                var root = new GameObject(Path.GetFileNameWithoutExtension(prefabPath));
                SceneManager.MoveGameObjectToScene(root, preview);
                try
                {
                    Transform parent = CopyAncestorTransforms(prop, root.transform);

                    GameObject copy = Object.Instantiate(prop.gameObject, parent, false);
                    copy.name = prop.name;
                    copy.transform.localPosition = Vector3.zero;
                    PrefabUtility.SaveAsPrefabAsset(root, prefabPath, out bool success);
                    if (success)
                        saved++;
                    else
                        Debug.LogError("Could not save " + prefabPath, model);
                }
                finally
                {
                    Object.DestroyImmediate(root);
                }
            }

            Debug.Log($"Created {saved} of {props.Count} prop prefabs in {outputFolder}.", model);
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(preview);
        }
    }

    private static void FindProps(Transform node, List<Transform> props)
    {
        var filter = node.GetComponent<MeshFilter>();
        var skinned = node.GetComponent<SkinnedMeshRenderer>();
        var lod = node.GetComponent<LODGroup>();

        if ((filter != null && filter.sharedMesh != null &&
             node.GetComponent<MeshRenderer>() != null)
            || (skinned != null && skinned.sharedMesh != null)
            || (lod != null && node.GetComponentInChildren<Renderer>(true) != null))
        {
            props.Add(node);
            return;
        }

        foreach (Transform child in node)
            FindProps(child, props);
    }

    private static Transform CopyAncestorTransforms(Transform prop, Transform parent)
    {
        var ancestors = new Stack<Transform>();
        for (Transform ancestor = prop.parent; ancestor != null; ancestor = ancestor.parent)
            ancestors.Push(ancestor);


        while (ancestors.Count > 0)
        {
            Transform source = ancestors.Pop();
            if (source.localRotation == Quaternion.identity && source.localScale == Vector3.one)
                continue;

            var holder = new GameObject(source.name);
            SceneManager.MoveGameObjectToScene(holder, parent.gameObject.scene);
            holder.transform.SetParent(parent, false);
            holder.transform.localRotation = source.localRotation;
            holder.transform.localScale = source.localScale;
            parent = holder.transform;
        }

        return parent;
    }

    private static string SafeFileName(string name)
    {
        foreach (char character in Path.GetInvalidFileNameChars())
            name = name.Replace(character, '_');

        name = name.Trim().TrimEnd('.');
        return string.IsNullOrEmpty(name) ? "Prop" : name;
    }
}
