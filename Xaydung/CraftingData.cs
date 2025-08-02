using UnityEngine;

[System.Serializable]
public class Ingredient
{
    public ItemData item;  // Nguyên liệu
    public int amount;     // Số lượng cần thiết của nguyên liệu đó
}

[System.Serializable]
public class CraftingRecipe
{
    public string recipeName;       // Tên công thức (tuỳ chọn)
    public Ingredient[] ingredients; // Danh sách nguyên liệu cần thiết
    public ItemData resultItem;      // Item kết quả chế tạo
}
