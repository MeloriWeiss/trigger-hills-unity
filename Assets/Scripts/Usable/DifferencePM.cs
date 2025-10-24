using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DifferencePM : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform mutant;
    [SerializeField] private AudioSource audioMusic;
    [SerializeField] private float chaseDistance;
    private bool audioIsPlaying;
    private float difference;
    public static bool firstChase;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        mutant = GameObject.FindGameObjectWithTag("Mutant").transform;
        audioIsPlaying = false;
        firstChase = false;
    }

    void Update()
    {
        difference = Vector3.Distance(player.position, mutant.position);

        if (difference <= chaseDistance && !audioIsPlaying)
        {
            firstChase = true;
            audioMusic.Play();
            audioIsPlaying = true;
            StartCoroutine(Timer());
        }
    }

    private IEnumerator Timer()
    {
        yield return new WaitForSeconds(8);
        audioIsPlaying = false;
    }
}
