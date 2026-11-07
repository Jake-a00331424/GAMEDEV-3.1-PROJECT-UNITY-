using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;


public class ShowPrompt : MonoBehaviour
{
    public Canvas TPrompt;

    private void Start()
    {
        TPrompt.enabled = false;
    }
    private void OnTriggerEnter(Collider Player)
    {
        TPrompt.enabled = true;
    }

    private void OnTriggerExit(Collider Player)
    {
        TPrompt.enabled = false;
    }

}
