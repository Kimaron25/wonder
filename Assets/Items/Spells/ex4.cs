using UnityEngine;

public class ex4 : SpellTemplate

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spellName = "Steam water";
        description = "Топит нахуй нежить ";
        baseDamage = 45;             // Умеренный урон
        cooldownInTurns = 2;         // Перезарядка: 3 хода
        currentCooldown = 0;         // Сброшено, готово к использованию
        manaCost = 20;               // Стоимость маны: сбалансированная для среднего уровня
        setId(9);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
