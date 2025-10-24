using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GrabManager : Flashlight
{
    public float distance = 3;
    public GameObject lightPoint;
    public LayerMask mask;
    public Camera camera;
    public static bool torchPickUp;

    public AudioSource TakeTorch;

    private void Awake()
    {
        torchPickUp = false;
    }

    void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, distance, mask))
        {
            Flashlight flashlight = hit.collider.GetComponent<Flashlight>();
            if (flashlight != null && !flashlight.grabActive)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    TakeTorch.Play();
                    torchPickUp = true;
                    flashlight.transform.parent = lightPoint.transform;
                    flashlight.transform.localPosition = Vector3.zero;
                    flashlight.transform.localEulerAngles = Vector3.zero;
                    flashlight.grabActive = true;
                }
            }
        }
    }
}
