using TMPro;
using UnityEngine;

public class BossObject1 : BossTemplate
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Boss1(int _id)
    {
        nameBoss = "Boss1";
        id = _id;
        countHp = 0;
        currentHp = 0;
        isAlive = true;
        textureBoss = null;
        textureBossMap = null;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
