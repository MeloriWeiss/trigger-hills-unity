using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Device;

public class AnimPlay : MonoBehaviour
{
    public Camera camera;
    public float distance = 4f;
    public AudioSource screech;
    private bool isUsing;

    private void Awake()
    {
        isUsing = false;
    }
    void Update()
    {
        RaycastHit hit;

        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, distance))
        {
            if (Input.GetKeyDown(KeyCode.E) && hit.transform.tag == "AnimPlay" && !isUsing)
            {
                hit.transform.gameObject.GetComponent<Animator>().SetBool("toOpen", true);
                screech.Play();
                isUsing = true;
            }
        }
    }
}