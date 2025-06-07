using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CurrentSave : MonoBehaviour
{
    public static CurrentSave instance;

    private void Awake()
    {
        instance = this;
    }

    public int tempActiveSpell1;
    public int tempActiveSpell2;
    public int tempActiveSpell3;
    public int tempActiveExtra1;
    public int tempActiveExtra2;

    public List<int> tempPlayerSpells = new List<int> { 101, 102, 103 };
    public List<int> extras = new List<int> { 201, 202, 203 };
    public List<int> passives = new List<int> { 301, 302, 303 };

    private string fileName = "current_save.json";
    private string savePath => Application.dataPath + "/Save/" + fileName;

    [System.Serializable]
    public class SaveData
    {
        public int field1;
        public int field2;
        public int field3;
        public int field4;
        public int field5;
        public int mana;

        public List<int> SPELLS;
        public List<int> EXTRAS;
        public List<int> PASSIVES;
    }

    public void SaveGame()
    {
        // Заполняем объект
        SaveData data = new SaveData
        {
            field1 = tempActiveSpell1,
            field2 = tempActiveSpell2,
            field3 = tempActiveSpell3,
            field4 = tempActiveExtra1,
            field5 = tempActiveExtra2,
            mana = 500,
            //mana = Player.instance.getMana(), // получаем ману

            SPELLS = new List<int>(tempPlayerSpells),
            EXTRAS = new List<int>(extras),
            PASSIVES = new List<int>(passives)
        };

        // Создаём папку если не существует
        string directory = Path.GetDirectoryName(savePath);
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        // Сохраняем JSON
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("✅ Сохранение завершено: " + savePath);
    }

    void Start()
    {
        // Пример инициализации
        tempActiveSpell1 = 11;
        tempActiveSpell2 = 22;
        tempActiveSpell3 = 33;
        tempActiveExtra1 = 44;
        tempActiveExtra2 = 55;


        tempPlayerSpells = new List<int> { 101, 102, 103 };
        extras = new List<int> { 201, 202, 203 };
        passives = new List<int> { 301, 302, 303 };

        SaveGame(); // тестовое сохранение
    }

// Update is called once per frame
    void Update()
    {
        
    }





    //public void save()
    //{

    //    int temp = CurrentSave.instance.tempActiveSpell1;


    //}



}
