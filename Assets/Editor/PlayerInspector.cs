using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class PlayerInspector : EditorWindow
{
    private Editor _playerEditor;
    private Object _playerObject;
    private int newHp, newMaxHp, newRegenHp, newMana, newKeys, newMoney, newX, newY;
    private int spellId, extraId, passiveId;
    private int tabIndex;
    private Vector2 scrollPos;

    [MenuItem("OURS/Player Debugger")]
    public static void ShowWindow() => GetWindow<PlayerInspector>("Player Debugger");

    private void OnEnable()
    {
        _playerObject = Player.Instance;
        if (_playerObject != null)
            _playerEditor = Editor.CreateEditor(_playerObject);
    }

    private void RefreshEditor()
    {
        if (_playerEditor != null)
        {
            EditorUtility.SetDirty(_playerObject);
            _playerEditor.serializedObject.Update();
            _playerEditor.Repaint();
        }
    }

    private void OnGUI()
    {
        if (_playerEditor == null || _playerObject == null)
        {
            EditorGUILayout.HelpBox("Enter Play Mode or ensure Player.Instance exists.", MessageType.Info);
            return;
        }

        if (Application.isPlaying) Repaint();

        // Tabs
        string[] tabs = { "Player Stats", "Player Spells", "Player Extras", "Player Passives" };
        tabIndex = GUILayout.Toolbar(tabIndex, tabs);
        GUILayout.Space(4);

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        var so = _playerEditor.serializedObject;
        so.Update();

        var p = Player.Instance;

        switch (tabIndex)
        {
            case 0:
                DrawProperty(so, "currentHp");
                DrawProperty(so, "MaxHp");
                DrawProperty(so, "regenHp");
                DrawProperty(so, "mana");
                DrawProperty(so, "countKey");
                DrawProperty(so, "money");
                DrawProperty(so, "xCoords");
                DrawProperty(so, "yCoords");
                so.ApplyModifiedProperties();

                GUILayout.Space(8);
                GUILayout.Label("--- Set Stats via Setters ---", EditorStyles.boldLabel);
                newHp = EditorGUILayout.IntField("Current HP", Player.getCurrentHp());
                if (GUILayout.Button("Set Current HP")) { Player.setCurrentHp(newHp); RefreshEditor(); }
                newMaxHp = EditorGUILayout.IntField("Max HP", Player.getMaxHp());
                if (GUILayout.Button("Set Max HP")) { Player.setMaxHp(newMaxHp); RefreshEditor(); }
                newRegenHp = EditorGUILayout.IntField("Regen HP", Player.getRegenHp());
                if (GUILayout.Button("Set Regen HP")) { Player.setRegenHp(newRegenHp); RefreshEditor(); }
                newMana = EditorGUILayout.IntField("Mana", Player.getMana());
                if (GUILayout.Button("Set Mana")) { Player.setMana(newMana); RefreshEditor(); }
                newKeys = EditorGUILayout.IntField("Keys", Player.getCountKey());
                if (GUILayout.Button("Set Keys")) { Player.setCountKey(newKeys); RefreshEditor(); }
                newMoney = EditorGUILayout.IntField("Money", Player.getMoney());
                if (GUILayout.Button("Set Money")) { Player.setMoney(newMoney); RefreshEditor(); }
                newX = EditorGUILayout.IntField("X Coord", Player.getXcoords());
                newY = EditorGUILayout.IntField("Y Coord", Player.getYcoords());
                if (GUILayout.Button("Set Position")) { Player.setXcoords(newX); Player.setYcoords(newY); RefreshEditor(); }
                break;

            case 1:
                GUILayout.Label("--- Add Spell ---", EditorStyles.boldLabel);
                spellId = EditorGUILayout.IntField("Spell ID", spellId);
                if (GUILayout.Button("Add to Inventory")) { Player.addPlayerSpell(spellId); RefreshEditor(); }

                GUILayout.Space(6);
                GUILayout.Label("--- Active Spells ---", EditorStyles.boldLabel);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Set Slot1")) { Player.setActiveSpell1(spellId); RefreshEditor(); }
                if (GUILayout.Button("Clear1")) { Player.clearActiveSpell1(); RefreshEditor(); }
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Set Slot2")) { Player.setActiveSpell2(spellId); RefreshEditor(); }
                if (GUILayout.Button("Clear2")) { Player.clearActiveSpell2(); RefreshEditor(); }
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Set Slot3")) { Player.setActiveSpell3(spellId); RefreshEditor(); }
                if (GUILayout.Button("Clear3")) { Player.clearActiveSpell3(); RefreshEditor(); }
                GUILayout.EndHorizontal();

                GUILayout.Space(6);
                GUILayout.Label("--- Inventory ---", EditorStyles.boldLabel);
                foreach (var kv in p.playerSpells)
                    GUILayout.Label($"[{kv.Key}] {kv.Value.spellName}");
                GUILayout.Space(4);
                GUILayout.Label($"Slot1: {p.activeSpell1?.spellName ?? "—"}");
                GUILayout.Label($"Slot2: {p.activeSpell2?.spellName ?? "—"}");
                GUILayout.Label($"Slot3: {p.activeSpell3?.spellName ?? "—"}");
                break;

            case 2:
                GUILayout.Label("--- Add Extra ---", EditorStyles.boldLabel);
                extraId = EditorGUILayout.IntField("Extra ID", extraId);
                if (GUILayout.Button("Add to Inventory")) { Player.addPlayerExtra(extraId); RefreshEditor(); }

                GUILayout.Space(6);
                GUILayout.Label("--- Active Extras ---", EditorStyles.boldLabel);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Set Extra1")) { Player.setActiveExtra1(extraId); RefreshEditor(); }
                if (GUILayout.Button("Clear1")) { Player.clearActiveExtra1(); RefreshEditor(); }
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Set Extra2")) { Player.setActiveExtra2(extraId); RefreshEditor(); }
                if (GUILayout.Button("Clear2")) { Player.clearActiveExtra2(); RefreshEditor(); }
                GUILayout.EndHorizontal();

                GUILayout.Space(6);
                GUILayout.Label("--- Inventory ---", EditorStyles.boldLabel);
                foreach (var kv in p.playerExtras)
                    GUILayout.Label($"[{kv.Key}] {kv.Value.extraName}");
                GUILayout.Space(4);
                GUILayout.Label($"Extra1: {p.activeExtra1?.extraName ?? "—"}");
                GUILayout.Label($"Extra2: {p.activeExtra2?.extraName ?? "—"}");
                break;

            case 3:
                GUILayout.Label("--- Add/Remove Passive ---", EditorStyles.boldLabel);
                passiveId = EditorGUILayout.IntField("Passive ID", passiveId);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Add Passive")) { Player.addPlayerPassive(passiveId); RefreshEditor(); }
                GUILayout.EndHorizontal();

                GUILayout.Space(6);
                GUILayout.Label("--- Owned Passives ---", EditorStyles.boldLabel);
                foreach (var ps in p.playerPassives)
                    GUILayout.Label($"[{ps.getId()}] {ps.passiveName}");
                break;
        }

        EditorGUILayout.EndScrollView();
    }

    private void DrawProperty(SerializedObject so, string propName)
    {
        var prop = so.FindProperty(propName);
        if (prop != null)
            EditorGUILayout.PropertyField(prop, true);
    }
}
