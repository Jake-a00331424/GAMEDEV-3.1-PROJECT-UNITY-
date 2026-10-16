using UnityEngine;
using StarterAssets;
public class Well : MonoBehaviour
{
    public GameObject player;
    public InventoryManager inventoryManager;
    public ItemSO emptyBucket;
    public ItemSO waterBucket;
    private StarterAssetsInputs inputs;
    private bool playerInRange;

    private void Start()
    {
        inputs = player.GetComponent<StarterAssetsInputs>();
    }

    private void Update()
    {
        if(playerInRange && inputs.interactionState)
        {
            inputs.interactionState = false;
            TryFillBucket();
        }
        return; 
    }

    public void TryFillBucket()
    {
        Slot slot = inventoryManager.GetEquippedSlot();

       if(slot == null || !slot.HasItem() || slot.GetItem() != emptyBucket)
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
        if(other.name != "Player")
        {
            return;
        }
        playerInRange = true;
        inputs.interactionState = false;

    }
    private void OnTriggerExit(Collider other)
    {
        if(other.name == "Player")
        {
            playerInRange = false; 
        }
    }
}
