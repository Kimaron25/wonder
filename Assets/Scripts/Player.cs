using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[CreateAssetMenu(fileName = "Player", menuName = "Scriptable Objects/Player")]
[System.Serializable]
public class Player : ScriptableObject
{
    [SerializeField] private static int currentHp;
    [SerializeField] private static int MaxHp;
    [SerializeField] private static int regenHp;
    [SerializeField] private static int mana;

    [SerializeField] private static int countKey;
    [SerializeField] private static int money;

    private static int xCoords;
    private static int yCoords;

    public static Dictionary<int, SpellTemplate> playerSpells;
    public static Dictionary<int, ExtraTemplate> playerExtras;
    public static List<PassiveTemplate> playerPassives;

    public Player()
    {
        if (File.Exists(CurrentSave.getDirectory()))
        {

            CurrentSave.Load();
        }
        else
        {
            currentHp = 10;
            MaxHp = 10;
            regenHp = 1;
            mana = 10;
            countKey = 0;
            money = 0;

            playerSpells.Add(3, world. allSpells[3]);

        }

    }

    public static int getCurrentHp()
    {
        return currentHp;
    }
    public static void setCurrentHp(int a)
    {
        currentHp = a;
    }
    public static int getMaxHp()
    {
        return MaxHp;
    }
    public static void setMaxHp(int a)
    {
        MaxHp = a;
    }
    public static int getRegenHp()
    {
        return regenHp;
    }
    public static void setRegenHp(int a)
    {
        currentHp = regenHp;
    }

    static public int getMana()
    {
        return mana;
    }
    static public void setMana(int a)
    {
        mana = a;
    }

    static public int getCountKey()
    {
        return countKey;
    }

    static public void setCountKey(int a)
    {
        countKey = a;
    }

    static public int getMoney()
    {
        return money;
    }

    static public void setMoney(int a)
    {
        money = a;
    }


    public static bool UseMana(int amount)
    {
        if (mana >= amount)
        {
            mana -= amount;
            return true;
        }
        else
        {
            return false;
        }
    }


    public static int getXcoords()
    {
        return xCoords;
    }

    public static int getYcoords()
    {
        return yCoords;
    }

    public static void setXcoords(int x) { xCoords = x; }
    public static void setYcoords(int y) { yCoords = y; }

    public bool isFactNeedKey;
    public bool isCountKey;
    public bool isRemainsMaxTime;





}
