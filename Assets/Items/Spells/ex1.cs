using UnityEngine;

public class ex1 : SpellTemplate

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spellName = "Holy Magic";
        description = "Вызывает небесный шар, поражающий врага и наносящий урон нежити.";
        baseDamage = 70;             // Умеренный урон
        cooldownInTurns = 3;         // Перезарядка: 3 хода
        currentCooldown = 0;         // Сброшено, готово к использованию
        manaCost = 25;               // Стоимость маны: сбалансированная для среднего уровня
        setId(6);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
