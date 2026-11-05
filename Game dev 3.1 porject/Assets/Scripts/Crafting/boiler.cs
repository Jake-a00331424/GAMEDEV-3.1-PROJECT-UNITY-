using StarterAssets;
using System.Collections;
using UnityEngine;

public class Boiler : MonoBehaviour
{
    bool playerDetection = false;
    public Canvas boilerUI;

    public GameObject player;

    public bool interactionState;

    StarterAssetsInputs playerInputs;

    bool wasPressed;

    public Slot waterSlot;

    public ItemSO waterBucket;

    private bool boiling; 

    void Start()
    {
        playerInputs = player.GetComponent<StarterAssetsInputs>();
        boilerUI.enabled = false;
        playerInputs.OnInteractPressed += HandleInteract;


    }
    public void Update()
    {
        
    }
    void HandleInteract()
    {
        Debug.Log("boiler got interact. playerDetection = " + playerDetection);

        if (!playerDetection) return;
        SetBoilerOpen(!boilerUI.enabled);
    }

    void SetBoilerOpen(bool open)
    {
        if(!boiling)
        {
            Debug.Log("opening boiler");
            boilerUI.enabled = open;

            Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = open;

            playerInputs.cursorInputForLook = !open;
            if (open)
            {
                playerInputs.look = Vector2.zero;
            }
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            Debug.Log("player in boiler range"); 
            playerDetection = true;

        }

    }

    private void OnTriggerExit(Collider other)
    {
        playerDetection = false;
    }

    private bool HasWaterBucket()
    {
        return waterSlot.HasItem() && waterSlot.GetItem() == waterBucket;
    }

    public void StartBoil()
    {
        Debug.Log("StartBoil() called");

        if (boiling)
        {
            Debug.Log("Already boiling");
            return;
        }
        if(!HasWaterBucket())
        {
            return;
        }
        StartCoroutine(BoilWater());
    }
    private IEnumerator BoilWater()
    {
        
        if(!HasWaterBucket())
        {
            Debug.Log("no water bucket");
        }
        Debug.Log("timer running");
        boiling = true;
        boilerUI.enabled = false;
        float boilTime = 10f;
        yield return new WaitForSeconds(boilTime);
        boiling = false;
        Debug.Log("DONE BOILING!");

    }
}
