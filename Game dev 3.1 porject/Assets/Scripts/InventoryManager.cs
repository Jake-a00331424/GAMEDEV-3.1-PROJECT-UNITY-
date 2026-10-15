using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;



public class InventoryManager : MonoBehaviour
{
    public Inventory inventory;
    public Transform handTransform;
    public Image hbSlot1;
    public Image hbSlot2;

    private GameObject currentHandItem;

    public void Awake()
    {

    }
    public void OnHb1(InputValue value)
    {

        if (!value.isPressed)
        {
            return;
        }
        EquipSlot(0);
        
    }
    public void OnHb2(InputValue value)
    {
        if (!value.isPressed)
        {
            return;
        }
        EquipSlot(1);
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

        if (hbSlot1 != null)
        {
            hbSlot1.color = Color.gray;
        }
        

        Debug.Log("Equipped " + item.itemName);
    }
}