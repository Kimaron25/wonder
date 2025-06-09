using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CurrentSave
{
    static private string fileName = "current_save.json";
    static private string savePath => Application.dataPath + "/Saves/" + fileName;
    static string directory = Path.GetDirectoryName(savePath);

    public static string getDirectory()
    {
        return directory;
    }

    public int tempActiveSpell1;
    public int tempActiveSpell2;
    public int tempActiveSpell3;
    public int tempActiveExtra1;
    public int tempActiveExtra2;

    public List<int> tempPlayerSpells = new List<int> { 101, 102, 103 };
    public List<int> tempPlayerExtras = new List<int> { 201, 202, 203 };
    public List<int> tempPlayerPassives = new List<int> { 301, 302, 303 };


    [System.Serializable]
    public class SaveData
    {
        public int activeSpell1;
        public int activeSpell2;
        public int activeSpell3;
        public int activeExtra1;
        public int activeExtra2;

        public List<int> spells;
        public List<int> extras;
        public List<int> passives;

        public int currentHp;
        public int maxHp;
        public int regenHp;
        public int mana;
        public int worldTime;
        public int countTime;
        public int countKey;
        public int money;

        public int xCoords;
        public int yCoords;

    }
    public class SpellData
    {
        public int id;

    }

    static SaveData data;
    static public void Save()
    {
        // Заполняем объект
        data = new SaveData
        {

            activeSpell1 = Player.Instance.activeSpell1.getId(),
            activeSpell2 = Player.Instance.activeSpell2.getId(),
            activeSpell3 = Player.Instance.activeSpell3.getId(),
            activeExtra1 = Player.Instance.activeExtra1.getId(),
            activeExtra2 = Player.Instance.activeExtra2.getId(),

            currentHp = Player.getCurrentHp(),
            maxHp = Player.getMaxHp(),
            regenHp = Player.getRegenHp(),
            mana = Player.getMana(),
            worldTime = world.getWorldTime(),
            countKey = Player.getCountKey(),
            money = Player.getMoney(),
            xCoords=Player.getXcoords(),
            yCoords=Player.getYcoords()
        };

        foreach (var spell in Player.Instance.playerSpells)
        {
            data.spells.Add(spell.Key);
        }
        foreach (var extra in Player.Instance.playerExtras)
        {
            data.extras.Add(extra.Key);
        }
        foreach (var passive in Player.Instance.playerPassives)
        {
            data.passives.Add(passive.getId());
        }

        // Создаём папку если не существует
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        // Сохраняем JSON
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("✅ Сохранение завершено: " + savePath);
    }


    static public void Load()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("❌ Файл сохранения не найден: " + savePath);
            return;
        }

        string json = File.ReadAllText(savePath);
        data = JsonUtility.FromJson<SaveData>(json);

        Player.setCurrentHp(data.currentHp);
        Player.setMaxHp(data.maxHp);
        Player.setRegenHp(data.regenHp);
        Player.setMana(data.mana);
        world.setWorldTime(data.worldTime);
        Player.setCountKey(data.countKey);
        Player.setMoney(data.money);

        Player.setXcoords(data.xCoords);
        Player.setYcoords(data.yCoords);

        foreach (var entry in data.spells)
        {
            Player.Instance.playerSpells.Add(entry, world.allSpells[entry]);
        }


            Debug.Log("✅ Загрузка завершена: " + savePath);
    }

}
