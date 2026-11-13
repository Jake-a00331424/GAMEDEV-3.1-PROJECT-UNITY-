using StarterAssets;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChestStorage : MonoBehaviour
{
    public GameObject player;
    public Canvas chestUI;

    private StarterAssetsInputs inputs;
    private bool playerDetection;
    
    void Start()
    {
        inputs = player.GetComponent<StarterAssetsInputs>();
        inputs.OnInteractPressed += HandleInteract;
        chestUI.enabled = false;
    }

    private void HandleInteract()
    {
        if (!playerDetection)
        {
            return;
        }
        SetOpen(!chestUI.enabled);
    }

    private void SetOpen(bool open)
    {
        chestUI.enabled = open;

        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;

        inputs.cursorInputForLook = !open;
        if (open) inputs.look = Vector2.zero;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<CharacterController>() != null)
            playerDetection = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<CharacterController>() == null)
        {
            return;
        }

        playerDetection = false;
        if (chestUI.enabled)
        {
            SetOpen(false);
        }
    }
}
