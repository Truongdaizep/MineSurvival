using UnityEngine;

public class WoodPickup : MonoBehaviour
{
    public float attractDistance = 2f;  // Khoảng cách bắt đầu hút
    public float pickupDistance = 0.2f; // Khoảng cách để biến mất
    public float moveSpeed = 5f;        // Tốc độ hút
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < attractDistance)
        {
            // Gỗ bay về phía người chơi
            Vector2 direction = (player.position - transform.position).normalized;
            transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);
        }

        if (distance < pickupDistance)
        {
            // Gỗ biến mất khi chạm người chơi
            Debug.Log("Đã nhặt được gỗ!");
            Destroy(gameObject);
            // Bạn có thể cộng gỗ vào túi đồ ở đây
        }
    }
}
