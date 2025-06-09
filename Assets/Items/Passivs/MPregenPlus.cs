using UnityEngine;

public class MPregenPlus : PassiveTemplate

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public MPregenPlus(int _id)
    {
        passiveName = "Реген Маны";
        description = "регенерация Маны WOW";
        regenHP = 0;
        mana = 0;
        regenMana = 5;
        speedMove = 4;
        id = _id;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
