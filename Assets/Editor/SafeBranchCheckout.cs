// Assets/Editor/SafeBranchCheckout.cs
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Collections.Generic;

using Debug = UnityEngine.Debug;   // <----- ДОБАВЬТЕ ЭТУ СТРОКУ


public class SafeCheckoutWindow : EditorWindow
{
    const string NeutralScene = "Assets/Scenes/Neutral.unity";

    List<string> branches   = new();
    int          selIndex   = -1;        // выбранная ветка
    string       currBranch = "";

    [MenuItem("OURS/Safe Checkout… %#b")]
    static void Open() => GetWindow<SafeCheckoutWindow>("Safe Checkout");

    /* ─────────── Загрузка списка веток ─────────── */
    void OnEnable()
    {
        // git rev-parse --abbrev-ref HEAD → текущая ветка
        currBranch = RunGit("rev-parse --abbrev-ref HEAD").Trim();

        // git branch --format="%(refname:short)" → все локальные ветки
        branches = RunGit(@"branch --format=""%(refname:short)""")
                   .Split('\n')
                   .Select(b => b.Trim())
                   .Where(b => !string.IsNullOrEmpty(b))
                   .ToList();

        // по умолчанию выбираем ПЕРВУЮ отличную от текущей ветку, если есть
        selIndex = Mathf.Max(0, branches.FindIndex(b => b != currBranch));
    }

    /* ─────────── UI ─────────── */
    void OnGUI()
    {
        GUILayout.Label("Choose a branch:", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

        // список веток радио-кнопками
        for (int i = 0; i < branches.Count; i++)
        {
            using (new EditorGUI.DisabledScope(branches[i] == currBranch))
            {
                bool selected = GUILayout.Toggle(i == selIndex,
                                branches[i] == currBranch ? $"{branches[i]}  (current)" : branches[i],
                                "Radio");
                if (selected) selIndex = i;
            }
        }

        GUILayout.Space(8);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Checkout", GUILayout.MinWidth(80)))
        {
            DoCheckout(branches[selIndex]);
            Close();
        }
        if (GUILayout.Button("Cancel", GUILayout.MinWidth(80)))
            Close();
        GUILayout.EndHorizontal();
    }

    /* ─────────── Логика safe-checkout ─────────── */
    static void DoCheckout(string target)
    {
        // 1. Сохранить изменённые сцены
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // 2. Открыть нейтральную сцену
        EditorSceneManager.OpenScene(NeutralScene, OpenSceneMode.Single);

        // 3. git checkout
        RunGit($"checkout {target}");

        // 4. Обновить ассеты
        AssetDatabase.Refresh();
        Debug.Log($"Safe checkout complete → now on '{target}'");
    }

    /* ─────────── Вспомогательный метод ─────────── */
    static string RunGit(string args)
    {
        var psi = new ProcessStartInfo("git", args)
        {
            WorkingDirectory = Directory.GetParent(Application.dataPath).FullName,
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false,
            CreateNoWindow         = true
        };
        using var p = Process.Start(psi);
        string output = p.StandardOutput.ReadToEnd();
        p.WaitForExit();
        return output;
    }
}
