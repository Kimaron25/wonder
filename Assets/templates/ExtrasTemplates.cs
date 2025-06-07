using UnityEngine;
using UnityEngine.Timeline;

public class ExtrasTemplates : MonoBehaviour
{
   
    //Поля
    [Header("Основная информация")]
    public string extraName;
    protected int id;
    [TextArea] public string description;

    public void setId(int a)
    {
        id = a;
    }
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
    public virtual void ModifyDoItime(Boss boss)
    {

    }

    //метод «применить» (принимает имя босса)

    public void Apply(Boss boss)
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


