using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // Đối tượng nhân vật mà camera sẽ theo
    public Vector3 offset = new Vector3(0, 5, -10); // Khoảng cách giữa camera và nhân vật
    public float smoothSpeed = 0.125f; // Tốc độ mượt mà khi camera di chuyển

    void Start()
    {
        if (player == null)
        {
            Debug.LogError("Player transform not assigned in CameraFollow script!");
        }

        if (offset == Vector3.zero)
        {
            Debug.LogWarning("Offset is set to zero, please set a valid offset.");
        }
    }

    void LateUpdate()
    {
        if (player == null)
            return; // Nếu không có nhân vật, không làm gì cả

        // Xác định vị trí mục tiêu mà camera cần đến (nhân vật + offset)
        Vector3 desiredPosition = player.position + offset;

        // Di chuyển camera đến vị trí mượt mà
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Đặt lại vị trí camera (không thay đổi góc quay)
        transform.position = smoothedPosition;

        // Đảm bảo camera không thay đổi góc quay mà chỉ hướng về nhân vật
        transform.rotation = Quaternion.Euler(0f, 0f, 0f); // Cố định góc quay theo trục x, y, z
    }
}
