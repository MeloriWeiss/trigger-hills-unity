using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public class MainNightVision : MonoBehaviour
{
    [SerializeField] private AudioSource visionAudio;
    [SerializeField] private AudioSource torchAudio;
    [SerializeField] private GameObject vision;
    [SerializeField] private float distance;
    [SerializeField] private Image TorchEnergyBar;
    [SerializeField] Camera camera;
    [SerializeField] private GameObject flashlight;
    public static float batteryVision;
    public static bool canActiveTorch;
    private bool visionIsActive;
    private bool torchIsActive;

    private PostProcessVolume postProccessingVol;
    private Grain grain;
    private ColorGrading colorGranding;
    private Vignette vignette;

    [SerializeField] private GameObject binoculars;
    private Animator animator;
    private bool animIsPlaying;

    private void Awake()
    {
        distance = 4f;
        batteryVision = 100;
        vision.SetActive(false);
        visionIsActive = false;
        torchIsActive = false;
        canActiveTorch = true;

        postProccessingVol = GameObject.FindGameObjectWithTag("PostProcessVolume").GetComponent<PostProcessVolume>();
        postProccessingVol.profile.TryGetSettings(out grain);
        postProccessingVol.profile.TryGetSettings(out colorGranding);
        postProccessingVol.profile.TryGetSettings(out vignette);
        vignette.intensity.value = 0.382f;
        grain.intensity.value = 0;
        colorGranding.tint.value = 0;
        colorGranding.postExposure.value = 0;

        animator = binoculars.GetComponent<Animator>();
        binoculars.SetActive(false);
        animIsPlaying = false;

        flashlight.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && !torchIsActive && canActiveTorch)
        {
            torchAudio.Play();
            if (batteryVision >= 0)
            {
                torchIsActive = true;
                flashlight.SetActive(true);
            }
        }
        else if (Input.GetKeyDown(KeyCode.F) && torchIsActive)
        {
            torchAudio.Play();
            torchIsActive = false;
            flashlight.SetActive(false);
        }

        if (torchIsActive && canActiveTorch)
        {
            batteryVision -= Time.deltaTime * 0.45f;

            if (batteryVision < 0)
            {
                torchIsActive = false;
                flashlight.SetActive(false);
            }
        }

        if (visionIsActive)
        {
            batteryVision -= Time.deltaTime * 0.5f;
            if (batteryVision <= 0)
            {
                vision.SetActive(false);
                visionIsActive = false;
                visionAudio.Stop();
            }

            if (Input.GetKeyDown(KeyCode.V) && !animIsPlaying)
            {
                UnityEngine.RenderSettings.fog = true;
                vignette.intensity.value = 0.382f;
                grain.intensity.value = 0;
                colorGranding.tint.value = 0;
                colorGranding.postExposure.value = 0;

                binoculars.SetActive(true);
                animator.SetInteger("onVision", 2);
                animIsPlaying = true;
                StartCoroutine(TimeToStopVision());

                vision.SetActive(false);
                visionAudio.Stop();
            }
        }
        else if (!visionIsActive)
        {
            if (Input.GetKeyDown(KeyCode.V) && batteryVision > 0 && !animIsPlaying)
            {
                animIsPlaying = true;
                binoculars.SetActive(true);
                animator.SetInteger("onVision", 1);
                StartCoroutine(TimeToActiveVision());

                vision.SetActive(true);
            }
        }
        TorchEnergyBar.fillAmount = batteryVision / 100;

        EnergyPut();
    }

    private void EnergyPut()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            RaycastHit hit;

            if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, distance))
            {
                if (hit.transform.tag == "Energy")
                {
                    batteryVision = 100;
                    TorchEnergyBar.fillAmount = batteryVision / 100;
                    hit.transform.gameObject.SetActive(false);
                }
            }
        }
    }

    private IEnumerator TimeToActiveVision()
    {
        yield return new WaitForSeconds(0.72f);
        visionAudio.Play();
        torchAudio.Play();
        UnityEngine.RenderSettings.fog = false;
        grain.intensity.value = 1;
        colorGranding.tint.value = -100;
        vignette.intensity.value = 0.64f;
        colorGranding.postExposure.value = 3;
        animIsPlaying = false;
        vision.SetActive(true);
        visionIsActive = true;
        binoculars.SetActive(false);
    }

    private IEnumerator TimeToStopVision()
    {
        visionIsActive = false;
        yield return new WaitForSeconds(0.7f);
        binoculars.SetActive(false);
        animIsPlaying = false;
        animator.SetInteger("onVision", 0);
    }
}
