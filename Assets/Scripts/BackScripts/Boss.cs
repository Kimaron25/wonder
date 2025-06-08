using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UIElements;

public abstract class Boss : MonoBehaviour
{

    //Поля
    [Header("Основная информация")]
    public string nameBoss;
    private int id;
    public int countHp;
    public int currentHp;
    public bool isAlive;
    public Texture2D textureBoss;
    public Texture2D textureBossMap;

    [Header("Текстуры атаки")]
    public List<Texture2D> attackTextures = new List<Texture2D>();

    public abstract void BehaviorScript();

    public abstract void OnPlayerVictory();



    public void TakeDamage(int amount)
    {
        currentHp -= amount;

        if (currentHp < 0)
            currentHp = 0;

        if (currentHp == 0)
            isAlive = false;
    }



    public int getId()
    {
        return id;
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //public void TakeDamage(int damage) 
    //{ }

}
