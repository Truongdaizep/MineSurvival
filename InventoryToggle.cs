using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    public GameObject inventoryUI;  // UI của Inventory

    // Hàm này sẽ được gọi khi nhấn vào nút
    public void ToggleInventory()
    {
        bool isActive = inventoryUI.activeSelf;  // Kiểm tra trạng thái hiện tại của Inventory
        inventoryUI.SetActive(!isActive);  // Đảo ngược trạng thái
    }
}
