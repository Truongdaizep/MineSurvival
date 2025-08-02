using UnityEngine;

public class WaterCollectUI : MonoBehaviour
{
    public ItemData emptyBucketItem;
    public ItemData waterBucketItem;

    public void CollectWater()
    {
        if (InventoryManager.Instance.HasItem(emptyBucketItem, 1))
        {
            InventoryManager.Instance.ConsumeItem(emptyBucketItem, 1);
            InventoryManager.Instance.AddItem(waterBucketItem);
            Debug.Log("Đã lấy nước thành công!");
        }
        else
        {
            Debug.Log("Bạn cần một xô rỗng để lấy nước.");
        }
    }
}
