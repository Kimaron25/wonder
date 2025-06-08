using System.Collections.Generic;
using System.IO;
using UnityEngine;
using NUnit.Framework;

public class СrossSave : MonoBehaviour
{
    public static СrossSave instance;
    public List<SpellTemplate> templates; // Назначаешь в инспекторе
    private void Awake()
    {
        instance = this;
    }


    private string fileName = "cross_save.json";
    private string savePath => Application.dataPath + "/Saves/" + fileName;



    public Dictionary<int, bool> locationStates = new Dictionary<int, bool>()
    {
        { 50, false },
        { 500, true },
        { 4000, false }
    };

    [System.Serializable]
    public class SpellTemplateFlagsEntry
    {
        public int id; // из SpellTemplate
        public bool DiscribeAvailable;
        public bool Damage;
        public bool ColDown;
        public bool Mana;
    }

    [System.Serializable]
    public class SaveData
    {
        public List<SpellTemplateFlagsEntry> items = new List<SpellTemplateFlagsEntry>();
    }


    public bool factNeedKey;
    public bool countKey;
    public bool remainsMaxTime;


    public void Save()
    {
        SaveData save = new SaveData();

        foreach (var template in templates)
        {
            var entry = new SpellTemplateFlagsEntry
            {
                id = template.getId(),
                DiscribeAvailable = template.DiscribeAvailable,
                Damage = template.Damage,
                ColDown = template.ColDown,
                Mana = template.Mana
            };
            save.items.Add(entry);
        }

        Directory.CreateDirectory(Path.GetDirectoryName(savePath));
        File.WriteAllText(savePath, JsonUtility.ToJson(save, true));
        Debug.Log("✅ Сохранили: " + savePath);
    }


    public void Load()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("❌ Файл сохранения не найден: " + savePath);
            return;
        }

        string json = File.ReadAllText(savePath);
        SaveData save = JsonUtility.FromJson<SaveData>(json);

        foreach (var entry in save.items)
        {
            // Находим шаблон по ID
            SpellTemplate template = templates.Find(t => t.getId() == entry.id);

            if (template != null)
            {
                template.DiscribeAvailable = entry.DiscribeAvailable;
                template.Damage = entry.Damage;
                template.ColDown = entry.ColDown;
                template.Mana = entry.Mana;
            }
            else
            {
                Debug.LogWarning($"⚠️ Шаблон с ID {entry.id} не найден в списке templates.");
            }
        }

        Debug.Log("✅ Загрузка завершена: " + savePath);
    }



    void Start()
    {
        // Пример инициализации
        //tempActiveSpell1 = 11;
        //tempActiveSpell2 = 22;
        //tempActiveSpell3 = 33;
        //tempActiveExtra1 = 44;
        //tempActiveExtra2 = 55;


        //tempPlayerSpells = new List<int> { 101, 102, 103 };
        //extras = new List<int> { 201, 202, 203 };
        //passives = new List<int> { 301, 302, 303 };





        //SaveGame(); // тестовое сохранение
        //LoadGame();   // Загружаем обратно
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
