using UnityEngine;

public class ShopSystem : MonoBehaviour
{
    bool playerDetection = false;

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

  
    
