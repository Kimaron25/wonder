using System.Collections.Generic;
using System.IO;
using UnityEngine;
using NUnit.Framework;
using System.Text;

public class CrossSave : ScriptableObject
{
    
    static private string fileName = "cross_save.json";
    static private string savePath = Application.dataPath + "/Saves/" + fileName;
    static public string directory = Path.GetDirectoryName(savePath);

    [System.Serializable]
    public class SpellTemplateFlagsEntry
    {
        public int id;
        public bool Damage;
        public bool ColDown;
        public bool Mana;
    }

    [System.Serializable]
    public class SaveData
    {
        public bool factNeedKey;
        public bool countKey;
        public bool remainsMaxTime;
        public List<SpellTemplateFlagsEntry> spells;
    }

    static SaveData data;
    public static void Load()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("❌ Файл сохранения не найден: " + savePath);
            return;
        }

        string json = File.ReadAllText(savePath);
        data = JsonUtility.FromJson<SaveData>(json);

        foreach (var entry in data.spells)
        {
            // Находим шаблон по ID
            world.allSpells[entry.id].DamageAvailable = entry.Damage;
            world.allSpells[entry.id].ColDownAvailable = entry.ColDown;
            world.allSpells[entry.id].ManaAvailable = entry.Mana;

        }

        Debug.Log("✅ Загрузка завершена: " + savePath);
    }
    public static void Save()
    {
    //    SaveData save = new SaveData();

    //    foreach (var spell in world.allSpells)
    //    {
    //        save.spells.Add({
    //            spell.first,



    //        })
            
    //        save.spells.Add(entry);
    //    }

    //    Directory.CreateDirectory();
    //    File.WriteAllText(savePath, JsonUtility.ToJson(save, true));
    //    Debug.Log("✅ Сохранили: " + savePath);
    }

}
