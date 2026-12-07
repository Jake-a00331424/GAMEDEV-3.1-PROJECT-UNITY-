using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class Buy : MonoBehaviour
{
    public AudioSource buySound;
    public TMP_Text todo;
    public GameObject player;
    public picked npc;

    private InventoryManager invMan;

    public List<Slot> slots = new List<Slot>();

    public int payAmnt;

    private bool bought;

    private void Start()
    {
        npc.GetComponent<picked>();
        invMan = player.GetComponent<InventoryManager>();
        bought = false;
    }

    public void TryBuy()
    {
        if (npc.amIPicked)
        {
            ItemSO wantedItem = npc.wantedItem;
            int wantedAmnt = npc.wantedAmnt;
            int totalAmnt = 0;

            foreach (Slot slot in slots)
            {
                if (slot.HasItem() && slot.GetItem() == wantedItem)
                {
                    totalAmnt += slot.GetAmount();
                }
            }

            if (totalAmnt >= wantedAmnt)
            {
                int remaining = wantedAmnt;
                foreach (Slot slot in slots)
                {
                    if (remaining <= 0)
                        break;
                    if (slot.HasItem() && slot.GetItem() == wantedItem)
                    {
                        int amountToRemove = Mathf.Min(slot.GetAmount(), remaining);
                        slot.RemoveAmount(amountToRemove);
                        remaining -= amountToRemove;
                        invMan.playerMoney += payAmnt;
                        buySound.Play();
                        bought = true;
                        npc.amIPicked = false;
                    }
                }
            }
        }
    }
}

