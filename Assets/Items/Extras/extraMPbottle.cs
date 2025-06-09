using UnityEngine;

public class extraMPbottle : ExtraTemplate
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public extraMPbottle(int _id)
    {
        extraName = "Пузырек с маной ";
        description = "Пополенение маны";
        cooldownInTurns=4;
        currentCooldown=0;
        manaCost=0;
        id = _id;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
