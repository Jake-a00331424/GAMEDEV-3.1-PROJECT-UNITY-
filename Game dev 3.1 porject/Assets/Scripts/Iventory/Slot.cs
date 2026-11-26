using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Slot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    public static event System.Action AnySlotChanged;

    public bool hovering;
    public bool outputOnly;
    private ItemSO heldItem;
    private int itemAmount;
    private Image iconImage;
    private TextMeshProUGUI amountTxt;
    private GameObject dragGhost;
    public bool startHidden = true;

    private void Awake()
    {
        if (transform.childCount < 2)
        {
            Debug.LogError(name + " needs two children and icon image then an amnt txt");
            return;
        }
        iconImage = transform.GetChild(0).GetComponent<Image>();
        amountTxt = transform.GetChild(1).GetComponent<TextMeshProUGUI>();

        if(startHidden)
        {
            iconImage.enabled = false;
            amountTxt.text = "";
        }
    }

    public ItemSO GetItem()
    {
        return heldItem;
    }

    public int GetAmount()
    {
        return itemAmount;
    }

    public bool HasItem()
    {
        return heldItem != null; 
    }

    public void SetItem(ItemSO item, int amount = 1)
    {
        heldItem = item;
        itemAmount = amount;

        UpdateSlot();
    }

    public void UpdateSlot()
    {
        if (heldItem != null)
        {
            iconImage.enabled = true;
            iconImage.sprite = heldItem.icon;
            iconImage.color = Color.white;
            amountTxt.text = itemAmount.ToString();
        }
        else
        {
            iconImage.enabled = false;
            iconImage.sprite = null;
            amountTxt.text = "";

        }

        AnySlotChanged?.Invoke();
    }

    public int AddAmount(int amountToAdd)
    {
        itemAmount += amountToAdd;
        UpdateSlot();
        return itemAmount;
    }

    public int RemoveAmount(int amountToRemove)
    {
        itemAmount -= amountToRemove;

        if (itemAmount <= 0)
        {
            ClearSlot();
        }
        else
        {
            UpdateSlot();
        }
        return itemAmount;
    }

    public void ClearSlot()
    {

        heldItem = null;
        itemAmount = 0;
        UpdateSlot();
    }
    //dragging and dropping with cursor 
    public void OnPointerEnter(PointerEventData eventData)
    {
        hovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false; 
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!HasItem())
        {
            return;
        }

        //makes floating icon that follows the mouse 
        Canvas rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
        dragGhost = new GameObject("DragGhost", typeof(RectTransform), typeof(Image));
        dragGhost.transform.SetParent(rootCanvas.transform, false);

        Image ghostImage = dragGhost.GetComponent<Image>();
        ghostImage.sprite = heldItem.icon;
        ghostImage.raycastTarget = false;   // so it doesnt block the drop 
        ghostImage.rectTransform.sizeDelta = iconImage.rectTransform.rect.size;
        dragGhost.transform.position = eventData.position;

        iconImage.color = new Color(1f, 1f, 1f, 0.4f); //fade original icon of where item was while dragging
    }

    public void OnDrag(PointerEventData eventData)
    {
        if(dragGhost != null)
        {
            dragGhost.transform.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if(dragGhost != null)
        {
            Destroy(dragGhost);
            dragGhost = null;
        }
        UpdateSlot();

    }
    
    public void OnDrop(PointerEventData eventData)
    {
        if(outputOnly || eventData.pointerDrag == null)
        {
            return;
        }
        Slot source = eventData.pointerDrag.GetComponent<Slot>();
        if (source == null || source == this || !source.HasItem())
        {
            return;
        }

        ItemSO srcItem = source.heldItem;
        int srcAmount = source.itemAmount;

        if(!HasItem())
        {
            //Move to emptyslot
            SetItem(srcItem, srcAmount);
            source.ClearSlot();
        }
        else if (heldItem == srcItem)
        {

            //Merge stacks
            int space = heldItem.maxStackSize - itemAmount;
            int moved = Mathf.Min(space, srcAmount);
            if(moved <= 0)
            {
                return;
            }
            AddAmount(moved);
            source.RemoveAmount(moved);
        }
        else
        {
            //swap unless source is the output slot #
            if(source.outputOnly)
            {
                return;
            }

            ItemSO myItem = heldItem;
            int myAmount = itemAmount;
            SetItem(srcItem, srcAmount);
            source.SetItem(myItem, myAmount);
        }
    }
}
