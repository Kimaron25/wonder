using UnityEngine;

public class ex3 : SpellTemplate

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spellName = "Flame";
        description = "Поражает нежить невыносимым пламенем ";
        baseDamage = 80;             // Умеренный урон
        cooldownInTurns = 2;         // Перезарядка: 3 хода
        currentCooldown = 0;         // Сброшено, готово к использованию
        manaCost = 15;               // Стоимость маны: сбалансированная для среднего уровня
        setId(8);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
