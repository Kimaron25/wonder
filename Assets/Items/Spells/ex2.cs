using UnityEngine;

public class ex2 : SpellTemplate

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spellName = "Ice";
        description = "Поражает нежить ледяным потоком ";
        baseDamage = 40;             // Умеренный урон
        cooldownInTurns = 3;         // Перезарядка: 3 хода
        currentCooldown = 0;         // Сброшено, готово к использованию
        manaCost = 30;               // Стоимость маны: сбалансированная для среднего уровня
        setId(7);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
