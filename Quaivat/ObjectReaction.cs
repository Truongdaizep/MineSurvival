using UnityEngine;

public class ObjectReaction : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float knockbackForce = 5f;
    public float knockbackDuration = 1f;

    private Transform player;
    private Rigidbody2D rb;
    private bool isKnockedBack = false;
    private float knockbackTime = 0f;

    private Vector2 randomDirection;
    private float changeDirectionTime = 0f;

    private Rigidbody2D playerRb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerRb = player.GetComponent<Rigidbody2D>();

        // Bỏ va chạm giữa nhân vật và quái vật
        Physics2D.IgnoreCollision(GetComponent<Collider2D>(), player.GetComponent<Collider2D>(), true);

        ChooseRandomDirection();
    }

    void Update()
    {
        if (isKnockedBack)
        {
            Vector2 dir = (transform.position - player.position).normalized;
            rb.velocity = dir * knockbackForce;

            knockbackTime -= Time.deltaTime;
            if (knockbackTime <= 0f)
            {
                ResetKnockback();
            }
        }
        else
        {
            rb.velocity = randomDirection * moveSpeed;

            changeDirectionTime -= Time.deltaTime;
            if (changeDirectionTime <= 0f)
            {
                ChooseRandomDirection();
            }
        }
    }

    void ChooseRandomDirection()
    {
        randomDirection = Random.insideUnitCircle.normalized;
        changeDirectionTime = Random.Range(2f, 5f);
    }

    public void OnHit()
    {
        isKnockedBack = true;
        knockbackTime = knockbackDuration;
        rb.velocity = Vector2.zero;
    }

    void ResetKnockback()
    {
        isKnockedBack = false;
        ChooseRandomDirection();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Không thực hiện bất kỳ hành động nào khi va chạm với nhân vật
        }
        else
        {
            // Xoay đối tượng 180 độ theo trục X mà không thay đổi hướng di chuyển
            // Đảo hướng hiển thị bằng cách flip scale theo trục X
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;


            changeDirectionTime = Random.Range(1f, 3f); // Reset thời gian đổi hướng
        }
    }

}
