using UnityEngine;
using UnityEngine.Timeline;

public class PassiveTemplates : MonoBehaviour
{

    //Поля
    [Header("Основная информация")]
    public string passivName;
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

    [Header("Параметры ")]
    public int regenHP;
    public int mana;
    public int regenMana;
    public int speedMove;

    //метод «переход к боссу» 
    public virtual void Transition_to_Boss(Boss boss)
    {

    }

    //метод «победа над боссом»
    public virtual void Win_of_boss(Boss boss)
    {

    }


}


