using StarterAssets;
using UnityEngine;

public class Well : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is create
    public GameObject player;
    public InventoryManager inventoryManager;
    public ItemSO emptyBucket;
    public ItemSO waterBucket;
    private StarterAssetsInputs inputs;
    private bool playerInRange;

    private void Start()
    {
        inputs = player.GetComponent<StarterAssetsInputs>();
        //subscribe to OnInteract
        inputs.OnInteractPressed += HandleInteract;

    }

    private void OnDestroy()
    {
        //each subscribe (+=) should have a derstroy/unsub (-=)
        if (inputs != null)
            inputs.OnInteractPressed -= HandleInteract;
    }

    private void HandleInteract()
    {
        //check if well recieves interact press and check if the player is in range
        Debug.Log("Well got interact. inRange = " + playerInRange);

        if (!playerInRange)
        {
            return;
        }
        //if player is in range try fill the bucket 
        TryFillBucket();
    }

    public void TryFillBucket()
    {
        Slot slot = inventoryManager.GetEquippedSlot();

        if (slot == null || !slot.HasItem() || slot.GetItem() != emptyBucket)
        {
            Debug.Log("Hold an empty bucket to fill it.");
            return;
        }

        slot.SetItem(waterBucket, 1);
        inventoryManager.RefereshHand();
        Debug.Log("Bucket filled");

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.name != "Player")
        {
            return;
        }
        playerInRange = true;
        

    }
    private void OnTriggerExit(Collider other)
    {

        if (other.name == "Player")
        {
            playerInRange = false;
        }
    }
}