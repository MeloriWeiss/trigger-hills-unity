using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundsTrigger : MonoBehaviour
{
    [SerializeField] private AudioSource audio;
    private bool isUsing;

    private void Awake()
    {
        isUsing = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && !isUsing)
        {
            audio.Play();
            isUsing = true;
        }
    }
}
