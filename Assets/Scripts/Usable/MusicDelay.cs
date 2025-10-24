using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicDelay : MonoBehaviour
{
    [SerializeField] private AudioSource audio;

    private void Start()
    {
        StartCoroutine(TimeToResetDelay());
    }

    private IEnumerator TimeToResetDelay()
    {
        yield return new WaitForSeconds(100);
        audio.Play();
        StartCoroutine(TimeToResetDelay());
    }
}
