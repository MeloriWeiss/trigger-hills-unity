using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PickUpTools : MonoBehaviour
{
    [SerializeField] private AudioSource destroySound;
    public Camera camera;
    public float distance = 5f;
    public static GameObject currentTool;
    bool canPickUp;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
            PickUp();
        if (Input.GetKeyDown(KeyCode.Q))
            Drop();
    }

    void PickUp()
    {
        RaycastHit hit;

        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, distance))
        {
            if (hit.transform.tag == "Pallet")
            {
                if (canPickUp)
                    Drop();
                currentTool = hit.transform.gameObject;
                currentTool.GetComponent<Rigidbody>().isKinematic = true;
                currentTool.transform.parent = transform;
                currentTool.transform.localPosition = new Vector3(0, 0, 1);
                currentTool.transform.localEulerAngles = new Vector3(0, 0, 0);
                canPickUp = true;
            }

            if (hit.transform.tag == "Weapon")
            {
                if (canPickUp)
                    Drop();
                currentTool = hit.transform.gameObject;
                currentTool.GetComponent<Rigidbody>().isKinematic = true;
                currentTool.transform.parent = transform;
                currentTool.transform.localPosition = new Vector3(0, 0, 1);
                currentTool.transform.localEulerAngles = new Vector3(0, 0, 0);
                canPickUp = true;
            }

            if (currentTool != null && currentTool.tag == "Weapon")
            {
                RaycastHit hitt;

                if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hitt, distance))
                {
                    if (hitt.transform.tag == "CanDestroy")
                    {
                        if (Input.GetKeyDown(KeyCode.E))
                        {
                            if (hitt.transform.gameObject.GetComponent<Rigidbody>().isKinematic == true)
                            {
                                destroySound.Play();
                                hitt.transform.gameObject.GetComponent<Rigidbody>().isKinematic = false;
                                //hitt.transform.gameObject.SetActive(false);
                            }
                        }
                    }
                }
            }
        }
    }
    void Drop()
    {
        currentTool.transform.parent = null;
        currentTool.GetComponent<Rigidbody>().isKinematic = false;
        canPickUp = false;
        currentTool = null;
    }
}
