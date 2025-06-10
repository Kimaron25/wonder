using TMPro;
using UnityEngine;

public class BossObject1 : BossTemplate
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public BossObject1(int _id)
    {
        nameBoss = "Boss1";
        id = _id;
        countHp = 80;
        currentHp = 80;
        isAlive = true;
        textureBoss = null;
        textureBossMap = null;

    }

    override public void OnStartBossScript()
    {

    }

    public override void OnPlayerVictory()
    {
        Player.addMoney(200);
    }

    public override void Attack()
    {
        Player.TakeDamage(5); // или фиксированное значение
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
