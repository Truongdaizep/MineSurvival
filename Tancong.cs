using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Tancong : MonoBehaviour
{
    public Animator animator;
    public float attackRadius = 3f;         // Bán kính tấn công
    public LayerMask attackLayer;           // Layer chứa đối tượng cần tấn công (cây, quái vật)
    public Button attackButton;             // Button tấn công từ UI
    public float attackCooldown = 1f;       // Thời gian chờ giữa các lần tấn công
    private bool canAttack = true;          // Kiểm tra xem nhân vật có thể tấn công không

    void Start()
    {
        if (attackButton != null)
        {
            attackButton.onClick.AddListener(Attack);
        }
    }

    public void Attack()
    {
        if (canAttack)
        {
            // Phát animation "tấn công"
            if (animator != null)
            {
                animator.SetTrigger("atdia");
            }

            Vector2 attackCenter = (Vector2)transform.position;

            // Kiểm tra tất cả các đối tượng trong vòng tròn tấn công
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(attackCenter, attackRadius, attackLayer);

            foreach (Collider2D hit in hitColliders)
            {
                IDamageable target = hit.GetComponent<IDamageable>();
                if (target != null)
                {
                    target.TakeDamage(1); // Gây 1 sát thương
                    Debug.Log("Tấn công trúng: " + hit.name);
                }

                // Gọi OnHit() nếu là quái vật
                ObjectReaction reaction = hit.GetComponent<ObjectReaction>();
                if (reaction != null)
                {
                    reaction.OnHit();
                }
            }

            // Xử lý cooldown tấn công
            StartCoroutine(AttackCooldown());
        }
    }

    IEnumerator AttackCooldown()
    {
        canAttack = false;
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    // Vẽ vòng tròn debug (giúp bạn thấy phạm vi tấn công)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}
