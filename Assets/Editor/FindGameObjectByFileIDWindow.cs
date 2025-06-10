// Place this script at Assets/OURS/Find GameObject by FileID/FindGameObjectByFileIDWindow.cs
// Editor window to find a GameObject name by any component fileID (e.g., Transform, MonoBehaviour), searching through all scenes and prefabs.

using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace OURS
{
    public class FindGameObjectByFileIDWindow : EditorWindow
    {
        private long fileId;
        private string result;

        [MenuItem("OURS/Find GameObject by FileID")]
        public static void ShowWindow()
        {
            GetWindow<FindGameObjectByFileIDWindow>("Find GameObject by FileID");
        }

        private void OnGUI()
        {
            GUILayout.Label("Enter component fileID to find GameObject name", EditorStyles.boldLabel);
            fileId = EditorGUILayout.LongField("fileID", fileId);

            if (GUILayout.Button("Find"))
            {
                result = FindInAllAssets(fileId);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Result:", result);
        }

        private string FindInAllAssets(long id)
        {
            // Search in all scenes (.unity) and prefabs (.prefab) under Assets
            string[] filters = { "t:Scene", "t:Prefab" };
            foreach (var filter in filters)
            {
                var guids = AssetDatabase.FindAssets(filter);
                foreach (var guid in guids)
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    string text;
                    try
                    {
                        text = File.ReadAllText(path);
                    }
                    catch
                    {
                        continue;
                    }

                    // Look for the component fileID anywhere in the file
                    string idToken = "&" + id;
                    int idx = text.IndexOf(idToken, StringComparison.Ordinal);
                    if (idx < 0) continue;

                    // From this position, find the m_GameObject reference
                    const string goKey = "m_GameObject: {fileID: ";
                    int goKeyIndex = text.IndexOf(goKey, idx, StringComparison.Ordinal);
                    if (goKeyIndex < 0) continue;

                    int start = goKeyIndex + goKey.Length;
                    int end = text.IndexOf('}', start);
                    if (end < 0) continue;

                    var goIdStr = text.Substring(start, end - start).Trim();
                    if (!long.TryParse(goIdStr, out var goId)) continue;

                    // Find GameObject block by its fileID
                    var goBlock = "--- !u!1 &" + goId;
                    int goBlockIndex = text.IndexOf(goBlock, StringComparison.Ordinal);
                    if (goBlockIndex < 0) continue;

                    const string nameKey = "m_Name: ";
                    int nameIndex = text.IndexOf(nameKey, goBlockIndex, StringComparison.Ordinal);
                    if (nameIndex < 0) continue;

                    int nameStart = nameIndex + nameKey.Length;
                    int nameEnd = text.IndexOf('\n', nameStart);
                    if (nameEnd < 0) nameEnd = text.Length;

                    var name = text.Substring(nameStart, nameEnd - nameStart).Trim();
                    return $"{name}  (found in {path})";
                }
            }
            return "FileID not found in any .unity or .prefab under Assets.";
        }
    }
}
