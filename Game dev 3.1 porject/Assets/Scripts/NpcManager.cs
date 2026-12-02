using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class NpcManager : MonoBehaviour
{
    public List<GameObject> npcs;
    public List<GameObject> selectedObjs;
    public int pickAmnt = 3;
    public TMP_Text todoUI;


    void Start()
    {
        HideAllNpcs();
        PickNPC();
    }

    public void HideAllNpcs()
    {
        foreach(GameObject npc in npcs)
        {
            if(npc != null)
            {
                npc.SetActive(false);
            }
        }
    }

    public void PickNPC()
    {
        selectedObjs.Clear();
        //create a copy of npc list so that npcs dont get deleted from the original list
        List<GameObject> availableNpcs = new List<GameObject>(npcs);

        for (int i = 0; i < pickAmnt; i++)
        {
            int randomIndex = Random.Range(0, availableNpcs.Count);
            GameObject pickedNpc = availableNpcs[randomIndex];
            picked pickedScr = pickedNpc.GetComponent<picked>();
            if (pickedScr != null)
            {
                pickedScr.amIPicked = true;
                Debug.Log(pickedScr.name + " IS PICKED");
                todoUI.text += "\n" + pickedScr.name + " "
                + pickedScr.wantedItem.name + " x" +
                pickedScr.wantedAmnt;
            }
            if (pickedScr != null)
            {
                pickedScr.amIPicked = true;
            }
            selectedObjs.Add(pickedNpc);
            availableNpcs.RemoveAt(randomIndex);
        }
    }

    
}
