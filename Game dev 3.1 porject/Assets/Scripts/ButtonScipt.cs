using NUnit.Framework;
using StarterAssets;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonScipt : MonoBehaviour
{
    public GameObject hotbar;
    Inventory inventory;
    public ItemSO item;
    public int itemPrice;

    public GameObject player;
    InventoryManager invMan;


    private void Start()
    {
        inventory = hotbar.GetComponent<Inventory>();
        invMan = player.GetComponent<InventoryManager>();
        Debug.Log(invMan.playerMoney);
    }
    public void ButtonClicked()
    {
        if(invMan.playerMoney >= itemPrice)
        {
            Debug.Log("Button clicked");
            inventory.AddItem(item, 1);
            invMan.playerMoney -= itemPrice;
            Debug.Log("Player money is now: " + invMan.playerMoney);
        }
        else
        {
            Debug.Log("Not Enough Money for: " + item);
        }
       



    }
}
