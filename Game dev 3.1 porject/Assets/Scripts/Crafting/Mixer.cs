using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using UnityEngine;
using UnityEngine.UI;

public class Mixer : MonoBehaviour
{
    bool playerDetection = false;
    public Canvas mixingUI;
    public Image clockImage;
    public GameObject player;
    public bool interactionState;
    StarterAssetsInputs playerInputs;
    bool wasPressed;
    //slots
    public Slot waterPotionSlot;
    public Slot ingredientSlot;
    public Slot outputSlot;
    public ItemSO waterPotion;
    public float mixTime = 10f;
    private bool mixing;
    public List<RecipieSO> recipies;
    public int maxPerMix = 10;
    private StarterAssetsInputs inputs;
    private bool playerInRange;

    void Start()
    {
        playerInputs = player.GetComponent<StarterAssetsInputs>();
        mixingUI.enabled = false;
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
        SetMixerOpen(!mixingUI.enabled);

    }

    void SetMixerOpen(bool open)
    {
        if (open && mixing)
        {
            Debug.Log("Mixer is busy");
            clockImage.enabled = true;
            return;
        }
        Debug.Log("opening boiler");
        mixingUI.enabled = open;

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

    public void Mix()
    {
        if (mixing)
        {
            return;
        }

        if (!waterPotionSlot.HasItem() || !ingredientSlot.HasItem() )
        {
            Debug.Log("fill slots to mix");
            return;
        }

        Debug.Log("Slots: " + waterPotionSlot.GetItem().name + " + " + ingredientSlot.GetItem().name
            + " RECIPIES IN LIST: " + recipies.Count);

        RecipieSO recipie = recipies.Find(r => r.Matches(waterPotionSlot.GetItem(), ingredientSlot.GetItem()));
        if (recipie == null)
        {
            Debug.Log("these dont mix into anything");
            return;
        }

        int batch = Mathf.Min(waterPotionSlot.GetAmount(), ingredientSlot.GetAmount(), maxPerMix);
        int produced = batch * recipie.resultAmnt;

        if (outputSlot.HasItem() && outputSlot.GetItem() != recipie.result)
        {
            Debug.Log("take item out of output slot");
            return;
        }

        int inOutput = outputSlot.HasItem() ? outputSlot.GetAmount() : 0;
        if (inOutput + produced > recipie.result.maxStackSize)
        {
            Debug.Log("Not enough room in output slot in output: " + inOutput + ", producing: " + produced + ", " + recipie.result.name + " max stack: " + recipie.result.maxStackSize);
            return;
        }
        StartCoroutine(MixPotion(recipie, batch, produced));
    }

    private IEnumerator MixPotion(RecipieSO recipie, int batch, int produced)
    {
        mixing = true;
        waterPotionSlot.RemoveAmount(batch);
        ingredientSlot.RemoveAmount(batch);

        Debug.Log("Mixing: " + produced + " " + recipie.result.itemName);
        yield return new WaitForSeconds(mixTime);

        if (outputSlot.HasItem())
        {
            outputSlot.AddAmount(produced);
        }
        else
        {
            outputSlot.SetItem(recipie.result, produced);
        }
        mixing = false;
    }

}
