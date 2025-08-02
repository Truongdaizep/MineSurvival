using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public GameObject placeablePrefab; // Prefab có thể được đặt xuống map
   
    public Sprite image;
    public ItemType type;
    public ActionType actiontype;
    public float effectAmount;
    // Bạn có thể mở rộng thêm nếu cần
    public int maxStack = 1;
}

public enum ItemType
{
    Heal,      // Táo hoặc thuốc
    Energy,
    Heath,
    None
}
public enum ActionType
{
    Kiem,
    Riu
}
