using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimAndScreamer : MonoBehaviour
{
    public Camera camera;
    public float distance = 4;
    public AudioSource[] screamerSounds;
    private bool isUsing;
    public GameObject screamer;
    private Animator animator;

    private void Awake()
    {
        isUsing = false;
        screamer.SetActive(false);
    }
    void Update()
    {
        RaycastHit hit;

        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, distance))
        {
            if (hit.transform.tag == "AnimPlay" && !isUsing /*&& PickUpTools.currentTool != null &&
                 PickUpTools.currentTool.gameObject.tag == "Weapon" */ && Input.GetKeyDown(KeyCode.E))
            {
                hit.transform.gameObject.GetComponent<Animator>().SetBool("toOpen", true);
                StartCoroutine(ReadyToStartScream());
            }
        }
    }

    private IEnumerator ScreamerLiveTive()
    {
        yield return new WaitForSeconds(0.7f);
        Destroy(screamer);
    }

    private IEnumerator ReadyToStartScream()
    {
        yield return new WaitForSeconds(1f);

        screamer.SetActive(true);
        animator = screamer.GetComponent<Animator>();
        animator.SetBool("screamerActive", true);
        StartCoroutine(ScreamerLiveTive());
        for (int i = 0; i < screamerSounds.Length; i++)
        {
            screamerSounds[i].Play();
        }
        isUsing = true;
    }
}
