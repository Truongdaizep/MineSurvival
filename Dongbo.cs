using UnityEngine;
using UnityEngine.UI;

public class ItemClickHandler : MonoBehaviour
{
    public Text textPanel1; // Text ở panel 1
    public Text textPanel2; // Text ở panel 2

    public void OnItemClicked(string itemName)
    {
        // Cập nhật cả hai Text components với tên item được click
        textPanel1.text = itemName;
        textPanel2.text = itemName;
    }
}
