using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkSounds : MonoBehaviour
{
    public AudioSource audio;
    private bool activeAudio = false;

    private void Update()
    {
        if ((Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.A) ||
            Input.GetKeyDown(KeyCode.S) ||
            Input.GetKeyDown(KeyCode.D)) && !activeAudio)
        {
            audio.Play();
            StartCoroutine(Timer());
        }
    }

    private IEnumerator Timer()
    {
        activeAudio = true;
        yield return new WaitForSeconds(0.3f);
        activeAudio = false;
    }
}
