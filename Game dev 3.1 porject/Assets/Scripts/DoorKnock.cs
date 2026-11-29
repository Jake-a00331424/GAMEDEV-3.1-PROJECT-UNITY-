using StarterAssets;
using UnityEngine;

public class DoorKnock : MonoBehaviour
{
    public GameObject houseOwner;

    public GameObject player;

    private StarterAssetsInputs playerInputs;

    public bool playerDetected;


    private void Start()
    {
        playerDetected = false;
        playerInputs = player.GetComponent<StarterAssetsInputs>();
        playerInputs.OnInteractPressed += HandleInteract;
        houseOwner.SetActive(false);
    }

    void HandleInteract()
    {
        Debug.Log("Shop got interact. playerDetection = " + playerDetected);
        if (!playerDetected) return;
        Knock();

    }

    void Knock()
    {
        houseOwner.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.GetComponent<CharacterController>() != null)
        {
            playerDetected = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<CharacterController>() != null)
            playerDetected = false;
    }
}
