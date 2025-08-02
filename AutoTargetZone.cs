using UnityEngine;

public class AutoTargetZone : MonoBehaviour
{
    public Transform player;
    public float detectionRange = 2f;

    public LayerMask targetLayer;         // Layer tổng hợp để phát hiện mục tiêu
    public LayerMask layerForButton1;     // Layer cho nút 1
    public LayerMask layerForButton2;     // Layer cho nút 2
   

    private Collider2D currentTarget;
    private Vector3 facingDir = Vector3.down;

    void Update()
    {
        UpdateFacingDirection();
        UpdateAttackZonePosition();
    }

    void UpdateFacingDirection()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 inputDir = new Vector3(h, v).normalized;
        if (inputDir != Vector3.zero)
        {
            facingDir = inputDir;
        }
    }

    void UpdateAttackZonePosition()
    {
        Vector3 frontPos = player.position + facingDir;
        currentTarget = Physics2D.OverlapCircle(frontPos, detectionRange, targetLayer);

        if (currentTarget != null)
        {
            transform.position = currentTarget.transform.position;
        }
        else
        {
            transform.position = frontPos;
        }
    }

    // Kiểm tra xem mục tiêu hiện tại có thuộc layer tương ứng không
    public bool IsTargetLayer1() => currentTarget != null && IsTargetOnLayer(currentTarget, layerForButton1);
    public bool IsTargetLayer2() => currentTarget != null && IsTargetOnLayer(currentTarget, layerForButton2);
 

    private bool IsTargetOnLayer(Collider2D target, LayerMask layerMask)
    {
        return (layerMask == (layerMask | (1 << target.gameObject.layer)));
    }

    void OnDrawGizmosSelected()
    {
        if (player != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(player.position + facingDir, detectionRange);
        }
    }
}
