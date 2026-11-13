using UnityEngine;

[CreateAssetMenu(fileName = "RecipeSO", menuName = "Inventory/RecipeSO")]
public class RecipieSO : ScriptableObject
{
    public ItemSO waterPotion;
    public ItemSO ingredient;

    public ItemSO result;
    public int resultAmnt = 1;

   
    public ItemSO leftover;
    public int leftoverAmnt = 1;

    public bool Matches(ItemSO x, ItemSO y)
    {
        return (x == waterPotion && y == ingredient) ||
               (x == ingredient && y == waterPotion);
    }
}