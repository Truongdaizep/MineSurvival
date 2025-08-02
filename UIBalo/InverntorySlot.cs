using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InverntorySlot : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    public Image image;
    public Color SelectColor, notSelectColor;

    [HideInInspector] public int slotIndex;

    private void Awake()
    {
        Deselect();
    }

    public void Select()
    {
        image.color = SelectColor;
    }

    public void Deselect()
    {
        image.color = notSelectColor;
    }

    // Xử lý khi kéo thả item vào slot
    public void OnDrop(PointerEventData eventData)
    {
        if (transform.childCount == 0) // Nếu slot trống
        {
            InventoryItem inventoryItem = eventData.pointerDrag.GetComponent<InventoryItem>();
            if (inventoryItem != null)
            {
                inventoryItem.parentAfterDrag = transform;
                InventoryManager.Instance.ChangedSelectedSlot(slotIndex);
                HandleWeaponEquip(inventoryItem); // Trang bị vũ khí
            }
        }
    }

    // Xử lý khi click vào slot
    public void OnPointerClick(PointerEventData eventData)
    {
        InventoryManager.Instance.ChangedSelectedSlot(slotIndex);

        InventoryItem currentItem = GetComponentInChildren<InventoryItem>();
        if (currentItem != null)
        {
            HandleWeaponEquip(currentItem); // Trang bị vũ khí khi click vào item
        }
        else
        {
            HandleWeaponEquip(null); // Nếu không có item, bỏ vũ khí
        }
    }

    // Xử lý trang bị vũ khí
    private void HandleWeaponEquip(InventoryItem item)
    {
        WeaponManager weaponController = FindObjectOfType<WeaponManager>();
        if (weaponController == null) return;

        if (item != null && item.itemData != null)
        {
            // Kiểm tra loại vũ khí và trang bị đúng vũ khí
            if (item.itemData.itemName == "KiemGo")
            {
                weaponController.EquipWeapon(WeaponManager.WeaponType.KiemGo);  // Trang bị kiếm gỗ
            }
            else if (item.itemData.itemName == "KiemDa")
            {
                weaponController.EquipWeapon(WeaponManager.WeaponType.KiemDa);  // Trang bị kiếm đá
            }
            else if (item.itemData.itemName == "KiemNhom")
            {
                weaponController.EquipWeapon(WeaponManager.WeaponType.KiemNhom);  // Trang bị kiếm nhôm
            }
        }
        else
        {
            // Không có vũ khí được trang bị
            weaponController.EquipWeapon(WeaponManager.WeaponType.None);  // Bỏ vũ khí
        }
    }
}
