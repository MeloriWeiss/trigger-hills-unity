using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Screamer : MonoBehaviour
{
    [SerializeField] private GameObject screamMutant;
    private Animator animator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            animator = screamMutant.GetComponent<Animator>();
            animator.SetBool("screamerActive", true);
            StartCoroutine(TimeToLiveScreamerMutant());
        }
    }

    private IEnumerator TimeToLiveScreamerMutant()
    {
        yield return new WaitForSeconds(7);
        Destroy(screamMutant);
    }
}
