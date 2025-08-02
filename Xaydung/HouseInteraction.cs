using UnityEngine;
using UnityEngine.UI;

public class HouseInteraction : MonoBehaviour
{
    [HideInInspector] public GameObject openHouseButton;  // Nút mở nhà
    [HideInInspector] public GameObject panelToOpen;      // Panel sẽ hiển thị khi nhấn nút
    public float interactionRange = 12f;                   // Phạm vi tương tác

    private bool isPanelOpen = false;

    void Update()
    {
        if (openHouseButton == null || panelToOpen == null)
        {
            Debug.Log("Thiếu UI!");
            return;
        }

        // Kiểm tra khoảng cách giữa camera và đối tượng để hiển thị nút mở nhà
        float distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        bool inRange = distance < interactionRange;

        openHouseButton.SetActive(inRange);  // Hiển thị hoặc ẩn nút dựa trên phạm vi

        if (isPanelOpen)
        {
            // Nếu panel đang mở, chúng ta cần hiển thị nút đóng
            openHouseButton.GetComponentInChildren<Text>().text = "Đóng Nhà";  // Thay đổi tên nút nếu cần
        }
        else
        {
            openHouseButton.GetComponentInChildren<Text>().text = "Mở Nhà";  // Thay đổi tên nút nếu cần
        }
    }

    // Hàm gọi khi nhấn nút mở nhà
    public void OnOpenHouseButtonClicked()
    {
        if (isPanelOpen)
        {
            // Nếu panel đã mở, đóng lại panel
            panelToOpen.SetActive(false);
            isPanelOpen = false;
            Debug.Log("Đã đóng nhà!");
        }
        else
        {
            // Nếu panel chưa mở, mở nó
            panelToOpen.SetActive(true);
            isPanelOpen = true;
            Debug.Log("Nhà đã mở!");
        }
    }
}
