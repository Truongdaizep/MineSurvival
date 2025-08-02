using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DropItemData
{
    public GameObject itemPrefab;  // Prefab của item rơi ra (vd: gỗ, đá)
    public int amount = 1;         // Số lượng rơi ra
}

public class TreeHealth : MonoBehaviour, IDamageable
{
    public int maxHealth = 5;
    private int currentHealth;

    [Header("Danh sách item rơi ra khi cây đổ")]
    public List<DropItemData> dropItems;  // Gán prefab + số lượng từng item trong Unity

    private TreeSpawner treeSpawner;

    void Start()
    {
        currentHealth = maxHealth;
        treeSpawner = FindObjectOfType<TreeSpawner>();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Cây bị đánh! Máu còn: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Cây đổ! Rơi item!");

        // Lặp qua từng item và spawn ra
        foreach (DropItemData drop in dropItems)
        {
            for (int i = 0; i < drop.amount; i++)
            {
                Vector2 spawnPos = (Vector2)transform.position + Random.insideUnitCircle * 0.2f;
                GameObject item = Instantiate(drop.itemPrefab, spawnPos, Quaternion.identity);

                // Nếu item có hiệu ứng bay ra thì gọi
                item.GetComponent<WoodItem>()?.InitFlyOut();
            }
        }

        // Gọi TreeSpawner để sinh cây mới
        if (treeSpawner != null)
        {
            treeSpawner.TrySpawnTree();
        }

        Destroy(gameObject);
    }
}
