using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoShootingGun : MonoBehaviour
{
    public float shotInterval = 2f; // Thời gian giữa mỗi lần bắn
    public float shootingRange = 10f; // Phạm vi bắn
    public float shotForce = 20f; // Lực bắn viên đạn
    public GameObject bulletPrefab; // Prefab viên đạn
    public Transform muzzle; // Vị trí nòng súng

    private float shotTimer = 0f; // Timer cho việc bắn
    private Transform currentTarget = null; // Biến lưu mục tiêu hiện tại

    private void Start()
    {
        if (muzzle == null)
        {
            muzzle = transform; // Nếu chưa gán, lấy chính vị trí của khẩu súng làm nòng
        }
    }

    private void Update()
    {
        // Cập nhật timer để bắn tự động
        shotTimer -= Time.deltaTime;

        // Kiểm tra có mục tiêu trong phạm vi và thời gian bắn đã đủ
        Transform target = FindTarget();
        if (target != null)
        {
            // Nếu có mục tiêu, cập nhật mục tiêu hiện tại
            currentTarget = target;
        }

        if (currentTarget != null && shotTimer <= 0f) // Chỉ bắn khi có mục tiêu
        {
            // Nếu có mục tiêu, bắn vào nó
            Shoot(currentTarget);
            shotTimer = shotInterval; // Reset timer
        }
    }

    // Tìm mục tiêu trong phạm vi bắn
    Transform FindTarget()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, shootingRange);
        foreach (Collider2D hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Quaivat")) // Kiểm tra xem có phải kẻ thù không
            {
                return hitCollider.transform; // Trả về mục tiêu tìm được
            }
        }
        return null;
    }

    // Bắn viên đạn vào mục tiêu
    void Shoot(Transform target)
    {
        // Tạo viên đạn từ prefab
        GameObject bullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        Destroy(bullet, 3f); // Hủy viên đạn sau 3 giây nếu không trúng mục tiêu

        // Tính hướng bắn về mục tiêu
        Vector2 direction = (target.position - muzzle.position).normalized;

        // Tạo Rigidbody2D cho viên đạn và thêm lực vào nó
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.AddForce(direction * shotForce, ForceMode2D.Impulse);
        }

        // Nếu bạn có hiệu ứng âm thanh hay particle, có thể thêm vào đây
    }

    // Vẽ phạm vi bắn trong Editor
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, shootingRange);
    }
}
