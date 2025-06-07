using System;
using UnityEngine;

public class SpellTemplate : MonoBehaviour
{
   
    //Поля
    [Header("Основная информация")]
    public string spellName;
    private int id;
    [TextArea] public string description;
    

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
    public void Attack(Boss boss, Player player)
    {
        if (currentCooldown == 0 && player.getMana() >= manaCost)
        {
            ModifyDamage(boss);
            boss.TakeDamage(baseDamage);                  //Отнять HP у босса
            player.UseMana(manaCost);                      //Отнять ману у игрока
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


