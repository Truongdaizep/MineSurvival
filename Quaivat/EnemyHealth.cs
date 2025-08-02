using UnityEngine;


public class EnemyHealth : MonoBehaviour, IDamageable
{
    public int health = 3;

    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Quái bị trúng! Máu còn: " + health);
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
