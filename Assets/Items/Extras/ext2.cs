using UnityEngine;

public class ext2: ExtrasTemplates
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        extraName = "Пузырек с маной ";
        description = "Пополенение маны";
        cooldownInTurns=4;
        currentCooldown=0;
        manaCost=0;
        setId(2);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
