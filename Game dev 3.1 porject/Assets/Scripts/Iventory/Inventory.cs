using StarterAssets;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{

    public List<ItemSO> items;
    public GameObject hotbarObj;

    public List<ButtonScipt> shop_buttons;
    public List<Slot> hotbarSlots = new List<Slot>();
    public List<Slot> allSlots = new List<Slot>();
    ButtonScipt glassBtn;


    private void Awake()
    {
        hotbarSlots.AddRange(hotbarObj.GetComponentsInChildren<Slot>());

        allSlots.AddRange(hotbarSlots);

    }

    void Update()
    {
        foreach(Slot slot in hotbarSlots)
        {
            Debug.Log(slot.gameObject.name);
        }
    }

    public void AddItem(ItemSO itemToAdd, int amount)
    {
        int remaining = amount;

        foreach(Slot slot in allSlots)
        {
            if(slot.HasItem() && slot.GetItem() == itemToAdd)
            {
                //check how much of an item is in the slot
                int currentAmount = slot.GetAmount();
                //set max stack size 
                int maxStack = itemToAdd.maxStackSize;

                if(currentAmount < maxStack)
                {
                    int spaceLeft = maxStack - currentAmount;
                    //check how much space is left and how much u need to add
                    int amountToAdd = Mathf.Min(spaceLeft, remaining);
                    //add specified item and amount of it 
                    slot.SetItem(itemToAdd, currentAmount + amountToAdd);

                    remaining -= amountToAdd;

                    if(remaining <= 0)
                        return;
                    
                }

            }
            
        }
        foreach (Slot slot in allSlots)
        {
            if (!slot.HasItem())
            {
                int amountToPlace = Mathf.Min(itemToAdd.maxStackSize, remaining);
                slot.SetItem(itemToAdd, amountToPlace);
                remaining -= amountToPlace;

                if (remaining <= 0)
                {
                    return;
                }
            }
            if(remaining > 0)
            {
                Debug.Log("Inventory Is full " + remaining + " of " + itemToAdd.itemName);
            }
        }
    }
     





}
