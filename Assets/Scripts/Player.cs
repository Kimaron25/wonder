using UnityEngine;
public class Player : MonoBehaviour
{

    static public Player instance;

    private int currentHp = 50;
    private int MaxHp = 100;
    private int regenHp = 5;
    private int mana = 100;
    private int worldTime = 1000;
    private int countTime = 500;
    private int countKey = 3;
    private int money = 100;


    private void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    private void Awake()
    {
        // Если уже есть PauseController, уничтожаем новый
        if (FindObjectsOfType<Player>().Length > 1)
        {
            Destroy(instance);
        }
        else
        {
            DontDestroyOnLoad(instance);
        }
    }
    public int getCurrentHp()
    {
        return currentHp;
    }

    public void setCurrentHp(int a)
    {
        currentHp = a;
    }


    public int getMaxHp()
    {
        return MaxHp;
    }

    public void setMaxHp(int a)
    {
        MaxHp = a;
    }
    public int getRegenHp()
    {
        return regenHp;
    }

    public void setRegenHp(int a)
    {
        currentHp = regenHp;
    }
    public int getMana()
    {
        return mana;
    }
    public void setMana(int a)
    {
        mana = a;
    }


    public int getWorldTime()
    {
        return worldTime;
    }

    public void setWorldTime(int a)
    {
        worldTime = a;
    }


    public int getcountTime()
    {
        return countTime;
    }

    public void setcountTime(int a)
    {
        countTime = a;
    }



    public int getcountKey()
    {
        return countKey;
    }

    public void setcountKey(int a)
    {
        countKey = a;
    }




    public int getMoney()
    {
        return money;
    }

    public void setMoney(int a)
    {
        money = a;
    }



    private Rigidbody2D rb;


    [SerializeField] public float movingSpeed = 4f;

    private void FixedUpdate()
    {
        Vector2 inputVector = new Vector2(0, 0);

        if (Input.GetKey(KeyCode.W))
        {
            inputVector.y = 1f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            inputVector.y = -1f;
        }
        if (Input.GetKey(KeyCode.A))
        {
            inputVector.x = -1f;
        }
        if (Input.GetKey(KeyCode.D))
        {
            inputVector.x = 1f;
        }
        inputVector = inputVector.normalized;
        rb.MovePosition(rb.position + inputVector * (movingSpeed * Time.fixedDeltaTime));


    }



    public void UseMana(int amount)
    {
        if (mana >= amount)
        {
            mana -= amount;
        }
        else
        {
            Debug.Log("Not enough mana!");
        }
    }
}
