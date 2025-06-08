using UnityEngine;

public class ext3: ExtrasTemplates

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        extraName = "Нога ";
        description = "Доп ход";
        cooldownInTurns=5;
        currentCooldown=0;
        manaCost=75;
        setId(3);
}

    // Update is called once per frame
    void Update()
    {
        
    }
}
