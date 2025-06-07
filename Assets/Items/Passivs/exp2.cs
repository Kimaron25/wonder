using UnityEngine;

public class exp2 : PassiveTemplates

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        passivName = "Реген Маны";
        description = "регенерация Маны WOW";
        regenHP = 0;
        mana = 0;
        regenMana = 5;
        speedMove = 4;
        setId(5);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
