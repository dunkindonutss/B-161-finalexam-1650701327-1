using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] public float MoveSpeed { get; private set; }
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private bool isInvulnerble = false;
    [SerializeField] public bool IsInvulnerble { get; private set; }
    [SerializeField] public float Health {  get; private set; }
    public Rigidbody2D rb;

    private void Update()
    {
        Move();
        Jump();
    }

    public void SetMoveSpeed(float speed)
    {
        this.MoveSpeed = speed;
        Debug.Log($"Player MoveSpeed Set to : {speed}");
    }

    public void SetInvulnerablity(bool isInvulnerablity)
    {
        this.IsInvulnerble = isInvulnerablity;
        Debug.Log($"Player Invulnerble State is {isInvulnerablity}");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {

        }
    }

    public void Heal(float healAmount)
    {
        Health += healAmount;
    }

    public void Move()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput*MoveSpeed,rb.linearVelocity.y);
    }

    public void Jump()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }


}
