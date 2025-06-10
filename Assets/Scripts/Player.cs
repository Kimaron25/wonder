using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using UnityEditor.PackageManager;
using UnityEngine;

[CreateAssetMenu(fileName = "Player", menuName = "Scriptable Objects/Player")]
[System.Serializable]
public class Player : ScriptableObject
{
    [SerializeField] private int currentHp;
    [SerializeField] private int MaxHp;
    [SerializeField] private int regenHp;
    [SerializeField] private int mana;

    [SerializeField] private int countKey;
    [SerializeField] private int money;

    [SerializeField] private int xCoords;
    [SerializeField] private int yCoords;

    [SerializeField] public Dictionary<int, SpellTemplate> playerSpells;
    [SerializeField] public Dictionary<int, ExtraTemplate> playerExtras;
    [SerializeField] public List<PassiveTemplate> playerPassives;

    [SerializeField] public SpellTemplate activeSpell1;
    [SerializeField] public SpellTemplate activeSpell2;
    [SerializeField] public SpellTemplate activeSpell3;
    
    [SerializeField] public ExtraTemplate activeExtra1;
    [SerializeField] public ExtraTemplate activeExtra2;


    [SerializeField] public bool isFactNeedKey;
    [SerializeField] public bool isCountKey;
    [SerializeField] public bool isRemainsMaxTime;

    public event System.Action<int> OnHpChanged;
    public event System.Action<int> OnManaChanged;
    public event System.Action<int> OnKeysChanged;
    public event System.Action<int> OnMoneyChanged;

    [SerializeField] private static Player _instance;
    
    [SerializeField] public static Player Instance
    {
        get
        {
            if (_instance == null)
                _instance = Resources.Load<Player>("Player");
            return _instance;
        }
    }

    public void OnEnable()
    {
        // Убеждаемся, что Instance установлен
        if (_instance == null)
            _instance = this;

        // Инициализация коллекций, если они ещё не созданы
        if (playerSpells == null) playerSpells = new Dictionary<int, SpellTemplate>();
        if (playerExtras == null) playerExtras = new Dictionary<int, ExtraTemplate>();
        if (playerPassives == null) playerPassives = new List<PassiveTemplate>();



        if (File.Exists(CurrentSave.getDirectory()))
        {

            CurrentSave.Load();
        }
        else
        {
            _instance.currentHp = 50;
            _instance.MaxHp = 100;
            _instance.regenHp = 1;
            _instance.mana = 50;
            _instance.countKey = 3;
            _instance.money = 1000;

            _instance.playerSpells.Add(3, world.allSpells[3]);

        }

    }

    [SerializeField]
    public static bool UseMana(int amount)
    {
        if (_instance.mana >= amount)
        {
            _instance.mana -= amount;
            return true;
        }
        else
        {
            return false;
        }
    }

    public static void clearActiveSpell1()
    {
        _instance.playerSpells.Add(_instance.activeSpell1.getId(), _instance.activeSpell1);
        _instance.activeSpell1 = null;
    }
    public static void setActiveSpell1(int _id)
    {
        if (_instance.activeSpell1 == null) _instance.playerSpells.Remove(_id, out _instance.activeSpell1);
        else {
            clearActiveSpell1();
            _instance.playerSpells.Remove(_id, out _instance.activeSpell1);
        }
    }

    public static void clearActiveSpell2()
    {
        _instance.playerSpells.Add(_instance.activeSpell2.getId(), _instance.activeSpell2);
        _instance.activeSpell2 = null;
    }
    public static void setActiveSpell2(int _id)
    {
        if (_instance.activeSpell2 == null) _instance.playerSpells.Remove(_id, out _instance.activeSpell2);
        else {
            clearActiveSpell2();
            _instance.playerSpells.Remove(_id, out _instance.activeSpell2);
        }
    }
    public static void clearActiveSpell3()
    {
        _instance.playerSpells.Add(_instance.activeSpell3.getId(), _instance.activeSpell3);
        _instance.activeSpell3 = null;
    }
    public static void setActiveSpell3(int _id)
    {
        if (_instance.activeSpell3 == null) _instance.playerSpells.Remove(_id, out _instance.activeSpell3);
        else {
            clearActiveSpell3();
            _instance.playerSpells.Remove(_id, out _instance.activeSpell3);
        }
    }

