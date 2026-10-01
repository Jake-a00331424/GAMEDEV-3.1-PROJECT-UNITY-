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

    void Start()
    {
        interactionState = player.GetComponent<StarterAssetsInputs>().interactionState;

    }
    public void Update()
    {
        

       
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            playerDetection = true;
            
        }
        // NEEDS TO BE FIXED!!!!!!!!!!!!!!!!!!!!!!!! 
        if (player.GetComponent<StarterAssetsInputs>().interactionState == true)
        {
            shop.enabled = true;

        }
    }

    private void OnTriggerExit(Collider other)
    {
        playerDetection = false;
    }


    

}

  
    
