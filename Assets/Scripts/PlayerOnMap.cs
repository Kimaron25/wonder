using UnityEngine;
public class PlayerOnMap : MonoBehaviour
{

    private void Start() {    }
    private void Awake()
    {  
        rb = GetComponent<Rigidbody2D>();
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

}
