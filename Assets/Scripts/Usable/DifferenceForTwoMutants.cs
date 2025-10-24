using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DifferenceForTwoMutants : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform mutant;
    [SerializeField] private Transform parasite;
    [SerializeField] private AudioSource audioMusic;
    [SerializeField] private float chaseDistance;
    private bool audioIsPlaying;
    private float difference;
    private float difference2;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        mutant = GameObject.FindGameObjectWithTag("Mutant").transform;
        parasite = GameObject.FindGameObjectWithTag("Parasite").transform;
        audioIsPlaying = false;
    }

    void Update()
    {
        difference = Vector3.Distance(player.position, mutant.position);
        difference2 = Vector3.Distance(player.position, parasite.position);

        if ((difference <= chaseDistance || difference2 <= chaseDistance) && !audioIsPlaying)
        {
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
