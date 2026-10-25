using StarterAssets;
using UnityEngine;

public class boiler : MonoBehaviour
{
    bool playerDetection = false;
    public Canvas boilerUI;

    public GameObject player;

    public bool interactionState;

    StarterAssetsInputs playerInputs;

    bool wasPressed;

    void Start()
    {
        playerInputs = player.GetComponent<StarterAssetsInputs>();
        boilerUI.enabled = false;

    }
    public void Update()
    {
        if (playerInputs.interactionState)
        {
            playerInputs.interactionState = false;

            if (playerDetection)
            {
                SetBoilerOpen(!boilerUI.enabled);
            }
        }
    }

    void SetBoilerOpen(bool open)
    {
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
            playerDetection = true;

        }

    }

    private void OnTriggerExit(Collider other)
    {
        playerDetection = false;
    }

}
