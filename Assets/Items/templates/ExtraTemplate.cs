using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Timeline;

public class ExtraTemplate : ScriptableObject
{
   
    //Поля
    [Header("Основная информация")]
    public string extraName;
    protected int id;
    [TextArea] public string description;

    public int getId()
    {
        return id;
    }

    [Header("Визуальные элементы")]
    public Sprite buttonIcon;
    public Texture2D attackTexture;
    public Texture2D inventoryTexture;

    [Header("Параметры кд")]
    public int cooldownInTurns;
    public int currentCooldown;
    public int manaCost;

    //ссылка на скрипт
    public virtual void ModifyDoItime(BossTemplate boss)
    {

    }

    //метод «применить» (принимает имя босса)

    public void Apply(BossTemplate boss)
    {
        if (currentCooldown != 0)
        {

        }
        ModifyDoItime(boss);
  
        currentCooldown = cooldownInTurns;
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


