using UnityEngine;

public class spellSteamWater: SpellTemplate

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public spellSteamWater(int _id)
    {
        spellName = "Steam water";
        description = "Топит нахуй нежить ";
        baseDamage = 45;             // Умеренный урон
        cooldownInTurns = 2;         // Перезарядка: 3 хода
        currentCooldown = 0;         // Сброшено, готово к использованию
        manaCost = 20;               // Стоимость маны: сбалансированная для среднего уровня
        id = _id;
    }

}
