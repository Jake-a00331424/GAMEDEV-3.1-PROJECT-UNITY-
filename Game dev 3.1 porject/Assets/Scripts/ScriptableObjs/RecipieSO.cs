using UnityEngine;

[CreateAssetMenu(fileName = "RecipieSO", menuName = "Inventory/RecipieSO")]
public class RecipieSO : ScriptableObject
{
    public ItemSO ingredientA;
    public ItemSO ingredientB;
    public ItemSO result;
    public int resultAmnt = 1;
    public ItemSO leftover;

    public bool Matches(ItemSO x, ItemSO y)
    {
        return (x == ingredientA && y == ingredientB) || (x == ingredientB && y == ingredientA);
    }
}
