using StarterAssets;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShopSystem : MonoBehaviour
{
    bool playerDetection = false;
    public Canvas shop;

    public GameObject player;

    public bool interactionState;

    StarterAssetsInputs playerInputs;

    bool wasPressed;

    void Start()
    {
        playerInputs = player.GetComponent<StarterAssetsInputs>();
        shop.enabled = false; 

    }
    public void Update()
    {
        if (playerInputs.interactionState)
        {
            playerInputs.interactionState = false; 

            if (playerDetection)
            {
                SetShopOpen(!shop.enabled);
            }
        }
    }

    void SetShopOpen(bool open)
    {
        shop.enabled = open;

        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;

        playerInputs.cursorInputForLook = !open;
        if(open)
        {
            playerInputs.look = Vector2.zero;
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

  
    
