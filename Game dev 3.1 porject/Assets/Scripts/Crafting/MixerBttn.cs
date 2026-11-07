using NUnit.Framework;
using StarterAssets;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MixerBttn : MonoBehaviour
{
    public Mixer mixer;


    private void Start()
    {

    }
    public void ButtonClicked()
    {
        Debug.Log("Mixing....");
        mixer.Mix();
    }
}
