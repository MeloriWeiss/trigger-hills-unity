using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundsTriggerExtra : MonoBehaviour
{
    public AudioSource audioSrc;
    public AudioSource audioSrc2;
    public AudioSource audioSrc3;
    public AudioSource audioSrc4;
    public static bool canStartExtraSound;
    public float timeToPlay;
    private bool isUsed = false;

    private void Awake()
    {
        timeToPlay = 1.5f;
        canStartExtraSound = true;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!isUsed && other.gameObject.tag == "Player")
        {
            audioSrc.Play();

            StartCoroutine(TimeToPlay());

            StartCoroutine(TimeToPlay2());

            StartCoroutine(TimeToPlay3());

            StartCoroutine(TimeToCanStartExtraSound());

            isUsed = true;
        }
    }
    private IEnumerator TimeToPlay()
    {
        yield return new WaitForSeconds(timeToPlay);
        audioSrc2.Play();
        canStartExtraSound = false;
    }
    private IEnumerator TimeToPlay2()
    {
        yield return new WaitForSeconds(timeToPlay * 5.6f);
        audioSrc3.Play();
    }

    private IEnumerator TimeToPlay3()
    {
        yield return new WaitForSeconds(timeToPlay * 11.5f);
        audioSrc4.Play();
    }

    private IEnumerator TimeToCanStartExtraSound()
    {
        canStartExtraSound = false;
        yield return new WaitForSeconds(14);
        canStartExtraSound = true;
    }
}
