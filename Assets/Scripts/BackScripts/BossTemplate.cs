using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UIElements;

public abstract class BossTemplate
{

    //Поля
    [Header("Основная информация")]
    public string nameBoss;
    protected int id;
    public int countHp;
    protected int currentHp;
    public bool isAlive;
    public Texture2D textureBoss;
    public Texture2D textureBossMap;

    public abstract void OnStartBossScript();

    public abstract void OnPlayerVictory();

    public abstract void Attack();

    public void TakeDamage(int amount)
    {
        currentHp -= amount;

        if (currentHp < 0)
            currentHp = 0;

        if (currentHp == 0)
            isAlive = false;
    }

    public void setHp(int hp)
    {
        currentHp = hp;
        if (currentHp < 0)
            currentHp = 0;

        if (currentHp == 0)
            isAlive = false;
    }

    public int getHp()
    {
        return currentHp;
    }

    public int getId()
    {
        return id;
    }


}
