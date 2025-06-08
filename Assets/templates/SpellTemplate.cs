using System;
using UnityEngine;

public class SpellTemplate : MonoBehaviour
{

    //Поля
    [Header("Основная информация")]
    public string spellName;
    protected int id;
    [TextArea] public string description;

<<<<<<< HEAD:Assets/templates/spell_template.cs
    public bool DiscribeAvailable;
    public bool Damage;
    public bool ColDown;
    public bool Mana;
=======

    public void setId(int a)
    {
        id = a;
    }

>>>>>>> f38bc1da26734243dc0aeb244fcdb6753c434cdb:Assets/templates/SpellTemplate.cs
    public int getId()
    {
        return id;
    }


    [Header("Визуальные элементы")]
    public Sprite buttonIcon;
    public Texture2D attackTexture;
    public Texture2D inventoryTexture;

    [Header("Боевые параметры")]
    public int baseDamage;
    public int cooldownInTurns;
    public int currentCooldown;
    public int manaCost;

    //Скрипт модификатор 
    public virtual void ModifyDamage(Boss boss)
    {

    }

    //Метод атак
    public void Attack(Boss boss)
    {
        if (currentCooldown == 0 && Player.instance.getMana() >= manaCost)
        {
            ModifyDamage(boss);
            boss.TakeDamage(baseDamage);                  //Отнять HP у босса
            Player.instance.UseMana(manaCost);                      //Отнять ману у игрока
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


