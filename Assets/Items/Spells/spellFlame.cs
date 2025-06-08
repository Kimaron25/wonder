using UnityEngine;

public class spellFlame : SpellTemplate

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public spellFlame(int _id)
    {
        spellName = "Flame";
        description = "Поражает нежить невыносимым пламенем ";
        baseDamage = 80;             // Умеренный урон
        cooldownInTurns = 2;         // Перезарядка: 3 хода
        currentCooldown = 0;         // Сброшено, готово к использованию
        manaCost = 15;               // Стоимость маны: сбалансированная для среднего уровня
        id = _id;
    }

}
