using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class NpcManager : MonoBehaviour
{
    public List<GameObject> npcs;

    void Start()
    {
        HideAllNpcs();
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
}
