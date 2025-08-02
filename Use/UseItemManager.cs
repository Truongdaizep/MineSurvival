using UnityEngine;
using UnityEngine.UI;

public class UseItemManager : MonoBehaviour
{
    public static UseItemManager Instance;
    public Slider mainSlider; // Thanh máu chính (mainSlider)
    [Header("UI Elements")]
    public Slider healthSlider;  // Slider cho sức khỏe
    public Slider energySlider;  // Slider cho năng lượng

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    // Phương thức sử dụng item
    public void UseItem(ItemData itemData)
    {
        if (itemData.type == ItemType.Heal)
        {
            // Tăng sức khỏe
            healthSlider.value = Mathf.Min(healthSlider.value + itemData.effectAmount, healthSlider.maxValue);
        }
        if (itemData.type == ItemType.Heath)
        {
            // Tăng sức khỏe
            mainSlider.value = Mathf.Min(mainSlider.value + itemData.effectAmount, mainSlider.maxValue);
        }
        else if (itemData.type == ItemType.Energy)
        {
            // Tăng năng lượng
            energySlider.value = Mathf.Min(energySlider.value + itemData.effectAmount, energySlider.maxValue);
        }
    }
}
