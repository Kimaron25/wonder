using UnityEngine;

public class Player : MonoBehaviour
{
    private int currentHp;
    private int MaxHp;
    private int regenHp;
    private int mana;
    private int worldTime;
    private int countTime;
    private int countKey;
    private int money;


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


    [SerializeField]public float movingSpeed = 4f;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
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
        rb.MovePosition(rb.position + inputVector*(movingSpeed*Time.fixedDeltaTime));
        

    }


    public int mana = 100; // Example mana value, can be adjusted or set through the inspector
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
