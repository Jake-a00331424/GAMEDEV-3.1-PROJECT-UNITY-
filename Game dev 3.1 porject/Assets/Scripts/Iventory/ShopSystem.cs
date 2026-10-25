using StarterAssets;
using UnityEngine;

public class ShopSystem : MonoBehaviour
{
    public Canvas shop;
    public GameObject player;

    private StarterAssetsInputs playerInputs;
    private bool playerDetection;

    void Start()
    {
        playerInputs = player.GetComponent<StarterAssetsInputs>();
        playerInputs.OnInteractPressed += HandleInteract;
        shop.enabled = false;
    }

    void OnDestroy()
    {
        if (playerInputs != null)
            playerInputs.OnInteractPressed -= HandleInteract;
    }

    void HandleInteract()
    {
        Debug.Log("Shop got interact. playerDetection = " + playerDetection);

        if (!playerDetection) return;
        SetShopOpen(!shop.enabled);
    }

    void SetShopOpen(bool open)
    {
        shop.enabled = open;

        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;

        playerInputs.cursorInputForLook = !open;
        if (open) playerInputs.look = Vector2.zero;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() != null)
            playerDetection = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<CharacterController>() == null) return;

        playerDetection = false;
        if (shop.enabled) SetShopOpen(false);
    }
}