using UnityEngine;

public class spellHolyMagic: SpellTemplate

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public spellHolyMagic(int _id)
    {
        spellName = "Holy Magic";
        description = "Вызывает небесный шар, поражающий врага и наносящий урон нежити.";
        baseDamage = 70;             // Умеренный урон
        cooldownInTurns = 3;         // Перезарядка: 3 хода
        currentCooldown = 0;         // Сброшено, готово к использованию
        manaCost = 25;               // Стоимость маны: сбалансированная для среднего уровня
        id = _id;
    }

}
