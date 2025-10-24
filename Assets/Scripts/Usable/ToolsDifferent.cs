using EvolveGames;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ToolsDifferent : MonoBehaviour
{
    [Header("DestroyedCount")]
    [SerializeField] private int HammerDestroyedObjects;
    private int currentHammerCountDestroy;

    [Header("MainScript")]
    [SerializeField] private AudioSource[] destroySounds;
    public Camera camera;
    public float distance = 3f;
    public static GameObject currentTool;
    bool canPickUp;
    private bool AxeIsUsing;
    private bool HammerIsUsing;
    private bool CrowbarIsUsing;
    private bool canLeaveScene;

    public static bool checkpointOn;
    public static bool canLoadNextScene;
    public static bool palletIsUsing;
    public static bool electricStationActivated;

    [SerializeField] private GameObject hand;
    private Animator handAnimator;

    private void Awake()
    {
        AxeIsUsing = false;
        HammerIsUsing = false;
        CrowbarIsUsing = false;
        palletIsUsing = false;
        electricStationActivated = false;

        currentHammerCountDestroy = 0;
        canLeaveScene = false;

        checkpointOn = false;
        canLoadNextScene = false;
        handAnimator = hand.GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
            PickUp();
        if (Input.GetKeyDown(KeyCode.Q))
            Drop();
    }

    void PickUp()
    {
        handAnimator.SetInteger("iteraction", 1);

        RaycastHit hit;

        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, distance))
        {
            if (hit.transform.tag == "Pallet")
            {
                palletIsUsing = true;
                Abilities.canActivateCDbar = true;
                //if (canPickUp)
                //    Drop();
                //currentTool = hit.transform.gameObject;
                //currentTool.GetComponent<Rigidbody>().isKinematic = true;
                //currentTool.transform.parent = transform;
                //currentTool.transform.localPosition = new Vector3(0, 0, 0);
                //currentTool.transform.localEulerAngles = new Vector3(0, 0, 0);
                //canPickUp = true;
            }
            else

            if (hit.transform.tag == "Hammer")
            {
                if (canPickUp)
                    Drop();
                currentTool = hit.transform.gameObject;
                currentTool.GetComponent<Rigidbody>().isKinematic = true;
                currentTool.transform.parent = transform;
                currentTool.transform.localPosition = new Vector3(-0.233f, 0.121f, 0.871f);
                currentTool.transform.localEulerAngles = new Vector3(188.018f, 187.501f, 95.146f);
                canPickUp = true;

                HammerIsUsing = true;
            }
            else

            if (hit.transform.tag == "Axe")
            {
                if (canPickUp)
                    Drop();
                currentTool = hit.transform.gameObject;
                currentTool.GetComponent<Rigidbody>().isKinematic = true;
                currentTool.transform.parent = transform;
                currentTool.transform.localPosition = new Vector3(-0.57f, 0.45f, 1.07f);
                currentTool.transform.localEulerAngles = new Vector3(1.182f, 199.702f, 100.572f);
                canPickUp = true;

                AxeIsUsing = true;
            }
            else

            if (hit.transform.tag == "Crowbar")
            {
                if (canPickUp)
                    Drop();
                currentTool = hit.transform.gameObject;
                currentTool.GetComponent<Rigidbody>().isKinematic = true;
                currentTool.transform.parent = transform;
                currentTool.transform.localPosition = new Vector3(-0.995f, -0.2f, 0.738f);
                currentTool.transform.localEulerAngles = new Vector3(0.286f, 96.262f, 93.212f);
                canPickUp = true;

                CrowbarIsUsing = true;
            }
            else

            if (hit.transform.tag == "LeaveScene" && canLeaveScene)
            {
                canLoadNextScene = true;
            }
            else

            if (hit.transform.tag == "ElectricStation")
            {
                RadioStation.regenerateIsBlocked = false;
                InteractiveRandomPoints.toFarPosition = true;

                electricStationActivated = true;
            }

            StartCoroutine(TimeToAction());
        }
    }

    private IEnumerator TimeToAction()
    {
        yield return new WaitForSeconds(0.5f);

        Hammer();
        Axe();
        Crowbar();

        DestroyedCount();
    }
    void Drop()
    {
        currentTool.transform.parent = null;
        currentTool.GetComponent<Rigidbody>().isKinematic = false;
        canPickUp = false;
        currentTool = null;

        AxeIsUsing = false;
        HammerIsUsing = false;
        CrowbarIsUsing = false;
    }

    private void DestroyedCount()
    {
        if (currentHammerCountDestroy >= HammerDestroyedObjects)
            canLeaveScene = true;
    }

    private void Hammer()
    {
        if (currentTool != null && currentTool.tag == "Hammer")
        {
            RaycastHit hit;

            if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, distance))
            {
                if (hit.transform.tag == "CanDestroyHammer" && hit.transform.tag != "CanDestroyAxe")
                {
                    if (hit.transform.gameObject.GetComponent<Rigidbody>().isKinematic == true)
                    {
                        destroySounds[0].Play();
                        hit.transform.gameObject.GetComponent<Rigidbody>().isKinematic = false;
                        currentHammerCountDestroy += 1;
                    }
                }
            }
        }
    }

    private void Axe()
    {
        if (currentTool != null && currentTool.tag == "Axe")
        {
            RaycastHit hitt;

            if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hitt, distance))
            {
                if (hitt.transform.tag == "CanDestroyAxe")
                {
                    if (hitt.transform.gameObject.GetComponent<Rigidbody>().isKinematic == true)
                    {
                        destroySounds[2].Play();
                        hitt.transform.gameObject.GetComponent<Rigidbody>().isKinematic = false;
                    }
                }
            }
        }
    }

    private void Crowbar()
    {
        if (currentTool != null && currentTool.tag == "Crowbar")
        {
            RaycastHit hitt;

            if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hitt, distance))
            {
                if (hitt.transform.tag == "CanDestroyCrowbar")
                {
                    if (hitt.transform.gameObject.GetComponent<Rigidbody>().isKinematic == true)
                    {
                        destroySounds[1].Play();

                        if (SavedScenes.sceneID == 4)
                        {
                            GameObject.FindGameObjectsWithTag("CanDestroyCrowbar")[0].GetComponent<Animator>().SetBool("isOpen", true);
                            GameObject.FindGameObjectsWithTag("CanDestroyCrowbar")[1].GetComponent<Animator>().SetBool("isOpen", true);
                        }
                        else
                        {
                            hitt.transform.gameObject.GetComponent<Rigidbody>().isKinematic = false;
                        }

                        if (SavedScenes.sceneID == 3)
                        {
                            checkpointOn = true;
                        }
                    }
                }
            }
        }
    }

    public void endToolsAnim()
    {
        handAnimator.SetInteger("iteraction", 0);
    }
}