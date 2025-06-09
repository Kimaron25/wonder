using UnityEngine;

public class extraTurn: ExtraTemplate

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public extraTurn(int _id)
    {
        extraName = "Нога ";
        description = "Доп ход";
        cooldownInTurns=5;
        currentCooldown=0;
        manaCost=75;
        id = _id;
    }

   
}
