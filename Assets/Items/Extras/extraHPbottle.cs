using UnityEngine;

public class extraHPbottle: ExtraTemplate

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public extraHPbottle(int _id)
    {
        extraName = "Пузырек красный ";
        description = "Пополенение здоровья";
        cooldownInTurns=10;
        currentCooldown=0;
        manaCost=35;
        id = _id;
}

    // Update is called once per frame
    void Update()
    {
        
    }
}
