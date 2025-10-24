using EvolveGames;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class RadioStation : MonoBehaviour
{
    [SerializeField] private GameObject radioRegCanvas;
    [SerializeField] private Image radioRegBar;
    [SerializeField] private Camera camera;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject playerModel;
    [SerializeField] private GameObject hands;
    [SerializeField] private GameObject viewpoint;
    [SerializeField] private GameObject[] siren;
    [SerializeField] private AudioSource stationRegSound;
    [SerializeField] private AudioSource stationRegenerated;
    [SerializeField] private GameObject station;
    private Animator stationAnimator;
    private Animator playerAnimator;
    private Animator cameraAnimator;
    private float distanceToPlayer;
    private Vector3 previousPosition;
    public static float radioRegProgress;
    private bool isRegenerating;
    private bool toggleState;
    public static bool isRegenerateFull;
    private bool TimeOutOfSoundOn;
    public static bool regenerateIsBlocked;

    private void Awake()
    {
        radioRegCanvas.SetActive(false);
        radioRegProgress = 0;
        isRegenerating = false;
        toggleState = true;
        isRegenerateFull = false;
        distanceToPlayer = 5;
        radioRegBar.fillAmount = 0;
        playerAnimator = playerModel.GetComponent<Animator>();
        cameraAnimator = camera.GetComponent<Animator>();
        cameraAnimator.enabled = false;
        TimeOutOfSoundOn = false;
        stationAnimator = station.GetComponent<Animator>();
        regenerateIsBlocked = false;

        for (int i = 0; i < siren.Length; i++)
        {
            siren[i].SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && !isRegenerating && toggleState && !isRegenerateFull && !regenerateIsBlocked)
        {
            RaycastHit hit;

            if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, 2))
            {
                if (hit.transform.tag == "RadioStation")
                {
                    StartCoroutine(TimeToStartReg());
                }
            }
        }

        if (isRegenerating)
        {
            radioRegBar.fillAmount = radioRegProgress / 100;

            if (Mathf.Round(radioRegProgress) == 33)
            {
                regenerateIsBlocked = true;
                radioRegProgress += 1;
                stationRegSound.Stop();
                StartCoroutine(TimeToStopReg());
            }

            if (Mathf.Round(radioRegProgress) == 66)
            {
                InteractiveRandomPoints.canChangeElStationPosition = true;
                TasksScene3.regenerateIsBlocked = false;
                TasksScene3.electricStationActivated = false;
                ToolsDifferent.electricStationActivated = false;
                regenerateIsBlocked = true;
                radioRegProgress += 1;
                stationRegSound.Stop();
                StartCoroutine(TimeToStopReg());
            }

            if (radioRegProgress < 100)
            {
                radioRegProgress += Time.deltaTime * 2;
                if (!TimeOutOfSoundOn)
                {
                    TimeOutOfSoundOn = true;
                    stationRegSound.Play();
                    StartCoroutine(TimeOutOfSound());
                }
            } 
            else
            {
                isRegenerateFull = true;

                for (int i = 0; i < siren.Length; i++)
                {
                    siren[i].SetActive(true);
                }

                stationAnimator.SetBool("isRegenerated", true);
                stationRegSound.Stop();
                StartCoroutine(TimeToStopReg());
            }

            if (Input.GetKeyDown(KeyCode.E) && toggleState)
            {
                toggleState = false;
                stationRegSound.Stop();
                StartCoroutine(TimeToStopReg());
            }

            CameraRotate();
        }
    }

    private IEnumerator TimeToStartReg()
    {
        toggleState = false;
        viewpoint.transform.position = new Vector3(0, -1000, 0);
        hands.SetActive(false);
        playerAnimator.SetInteger("moves", 3);
        cameraAnimator.enabled = true;
        cameraAnimator.SetInteger("cameraState", 1);
        player.GetComponent<PlayerController>().enabled = false;

        yield return new WaitForSeconds(3);
        toggleState = true;
        isRegenerating = true;
        radioRegCanvas.SetActive(true);
    }

    private IEnumerator TimeToStopReg()
    {
        if (isRegenerateFull)
        {
            stationRegenerated.Play();
        }


        isRegenerating = false;
        playerAnimator.SetInteger("moves", 5);
        radioRegCanvas.SetActive(false);

        yield return new WaitForSeconds(2);
        TimeOutOfSoundOn = false;
        cameraAnimator.SetInteger("cameraState", 3);
        player.GetComponent<PlayerController>().enabled = true;
        StartCoroutine(TimeToEndCameraAnim());
    }

    private IEnumerator TimeToEndCameraAnim()
    {
        yield return new WaitForSeconds(0.7f);

        if (!isRegenerateFull)
        {
            viewpoint.transform.position = new Vector3(0, 0.9f, 0);
        } else
        {
            viewpoint.transform.position = new Vector3(0, -1000, 0);
        }

        hands.SetActive(true);
        cameraAnimator.enabled = false;
        toggleState = true;
    }

    private void CameraRotate()
    {
        //if (Input.GetMouseButtonDown(0))
        //{
        //    previousPosition = camera.ScreenToViewportPoint(Input.mousePosition);
        //}
        //else if (Input.GetMouseButton(0))
        //{
            //previousPosition = camera.ScreenToViewportPoint(Input.mousePosition);

            //Vector3 newPosition = camera.ScreenToViewportPoint(Input.mousePosition);
            //Vector3 direction = previousPosition - newPosition;

            //float rotationAroundYAxis = -direction.x * 100;
            //float rotationAroundXAxis = direction.y * 100;

            //camera.transform.position = player.position;

            //camera.transform.Rotate(new Vector3(1, 0, 0), rotationAroundXAxis);
            //camera.transform.Rotate(new Vector3(0, 1, 0), rotationAroundYAxis, Space.World);

            //camera.transform.Translate(new Vector3(0, 0, -distanceToPlayer));

            //previousPosition = newPosition;
        //}
    }

    private IEnumerator TimeOutOfSound()
    {
        yield return new WaitForSeconds(46);
        TimeOutOfSoundOn = false;
    }

    public void StartRegToProcess()
    {
        playerAnimator.SetInteger("moves", 4);
    }

    public void EndRegToIDLE()
    {
        playerAnimator.SetInteger("moves", 0);
    }
}