using NUnit.Framework;
using StarterAssets;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BoilBttn : MonoBehaviour
{
    public Boiler boiler;


    private void Start()
    {
     
    }
    public void ButtonClicked()
    {
        Debug.Log("Boiling....");
        boiler.StartBoil();
    }
}
