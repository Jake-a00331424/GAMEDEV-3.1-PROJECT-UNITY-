using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class ShowNpcUI : MonoBehaviour
{
    public Canvas TPrompt;

    public bool playerDetected;

    public Canvas ui;

    private StarterAssetsInputs playerInputs;

    public GameObject player;

    private void Start()
    {
        TPrompt.enabled = false;
        playerDetected = false;
        ui.enabled = false;
        playerInputs = player.GetComponent<StarterAssetsInputs>();
        playerInputs.OnInteractPressed += HandleInteract;
    }

    void OnDestroy()
    {
        if (playerInputs != null)
            playerInputs.OnInteractPressed -= HandleInteract;
    }

    private void Update()
    {
        if(!playerDetected)
        {
            ui.enabled = false;
        }
    }

    void HandleInteract()
    {
        Debug.Log("NPC GOT INTERACT " + playerDetected);
        if (!playerDetected)
        {
            return;
        }
        ShowNpcInv(!ui.enabled);
    }

    public void ShowNpcInv(bool open)
    {
        ui.enabled = true;
        TPrompt.enabled = false;
        ui.enabled = open;

        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;

        playerInputs.cursorInputForLook = !open;
        if (open) playerInputs.look = Vector2.zero;
    }
    private void OnTriggerEnter(Collider Player)
    {
        TPrompt.enabled = true;
        playerDetected = true;
    }

    private void OnTriggerExit(Collider Player)
    {
        TPrompt.enabled = false;
        playerDetected = false;
        if (ui.enabled)
        {
            ShowNpcInv(false);
        }
    }


}
