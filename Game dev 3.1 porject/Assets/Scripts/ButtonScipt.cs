using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonScipt : MonoBehaviour
{
    public GameObject hotbar;
    Inventory inventory;
    public ItemSO potionGlass;


    private void Start()
    {
        inventory = hotbar.GetComponent<Inventory>();
    }
    public void ButtonClicked()
    {
        Debug.Log("Button clicked");
        inventory.AddItem(potionGlass, 1);

        
    }
}
