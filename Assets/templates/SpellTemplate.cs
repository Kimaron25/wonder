using System;
using System.Collections.Generic;
using UnityEngine;

public class SpellTemplate : ScriptableObject
{

    //Поля
    [Header("Основная информация")]
    public string spellName;
    protected int id;
    [TextArea] public string description;

    public bool DamageAvailable;
    public bool ColDownAvailable;
    public bool ManaAvailable;

    [Header("Визуальные элементы")]
    public Sprite buttonIcon;
    public Texture2D attackTexture;
    public Texture2D inventoryTexture;

    [Header("Боевые параметры")]
    public int baseDamage;
    public int cooldownInTurns;
    public int currentCooldown;
    public int manaCost;
    public int getId()
    {
        return id;
    }
    public virtual void ModifyDamage(Boss boss) { }

    //Метод атак
    public void Attack(Boss boss)
    {
        if (currentCooldown == 0 && Player.getMana() >= manaCost)
        {
            ModifyDamage(boss);
            boss.TakeDamage(baseDamage);                  //Отнять HP у босса
            Player.UseMana(manaCost);                      //Отнять ману у игрока
            currentCooldown = cooldownInTurns;             //Задать кулдаун
        }
    }

    //Метод «ход сделан»
    public void TurnPassed()
    {
        if (currentCooldown != 0)
        {
            currentCooldown--;
        }
    }

    

}


