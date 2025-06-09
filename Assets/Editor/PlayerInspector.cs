using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class PlayerInspector : EditorWindow
{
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
    }

    private void Refresh()
    {
        Repaint();
    }

    private void OnGUI()
    {
        var p = Player.Instance;
        if (p == null)
        {
            EditorGUILayout.HelpBox("Enter Play Mode or ensure Player.Instance exists.", MessageType.Info);
            return;
        }
        if (Application.isPlaying) Repaint();

        // Tabs including Saves
        string[] tabs = { "Player Stats", "Player Spells", "Player Extras", "Player Passives", "Saves" };
        tabIndex = GUILayout.Toolbar(tabIndex, tabs);
        GUILayout.Space(4);

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        switch (tabIndex)
        {
            case 0: // Player Stats
                GUILayout.Label("Current HP: " + Player.getCurrentHp());
                GUILayout.Label("Max HP: " + Player.getMaxHp());
                GUILayout.Label("Regen HP: " + Player.getRegenHp());
                GUILayout.Label("Mana: " + Player.getMana());
                GUILayout.Label("Keys: " + Player.getCountKey());
                GUILayout.Label("Money: " + Player.getMoney());
                GUILayout.Label("Position: (" + Player.getXcoords() + ", " + Player.getYcoords() + ")");

                GUILayout.Space(8);
                GUILayout.Label("--- Set via Setters ---", EditorStyles.boldLabel);
                newHp = EditorGUILayout.IntField("Current HP", newHp);
                if (GUILayout.Button("Apply Current HP")) { Player.setCurrentHp(newHp); Refresh(); }
                newMaxHp = EditorGUILayout.IntField("Max HP", newMaxHp);
                if (GUILayout.Button("Apply Max HP")) { Player.setMaxHp(newMaxHp); Refresh(); }
                newRegenHp = EditorGUILayout.IntField("Regen HP", newRegenHp);
                if (GUILayout.Button("Apply Regen HP")) { Player.setRegenHp(newRegenHp); Refresh(); }
                newMana = EditorGUILayout.IntField("Mana", newMana);
                if (GUILayout.Button("Apply Mana")) { Player.setMana(newMana); Refresh(); }
                newKeys = EditorGUILayout.IntField("Keys", newKeys);
                if (GUILayout.Button("Apply Keys")) { Player.setCountKey(newKeys); Refresh(); }
                newMoney = EditorGUILayout.IntField("Money", newMoney);
                if (GUILayout.Button("Apply Money")) { Player.setMoney(newMoney); Refresh(); }
                newX = EditorGUILayout.IntField("X Coord", newX);
                newY = EditorGUILayout.IntField("Y Coord", newY);
                if (GUILayout.Button("Apply Position")) { Player.setXcoords(newX); Player.setYcoords(newY); Refresh(); }
                break;

            case 1: // Player Spells
                GUILayout.Label("--- Add Spell to Inventory ---", EditorStyles.boldLabel);
                spellId = EditorGUILayout.IntField("Spell ID", spellId);
                if (GUILayout.Button("Add Spell")) { Player.addPlayerSpell(spellId); Refresh(); }

                GUILayout.Space(6);
                GUILayout.Label("--- Active Spells ---", EditorStyles.boldLabel);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Set Slot1")) { Player.setActiveSpell1(spellId); Refresh(); }
                if (GUILayout.Button("Clear1")) { Player.clearActiveSpell1(); Refresh(); }
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Set Slot2")) { Player.setActiveSpell2(spellId); Refresh(); }
                if (GUILayout.Button("Clear2")) { Player.clearActiveSpell2(); Refresh(); }
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Set Slot3")) { Player.setActiveSpell3(spellId); Refresh(); }
                if (GUILayout.Button("Clear3")) { Player.clearActiveSpell3(); Refresh(); }
                GUILayout.EndHorizontal();

                GUILayout.Space(6);
                GUILayout.Label("--- Inventory ---", EditorStyles.boldLabel);
                foreach (var kv in p.playerSpells)
                    GUILayout.Label($"[{kv.Key}] {kv.Value.spellName}");
                GUILayout.Space(4);
                GUILayout.Label("Slot1: " + (p.activeSpell1 != null ? p.activeSpell1.spellName : "—"));
                GUILayout.Label("Slot2: " + (p.activeSpell2 != null ? p.activeSpell2.spellName : "—"));
                GUILayout.Label("Slot3: " + (p.activeSpell3 != null ? p.activeSpell3.spellName : "—"));
                break;

            case 2: // Player Extras
                GUILayout.Label("--- Add Extra to Inventory ---", EditorStyles.boldLabel);
                extraId = EditorGUILayout.IntField("Extra ID", extraId);
                if (GUILayout.Button("Add Extra")) { Player.addPlayerExtra(extraId); Refresh(); }

                GUILayout.Space(6);
                GUILayout.Label("--- Active Extras ---", EditorStyles.boldLabel);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Set Extra1")) { Player.setActiveExtra1(extraId); Refresh(); }
                if (GUILayout.Button("Clear1")) { Player.clearActiveExtra1(); Refresh(); }
                GUILayout.EndHorizontal();
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Set Extra2")) { Player.setActiveExtra2(extraId); Refresh(); }
                if (GUILayout.Button("Clear2")) { Player.clearActiveExtra2(); Refresh(); }
                GUILayout.EndHorizontal();

                GUILayout.Space(6);
                GUILayout.Label("--- Inventory ---", EditorStyles.boldLabel);
                foreach (var kv in p.playerExtras)
                    GUILayout.Label($"[{kv.Key}] {kv.Value.extraName}");
                GUILayout.Space(4);
                GUILayout.Label("Extra1: " + (p.activeExtra1 != null ? p.activeExtra1.extraName : "—"));
                GUILayout.Label("Extra2: " + (p.activeExtra2 != null ? p.activeExtra2.extraName : "—"));
                break;

            case 3: // Player Passives
                GUILayout.Label("--- Manage Passives ---", EditorStyles.boldLabel);
                passiveId = EditorGUILayout.IntField("Passive ID", passiveId);
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Add Passive")) { Player.addPlayerPassive(passiveId); Refresh(); }
                GUILayout.EndHorizontal();

                GUILayout.Space(6);
                GUILayout.Label("--- Owned Passives ---", EditorStyles.boldLabel);
                foreach (var ps in p.playerPassives)
                    GUILayout.Label($"[{ps.getId()}] {ps.passiveName}");
                break;

            case 4: // Saves
                GUILayout.Label("--- Saves ---", EditorStyles.boldLabel);
                if (GUILayout.Button("Cross Save"))
                {
                    CrossSave.Save();
                }
                if (GUILayout.Button("Cross Download"))
                {
                    CrossSave.Load();
                }
                GUILayout.Space(4);
                if (GUILayout.Button("Current Save"))
                {
                    CurrentSave.Save();
                }
                if (GUILayout.Button("Current Download"))
                {
                    CurrentSave.Load();
                }
                break;
        }

        EditorGUILayout.EndScrollView();
    }
}