    public static void addPlayerSpell(int _id)
    {
        if (!_instance.playerSpells.ContainsKey(_id))
        {
            _instance.playerSpells.Add(_id, world.allSpells[_id]);
        }
    }
    public static void updatePlayerSpell(int _id)
    {
        if (_instance.playerSpells.ContainsKey(_id))
        {
            _instance.playerSpells[_id] = world.allSpells[_id];
        } else if(_instance.activeSpell1 != null && _instance.activeSpell1.getId() == _id)
        {
            _instance.activeSpell1 = world.allSpells[_id];
        } else if (_instance.activeSpell2 != null && _instance.activeSpell2.getId() == _id)
        {
            _instance.activeSpell2 = world.allSpells[_id];
        } else if (_instance.activeSpell3 != null && _instance.activeSpell3.getId() == _id)
        {
            _instance.activeSpell3 = world.allSpells[_id];
        }
    }

    public static void addPlayerExtra(int _id)
    {
        if (!_instance.playerExtras.ContainsKey(_id))
        {
            _instance.playerExtras.Add(_id, world.allExtras[_id]);
        }
    }

    public static void clearActiveExtra1()
    {
        _instance.playerExtras.Add(_instance.activeExtra1.getId(), _instance.activeExtra1);
        _instance.activeExtra1 = null;
    }
    public static void setActiveExtra1(int _id)
    {
        if (_instance.activeExtra1 == null) _instance.playerExtras.Remove(_id, out _instance.activeExtra1);
        else
        {
            clearActiveSpell3();
            _instance.playerExtras.Remove(_id, out _instance.activeExtra1);
        }
    }
    public static void clearActiveExtra2()
    {
        _instance.playerExtras.Add(_instance.activeExtra2.getId(), _instance.activeExtra2);
        _instance.activeExtra2 = null;
    }
    public static void setActiveExtra2(int _id)
    {
        if (_instance.activeExtra2 == null) _instance.playerExtras.Remove(_id, out _instance.activeExtra2);
        else
        {
            clearActiveSpell2();
            _instance.playerExtras.Remove(_id, out _instance.activeExtra2);
        }
    }

    public static void addPlayerPassive(int _id)
    {
        if (!_instance.playerPassives.Exists(p => p.getId() == _id))
        {
            _instance.playerPassives.Add(world.allPassives[_id]);
        }

    }

    public static void TakeDamage(int damage)
    {
        setCurrentHp(getCurrentHp() - damage);
    }

    //сеттеры для полей
    public static int getCurrentHp()
    {
        return _instance.currentHp;
    }
    public static void setCurrentHp(int a)
    {
        _instance.currentHp = a;
        _instance.OnHpChanged?.Invoke(a);
    }
    public static int getMaxHp()
    {
        return _instance.MaxHp;
    }
    public static void setMaxHp(int a)
    {
        _instance.MaxHp = a;
    }
    public static int getRegenHp()
    {
        return _instance.regenHp;
    }
    public static void setRegenHp(int a)
    {
        _instance.regenHp = a;
    }

    static public int getMana()
    {
        return _instance.mana;
    }
    public static void setMana(int a)
    {
        _instance.mana = a;
        _instance.OnManaChanged?.Invoke(a);
    }

    static public int getCountKey()
    {
        return _instance.countKey;
    }

    public static void setCountKey(int a)
    {
        _instance.countKey = a;
        _instance.OnKeysChanged?.Invoke(a);
    }

    static public int getMoney()
    {
        return _instance.money;
    }

    public static void setMoney(int a)
    {
        _instance.money = a;
        _instance.OnMoneyChanged?.Invoke(a);
    }

    public static void addMoney(int a)
    {
        _instance.money += a;
        _instance.OnMoneyChanged?.Invoke(a);
    }

    public static int getXcoords()
    {
        return _instance.xCoords;
   
    }

    public static int getYcoords()
    {
        return _instance.yCoords;
    }

    public static void setXcoords(int x) { _instance.xCoords = x; }
    public static void setYcoords(int y) { _instance.yCoords = y; }

   
}
