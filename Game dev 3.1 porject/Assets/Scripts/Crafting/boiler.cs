using StarterAssets;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Boiler : MonoBehaviour
{
    bool playerDetection = false;
    public Canvas boilerUI;
    public Image clockImage;
    public GameObject player;
    public bool interactionState;
    StarterAssetsInputs playerInputs;
    bool wasPressed;
    //slots
    public Slot waterSlot;
    public Slot glassSlot;
    public Slot outputSlot;
    //items
    public ItemSO waterBucket;
    public ItemSO emptyBucket;
    public ItemSO emptyGlass;
    public ItemSO waterPotion;

    public float boilTime = 10f;
    private bool boiling;

    void Start()
    {
        playerInputs = player.GetComponent<StarterAssetsInputs>();
        boilerUI.enabled = false;
        playerInputs.OnInteractPressed += HandleInteract;
        clockImage.enabled = false;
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
        if (open && boiling)
        {
            Debug.Log("Boiler is busy");
            clockImage.enabled = true;
            return;
        }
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

    public int maxGlassPerBoil = 10;

    public void StartBoil()
    {
        if (boiling) { Debug.Log("EXIT: already boiling"); return; }

        if (!waterSlot.HasItem() || waterSlot.GetItem() != waterBucket)
        {
            Debug.Log("EXIT: no full water bucket in slot 1");
            return;
        }

        if (!glassSlot.HasItem() || glassSlot.GetItem() != emptyGlass)
        {
            Debug.Log("EXIT: no empty glass in slot 2");
            return;
        }

        int batch = Mathf.Min(glassSlot.GetAmount(), maxGlassPerBoil);

        if (outputSlot.HasItem() && outputSlot.GetItem() != waterPotion)
        {
            Debug.Log("EXIT: output slot holds " + outputSlot.GetItem().name);
            return;
        }

        int alreadyInOutput = outputSlot.HasItem() ? outputSlot.GetAmount() : 0;
        if (alreadyInOutput + batch > waterPotion.maxStackSize)
        {
            Debug.Log("EXIT: no room. output has " + alreadyInOutput + ", batch is " + batch
                + ", water potion max stack is " + waterPotion.maxStackSize);
            return;
        }
        StartCoroutine(BoilWater(batch));

    }

    private IEnumerator BoilWater(int batch)
    {
        boiling = true;
        
        if(emptyBucket != null)
        {
            waterSlot.SetItem(emptyBucket, 1);
        }
        else
        {
            waterSlot.ClearSlot();
        }
        glassSlot.RemoveAmount(batch);

        SetBoilerOpen(false);
        Debug.Log("Boiling " + batch + " potion(s)");

        yield return new WaitForSeconds(boilTime);


        if(outputSlot.HasItem())
        {
            outputSlot.AddAmount(batch);
        }
        else
        {
            outputSlot.SetItem(waterPotion, batch);
        }

        boiling = false;
        clockImage.enabled = false;

        Debug.Log("Done boiling");

    }
}
