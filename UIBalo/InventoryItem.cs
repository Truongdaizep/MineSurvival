using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("UI")]
    public Image image;
    public Text countText;
    public ItemData itemData;
    public int count = 1;

    [Header("Tùy chỉnh kéo")]
    public bool allowDrag = true;  // Cho phép kéo hay không

    [HideInInspector] public Transform parentAfterDrag;

    // Thêm các biến để xử lý double-click
    private float clickTime = 0f;  // Thời gian giữa các lần click
    private float clickDelay = 0.3f; // Thời gian tối đa giữa hai lần click để coi là double-click

    public void InitializeItem(ItemData newItem)
    {
        itemData = newItem;
        image.sprite = newItem.image;
        RefreshCount();
    }

    public void RefreshCount()
    {
        countText.text = count.ToString();
        countText.gameObject.SetActive(count > 1);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!allowDrag) return; // Không cho phép kéo nếu bị tắt

        image.raycastTarget = false;
        parentAfterDrag = transform.parent;
        transform.SetParent(transform.root);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!allowDrag) return;

        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!allowDrag) return;

        image.raycastTarget = true;
        transform.SetParent(parentAfterDrag);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Kiểm tra thời gian giữa hai lần click để xác định single-click hay double-click
        if (Time.time - clickTime < clickDelay)
        {
            // Double-click: sử dụng item
            UseItem();
        }
        else
        {
            // Single-click: hiển thị thông tin item
            ShowItemInfo();
        }

        // Cập nhật thời gian của lần click hiện tại
        clickTime = Time.time;
    }

    // Phương thức hiển thị thông tin item
    private void ShowItemInfo()
    {
        InventoryUIManager.Instance.ShowItemInfo(itemData);
        // Hiển thị thông tin item (ví dụ trong một UI Text)
        Debug.Log($"{itemData.itemName}\nEffect: {itemData.effectAmount}");
    }

    // Phương thức sử dụng item
    private void UseItem()
    {
        // Thực hiện việc sử dụng item (tăng máu hoặc năng lượng)
        UseItemManager.Instance.UseItem(itemData);

        if (itemData.type == ItemType.Heal || itemData.type == ItemType.Energy || itemData.type == ItemType.Heath)
        {
            UseItemManager.Instance.UseItem(itemData);

            if (count > 1)
            {
                count--;
                RefreshCount();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        else
        {
            Debug.Log($"Item '{itemData.itemName}' không thể sử dụng được.");
        }
    }
}