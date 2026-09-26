using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShopSystem : MonoBehaviour
{
    bool playerDetection = false;
    public Canvas shop;

    public void Update()
    {
        if (playerDetection = true && Keyboard.current.eKey.wasPressedThisFrame)
        {
            shop.enabled = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            playerDetection = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        playerDetection = false;
    }

    

}

  
    
