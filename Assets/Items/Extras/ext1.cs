using UnityEngine;

public class ext1: ExtrasTemplates

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        extraName = "Пузырек красный ";
        description = "Пополенение здоровья";
        cooldownInTurns=10;
        currentCooldown=0;
        manaCost=35;
        setId(1);
}

    // Update is called once per frame
    void Update()
    {
        
    }
}
