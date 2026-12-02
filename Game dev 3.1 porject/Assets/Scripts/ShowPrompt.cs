using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class ShowPrompt : MonoBehaviour
{
    public Canvas TPrompt;


    public GameObject player;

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
