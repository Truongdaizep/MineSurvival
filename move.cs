using System.Collections;
using UnityEngine;

public class Move : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Animator animator;

    private Vector2 direction;
    private string lastDirection = "down"; // idle hướng mặc định

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        // Nếu đang tấn công thì không cho di chuyển
        if (stateInfo.IsName("atdia"))
            return;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        direction = new Vector2(horizontal, vertical).normalized;

        // Di chuyển nhân vật
        transform.position += (Vector3)direction * moveSpeed * Time.deltaTime;

        // Gọi animation
        if (direction == Vector2.zero)
        {
            animator.Play("idle_" + lastDirection);  // idleup, idledown, idleleft, idleright
        }
        else
        {
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                if (direction.x > 0)
                {
                    animator.Play("walkright");
                    lastDirection = "right";
                }
                else
                {
                    animator.Play("walkleft");
                    lastDirection = "left";
                }
            }
            else
            {
                if (direction.y > 0)
                {
                    animator.Play("walkup");
                    lastDirection = "up";
                }
                else
                {
                    animator.Play("walkdown");
                    lastDirection = "down";
                }
            }
        }
    }
}
