using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;


public class MutantMain2 : MonoBehaviour
{
    [SerializeField] private Transform camera;
    [SerializeField] private Transform mutantEyes;
    [SerializeField] private AudioSource chaseSound;
    public static bool playerOnLinecast;
    private bool canPlayChaseSound;

    private void Awake()
    {
        playerOnLinecast = false;
        canPlayChaseSound = true;
    }

    private void FixedUpdate()
    {
        if (playerOnLinecast && MutantsVariables.canPlayChaseSound)
        {
            chaseSound.Play();
            MutantsVariables.canPlayChaseSound = false;
            StartCoroutine(TimeToPlayChaseSound());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            if (!Physics.Linecast(mutantEyes.position, camera.position))
            {
                playerOnLinecast = true;
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player")
        {
            if (!Physics.Linecast(mutantEyes.position, camera.position))
            {
                playerOnLinecast = true;
            }
            else
            {
                playerOnLinecast = false;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            playerOnLinecast = false;
        }
    }

    private IEnumerator TimeToPlayChaseSound()
    {
        yield return new WaitForSeconds(15);
        MutantsVariables.canPlayChaseSound = true;
    }
}