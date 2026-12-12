using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class MPlayerController : MonoBehaviour
{
    public new Collider2D collider;
    public new Rigidbody2D rb;
    private float movementX;
    private float movementY;
    public float speed;
    public float playerHealth;
   public EnemyController enemyController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        playerHealth = 3;
    }

 public void OnMove(InputValue value)
    {
         movementX = value.Get<Vector2>().x;
         movementY = value.Get<Vector2>().y;

        //movementX = movementValue.x;
        //movementY = movementValue.y;
    }
    
    public void FixedUpdate()
    {
            //Vector3 movement = new(movementX, movementY, 0);
            rb.linearVelocity = new Vector2(movementX * speed, rb.linearVelocityY);
            rb.linearVelocity = new Vector2(rb.linearVelocityX, movementY * speed);
            //rb.linearVelocity = new Vector2(movementX * speed, rb.linearVelocityY);
     
    }
    public void Update()
    {
        Health();
    }
    public void Health()
    {
       
        if (playerHealth <= 0)
        {
            Destroy(this.gameObject);
        }

    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Room"))
        {
            Debug.Log("2nd Room");
            enemyController.isPlayerIn2ndRoom = true;
        }
    }
}
