using UnityEngine;
using UnityEngine.UI;

public class CraftingSystem : MonoBehaviour
{
    public static CraftingSystem Instance;

    public CraftingRecipe[] recipes;

    public Text text1;
    public Text text2;
    public Text text3;

    public Text ingredientsText; // <--- Thêm ô Text để hiện nguyên liệu

    private void Awake()
    {
        Instance = this;
    }

    // Gọi khi nhấn nút "Chế Tạo"
    public void CraftSelectedResult()
    {
        ItemData selected = InventoryUIManager.Instance.selectedResultItem;
        if (selected == null)
        {
            Debug.Log("Chưa chọn item để chế tạo.");
            return;
        }

        CraftingRecipe recipe = FindRecipeByResultItem(selected);
        if (recipe == null)
        {
            Debug.Log("Không tìm thấy công thức nào cho: " + selected.itemName);
            return;
        }

        CraftItem(recipe);
    }

    // Dùng để cập nhật 3 ô text tên item và nguyên liệu
    public void UpdateItemName(string itemName)
    {
        if (text1 != null) text1.text = itemName;
        if (text2 != null) text2.text = itemName;
        if (text3 != null) text3.text = itemName;

        UpdateIngredientsText(itemName);  // <- Gọi hàm cập nhật nguyên liệu luôn
    }

    // Tìm công thức và hiển thị nguyên liệu
    private void UpdateIngredientsText(string itemName)
    {
        CraftingRecipe recipe = FindRecipeByResultItemName(itemName);
        if (recipe == null)
        {
            if (ingredientsText != null)
                ingredientsText.text = "Không tìm thấy công thức";
            return;
        }

        if (ingredientsText != null)
        {
            string ingredientsInfo = "";
            foreach (Ingredient ing in recipe.ingredients)
            {
                ingredientsInfo += "- " + ing.item.itemName + " x" + ing.amount + "\n";
            }
            ingredientsText.text = ingredientsInfo.TrimEnd('\n');
        }
    }

    private CraftingRecipe FindRecipeByResultItem(ItemData result)
    {
        foreach (CraftingRecipe recipe in recipes)
        {
            if (recipe.resultItem == result)
                return recipe;
        }
        return null;
    }

    private CraftingRecipe FindRecipeByResultItemName(string itemName)
    {
        foreach (CraftingRecipe recipe in recipes)
        {
            if (recipe.resultItem != null && recipe.resultItem.itemName == itemName)
                return recipe;
        }
        return null;
    }

    private void CraftItem(CraftingRecipe recipe)
    {
        foreach (Ingredient ing in recipe.ingredients)
        {
            if (!InventoryManager.Instance.HasItem(ing.item, ing.amount))
            {
                Debug.Log("Không đủ " + ing.item.itemName + " để chế tạo " + recipe.resultItem.itemName);
                return;
            }
        }

        foreach (Ingredient ing in recipe.ingredients)
        {
            InventoryManager.Instance.ConsumeItem(ing.item, ing.amount);
        }

        InventoryManager.Instance.AddItem(recipe.resultItem);
        Debug.Log("Chế tạo thành công: " + recipe.resultItem.itemName);
    }
}
