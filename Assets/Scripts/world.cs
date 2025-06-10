using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "world", menuName = "Scriptable Objects/world")]
[System.Serializable]
public class world : ScriptableObject
{
   

    [SerializeField] private static int worldTime;
    static public int getWorldTime()
    {
        return worldTime;
    }
    static public void setWorldTime(int a)
    {
        worldTime = a;
    }

    public static Dictionary<int, SpellTemplate> allSpells = new Dictionary<int, SpellTemplate>()
    {
        {1, new spellIce(1) },
        {2, new spellFlame(2) },
        {3, new spellHolyMagic(3) },
        {4, new spellSteamWater(4) }

    };

    public static Dictionary<int, ExtraTemplate> allExtras = new Dictionary<int, ExtraTemplate>()
    {
        {1, new extraHPbottle(1) },
        {2, new extraMPbottle(2) },
        {3, new extraTurn(3) }


    };

    public static Dictionary<int, PassiveTemplate> allPassives = new Dictionary<int, PassiveTemplate>()
    {
        {1, new XPregenPlus(1) },
        {2, new MPregenPlus(2) }

    };

    public static Dictionary<int, BossTemplate> allBosses = new Dictionary<int, BossTemplate>() 
    { 
        { 1, new BossObject1(1) }
    };

}
