using UnityEngine;

public class XPregenPlus: PassiveTemplate

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public XPregenPlus(int _id)
    {
        passiveName = "Реген здоровья";
        description="регенерация Здоровья WOW";
        regenHP=5;
        mana=0;
        regenMana=0;
        speedMove=4;
        id=_id;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
