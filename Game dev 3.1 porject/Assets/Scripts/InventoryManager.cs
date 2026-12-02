using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using TMPro;



public class InventoryManager : MonoBehaviour
{
    public Inventory inventory;
    public Transform handTransform;
    public List<Image> hbSlots;

    public int playerMoney = 100;
    public TMP_Text moneyUI;
    private GameObject currentHandItem;
    private int currentSlotIndex = -1;

    public void OnHb1(InputValue value)
    {

        if (!value.isPressed)
        {
            return;
        }
        ToggleSlot(0);
    }
    public void OnHb2(InputValue value)
    {
        if (!value.isPressed)
        {
            return;
        }
        ToggleSlot(1);
    }
    private void ToggleSlot(int slotIndex)
    {
        if(currentSlotIndex == slotIndex)
        {
            Unequip();
            return;
        }
        EquipSlot(slotIndex);
    }

    private void Unequip()
    {
        if (currentHandItem != null)
        {
            Destroy(currentHandItem);
            currentHandItem = null;
        }

        currentSlotIndex = -1;
        UpdateHotbarVisuals();
        Debug.Log("Unequipped");
    }

    private void EquipSlot(int slotIndex)
    {
        if (inventory == null ||
            slotIndex < 0 ||
            slotIndex >= inventory.hotbarSlots.Count)
        {
            Debug.LogWarning("Inventory or hotbar slot missing.");
            return;
        }
        Unequip();

        Slot slot = inventory.hotbarSlots[slotIndex];

        // Remove the currently equipped object.
        if (currentHandItem != null)
        {
            Destroy(currentHandItem);
            currentHandItem = null;
        }

        // Nothing to equip if the slot is empty.
        if (!slot.HasItem())
        {
            Debug.Log("Hotbar slot is empty.");
            return;
        }

        ItemSO item = slot.GetItem();

        if (item.handItemPrefab == null)
        {
            Debug.LogWarning(item.itemName + " has no Hand Item Prefab assigned.");
            return;
        }

        if (handTransform == null)
        {
            Debug.LogWarning("Hand Transform has not been assigned.");
            return;
        }

        // Spawn the real 3D item in the player's hand.
        currentHandItem = Instantiate(item.handItemPrefab, handTransform);

        currentHandItem.transform.localPosition = Vector3.zero;
        currentHandItem.transform.localRotation = Quaternion.identity;

        currentSlotIndex = slotIndex;
        UpdateHotbarVisuals();
        

        Debug.Log("Equipped " + item.itemName);
    }

    private void UpdateHotbarVisuals()
    {
        for(int i = 0; i < hbSlots.Count; i++)
        {
            hbSlots[i].color = (i == currentSlotIndex) ? Color.gray : Color.white;
        }
    }

    public Slot GetEquippedSlot()
    {
        if (inventory == null || currentSlotIndex < 0 || currentSlotIndex >= inventory.hotbarSlots.Count)
        {
            return null;
        }
        return inventory.hotbarSlots[currentSlotIndex];
    }
    public void RefereshHand()
    {
        int index = currentSlotIndex;
        if( index >= 0)
        {
            EquipSlot(index);
        }
    }
    private void OnEnable()
    {
        Slot.AnySlotChanged += OnSlotsChanged;
    }
    private void OnDisable()
    {
        Slot.AnySlotChanged -= OnSlotsChanged;
    }

    private void OnSlotsChanged()
    {
        if(currentSlotIndex >= 0)
        {
            RefereshHand();
        }
    }
}