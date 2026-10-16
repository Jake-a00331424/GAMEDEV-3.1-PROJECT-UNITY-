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


    private void Start()
    {
        inventory = hotbar.GetComponent<Inventory>();
    }
    public void ButtonClicked()
    {

        Debug.Log("Button clicked");
        inventory.AddItem(item, 1);



    }
}
