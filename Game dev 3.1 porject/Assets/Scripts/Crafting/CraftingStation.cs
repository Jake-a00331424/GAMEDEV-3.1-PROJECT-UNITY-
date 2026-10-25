using System.Collections.Generic;
using UnityEngine;

public class CraftingStation : MonoBehaviour
{
    public Inventory inventory;
    public Slot inputSlotA;
    public Slot inputSlotB;
    public Slot outputSlot;
    public List<RecipieSO> recipes;

    // Hook this up to the Craft button's OnClick
    public void Craft()
    {
        ItemSO a = inputSlotA.GetItem();
        ItemSO b = inputSlotB.GetItem();

        if (a == null || b == null)
        {
            Debug.Log("Put an item in both slots.");
            return;
        }

        RecipieSO recipe = recipes.Find(r => r.Matches(a, b));
        if (recipe == null)
        {
            Debug.Log("Those items don't make anything.");
            return;
        }

        // Output slot must be empty, or hold the same item with room left
        if (outputSlot.HasItem())
        {
            bool sameItem = outputSlot.GetItem() == recipe.result;
            bool hasRoom = outputSlot.GetAmount() + recipe.resultAmnt <= recipe.result.maxStackSize;

            if (!sameItem || !hasRoom)
            {
                Debug.Log("Take the finished potion out first.");
                return;
            }
        }

        inputSlotA.RemoveAmount(1);
        inputSlotB.RemoveAmount(1);

        if (outputSlot.HasItem()) outputSlot.AddAmount(recipe.resultAmnt);
        else outputSlot.SetItem(recipe.result, recipe.resultAmnt);

        if (recipe.leftover != null)
            inventory.AddItem(recipe.leftover, 1);

        Debug.Log("Crafted " + recipe.result.itemName);
    }
}
