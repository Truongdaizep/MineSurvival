using UnityEngine;

public class TogglePanelButton : MonoBehaviour
{
    public GameObject targetPanel; // Panel muốn mở/đóng
    private static GameObject currentlyOpenPanel = null;

    private void Start()
    {
        if (targetPanel != null && targetPanel.activeSelf)
        {
            currentlyOpenPanel = targetPanel;
            Debug.Log("[Start] Đang mở panel: " + targetPanel.name);
        }
    }

    public void OnClick()
    {
        if (targetPanel == null)
        {
            Debug.LogWarning("Chưa gán panel nào cho nút!");
            return;
        }

        bool isTargetOpen = targetPanel.activeSelf;
        Debug.Log("Panel hiện tại: " + targetPanel.name + " - trạng thái: " + (isTargetOpen ? "Mở" : "Đóng"));

        if (isTargetOpen)
        {
            Debug.Log("Tắt panel: " + targetPanel.name);
            targetPanel.SetActive(false);

            if (currentlyOpenPanel == targetPanel)
            {
                currentlyOpenPanel = null;
                Debug.Log("Đặt currentlyOpenPanel = null");
            }
        }
        else
        {
            if (currentlyOpenPanel != null && currentlyOpenPanel != targetPanel)
            {
                Debug.Log("Tắt panel khác đang mở: " + currentlyOpenPanel.name);
                currentlyOpenPanel.SetActive(false);
            }

            Debug.Log("Mở panel: " + targetPanel.name);
            targetPanel.SetActive(true);
            currentlyOpenPanel = targetPanel;
        }
    }

}
