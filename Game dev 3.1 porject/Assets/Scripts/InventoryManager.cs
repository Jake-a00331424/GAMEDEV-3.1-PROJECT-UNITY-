using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;



public class InventoryManager : MonoBehaviour
{
    public Image hbSlot1;


    void Start()
    {
        
    }

    void Update()
    {
        
    }

    void OnHb1(InputValue value)
    {
        Debug.Log("1 pressed");
        hbSlot1.color = Color.gray;
    }
}
