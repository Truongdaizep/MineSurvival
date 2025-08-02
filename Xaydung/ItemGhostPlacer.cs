using UnityEngine;
using UnityEngine.UI;

public class ItemGhostPlacer : MonoBehaviour
{
    public Camera mainCamera;
    private GameObject ghostInstance;
    private AutoTargetZone targetZone;

    // Các panel có thể ảnh hưởng đến hiển thị ghost
    public GameObject panel1;
    public GameObject panel2;
    public GameObject panel3;
    public GameObject panel4;

    // Nút UI tương tác
    public GameObject openHouseButton1;
    public GameObject openHouseButton2;
    public GameObject openHouseButton3;

    // Biến lưu trữ panel hiện tại đang được bật
    private GameObject currentActivePanel;

    void Start()
    {
        targetZone = FindObjectOfType<AutoTargetZone>();

        // Tất cả các panel khởi đầu tắt (ẩn)
        panel1.SetActive(false);
        panel2.SetActive(false);
        panel3.SetActive(false);
        panel4.SetActive(false);

        // Đảm bảo ghost hoạt động ngay từ đầu
        UpdateGhost();
    }

    void Update()
    {
        UpdateGhost();
        UpdateGhostPosition();

        // Hiển thị đúng button tương ứng với layer đang được target
        if (targetZone != null)
        {
            if (targetZone.IsTargetLayer1())
            {
                openHouseButton1.SetActive(true);
                openHouseButton2.SetActive(false);
            }
            else if (targetZone.IsTargetLayer2())
            {
                openHouseButton1.SetActive(false);
                openHouseButton2.SetActive(true);
            }
            else
            {
                openHouseButton1.SetActive(false);
                openHouseButton2.SetActive(false);
            }
        }
    }

    void UpdateGhost()
    {
        ItemData selected = InventoryManager.Instance.GetSelectItem(false);

        if (selected != null && selected.placeablePrefab != null)
        {
            if (ghostInstance == null || ghostInstance.name != selected.placeablePrefab.name + " (Ghost)")
            {
                if (ghostInstance != null)
                    Destroy(ghostInstance);

                ghostInstance = Instantiate(selected.placeablePrefab);
                ghostInstance.name = selected.placeablePrefab.name + " (Ghost)";

                foreach (var rend in ghostInstance.GetComponentsInChildren<SpriteRenderer>())
                {
                    Color c = rend.color;
                    c.a = 0.5f;
                    rend.color = c;
                }

                Collider2D col = ghostInstance.GetComponent<Collider2D>();
                if (col != null)
                    col.enabled = false;
            }
        }
        else
        {
            if (ghostInstance != null)
            {
                Destroy(ghostInstance);
                ghostInstance = null;
            }
        }
    }

    void UpdateGhostPosition()
    {
        if (ghostInstance == null || targetZone == null) return;
        ghostInstance.transform.position = targetZone.transform.position;
    }

    // Tạo item khi nhấn nút
    public void PlaceItemFromButton(int buttonIndex)
    {
        ItemData selected = InventoryManager.Instance.GetSelectItem(false);
        if (selected != null && selected.placeablePrefab != null && ghostInstance != null)
        {
            GameObject placedItem = Instantiate(selected.placeablePrefab, ghostInstance.transform.position, Quaternion.identity);
            InventoryManager.Instance.GetSelectItem(true);

            HouseInteraction house = placedItem.GetComponent<HouseInteraction>();
            if (house != null)
            {
                HandlePanelState(panel1, panel2, panel3, panel4);

                // Gán button và panel theo đúng nút được bấm
                switch (buttonIndex)
                {
                    case 1:
                        house.openHouseButton = openHouseButton1;
                        house.panelToOpen = panel1;
                        break;
                    case 2:
                        house.openHouseButton = openHouseButton2;
                        house.panelToOpen = panel2;
                        break;
                    case 3:
                        house.openHouseButton = openHouseButton3;
                        house.panelToOpen = panel3;
                        break;
                }

                HandleOpenHouseButton(buttonIndex);
                Debug.Log("Đã gán UI cho nhà.");

                // Tự động thay đổi panel sau khi gán
                ShowPanel(house.panelToOpen);
            }
            else
            {
                Debug.LogWarning("Không tìm thấy HouseInteraction trên vật phẩm.");
            }
        }
    }

    // Tự động bật panel và tắt các panel còn lại
    public void ShowPanel(GameObject panelToShow)
    {
        // Nếu panel đã được bật, không làm gì thêm
        if (currentActivePanel == panelToShow) return;

        // Tắt tất cả các panel trước
        SetAllPanelsInactive();

        // Bật panel mới
        panelToShow.SetActive(true);

        // Cập nhật panel đang được bật
        currentActivePanel = panelToShow;
    }

    // Hàm tắt tất cả các panel
    private void SetAllPanelsInactive()
    {
        panel1.SetActive(false);
        panel2.SetActive(false);
        panel3.SetActive(false);
        panel4.SetActive(false);
    }

    private void HandlePanelState(GameObject panel1, GameObject panel2, GameObject panel3, GameObject panel4)
    {
        if (panel1.activeSelf && panel2.activeSelf)
        {
            Debug.Log("Panel 1 và 2 đang mở.");
        }
        if (panel3.activeSelf)
        {
            Debug.Log("Panel 3 đang mở.");
        }
        if (panel4.activeSelf)
        {
            Debug.Log("Panel 4 đang mở.");
        }
    }

    private void HandleOpenHouseButton(int buttonIndex)
    {
        switch (buttonIndex)
        {
            case 1:
                Debug.Log("Nhấn nút mở nhà 1.");
                break;
            case 2:
                Debug.Log("Nhấn nút mở nhà 2.");
                break;
            case 3:
                Debug.Log("Nhấn nút mở nhà 3.");
                break;
        }
    }
}
