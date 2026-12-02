using UnityEngine;

//allows you to create an item to be placeable in ur hotbar
[CreateAssetMenu(fileName = "NewItem", menuName ="Inventory/Item")]

public class ItemSO : ScriptableObject
{
    //name of item, sprite, max stack size, item prefab for picking up, item in hand.
    public int sellPrice;
    public string itemName;
    public Sprite icon;
    public int maxStackSize;
    public GameObject itemPrefab;
    public GameObject handItemPrefab;

}
