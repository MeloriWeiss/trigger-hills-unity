using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundsOffTrigger : MonoBehaviour
{
    public AudioSource audioSrc;
    private void OnTriggerEnter(Collider other)
    {
        audioSrc.Stop();
    }
}
