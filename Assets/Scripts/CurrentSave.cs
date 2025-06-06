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


    //Обворачивание int в объект
    [System.Serializable]
    public class IntWrapper
    {
        public int value;
        public IntWrapper(int v) { value = v; }
    }

    private string fileName = "current_save.json";
    private string savePath => Application.dataPath + "/Save/" + fileName;
    public void SaveGame()
    {
        string directory = Path.GetDirectoryName(savePath);
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        using (StreamWriter sw = new StreamWriter(savePath, false))
        {
            // Сохраняем одиночные поля
            sw.WriteLine(tempActiveSpell1);
            sw.WriteLine(tempActiveSpell2);
            sw.WriteLine(tempActiveSpell3);
            sw.WriteLine(tempActiveExtra1);
            sw.WriteLine(tempActiveExtra2);

            int something = Player.instance.getMana();
            sw.WriteLine(something);





            // Сохраняем списки (всё в том же потоке!)
            foreach (int id in tempPlayerSpells)
                sw.WriteLine(JsonUtility.ToJson(new IntWrapper(id)));

            foreach (int id in extras)
                sw.WriteLine(JsonUtility.ToJson(new IntWrapper(id)));

            foreach (int id in passives)
                sw.WriteLine(JsonUtility.ToJson(new IntWrapper(id)));
        }

        Debug.Log("Сохранение завершено: " + savePath);
    }




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tempActiveSpell1 = 11;
        tempActiveSpell2 = 22;
        tempActiveSpell3 = 33;
        tempActiveExtra1 = 44;
        tempActiveExtra2 = 55;

        SaveGame(); // теперь сохранит уже не 0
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
