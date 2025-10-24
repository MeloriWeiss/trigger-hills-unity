using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public class NightVision : MonoBehaviour
{
    [SerializeField] private AudioSource visionAudio;
    [SerializeField] private GameObject binoculars;
    [SerializeField] private GameObject visionLight;
    private Animator animator;
    private bool animIsPlaying;
    
    private PostProcessVolume postProcessVol;
    private Grain grain;
    private ColorGrading colorGranding;
    private Vignette vignette;

    public GameObject vision;
    public Camera camera;
    public GameObject binocularsDecor;
    private bool isActive;
    public static bool isReady;
    public static bool firstActivation;
    public float distance = 3f;

    void Awake()
    {
        vision.SetActive(false);
        isActive = false;
        isReady = false;
        firstActivation = false;

        postProcessVol = GameObject.FindGameObjectWithTag("PostProcessVolume").GetComponent<PostProcessVolume>();
        postProcessVol.profile.TryGetSettings(out grain);
        postProcessVol.profile.TryGetSettings(out colorGranding);
        postProcessVol.profile.TryGetSettings(out vignette);
        vignette.intensity.value = 0.382f;
        grain.intensity.value = 0;
        colorGranding.tint.value = 0;
        colorGranding.postExposure.value = 0;

        animator = binoculars.GetComponent<Animator>();
        binoculars.SetActive(false);
        animIsPlaying = false;

        visionLight.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.E))
        {
            RaycastHit hit;
            if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, distance))
            {
                if (hit.transform.tag == "Binoculars")
                {
                    MenuInGame.newTask = true;
                    Destroy(binocularsDecor);
                    isReady = true;
                }
            }
        }

        if (isReady)
        {
            if (isActive)
            {   
                Flashlightt.battery -= 0.5f * Time.deltaTime;

                if (Flashlightt.battery <= 0)
                {
                    vision.SetActive(false);
                    isActive = false;
                    visionAudio.Stop();
                }

                grain.intensity.value = 1;
                colorGranding.tint.value = -100;
                vignette.intensity.value = 0.64f;
                colorGranding.postExposure.value = 3;
                //UnityEngine.RenderSettings.fog = false;

                if (Input.GetKeyDown(KeyCode.V) && !animIsPlaying)
                {
                    binoculars.SetActive(true);
                    animator.SetInteger("onVision", 2);
                    animIsPlaying = true;
                    vision.SetActive(false);
                    visionAudio.Stop();
                    StartCoroutine(TimeToStopVision());
                }
            }
            else if (!isActive)
            {
                if (!firstActivation)
                {
                    MenuInGame.newTask = true;
                    firstActivation = true;
                }

                grain.intensity.value = 0;
                colorGranding.tint.value = 0;
                vignette.intensity.value = 0.382f;
                colorGranding.postExposure.value = 0;
                //UnityEngine.RenderSettings.fog = true;

                if (Input.GetKeyDown(KeyCode.V) && Flashlightt.battery > 0 && !animIsPlaying)
                {
                    animIsPlaying = true;
                    binoculars.SetActive(true);
                    animator.SetInteger("onVision", 1);
                    StartCoroutine(TimeToActiveVision());
                }
            }

            EnergyPut();
        }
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
                    Flashlightt.battery = 100;
                    hit.transform.gameObject.SetActive(false);
                }
            }
        }
    }

    private IEnumerator TimeToActiveVision()
    {
        yield return new WaitForSeconds(0.72f);
        visionAudio.Play();
        animIsPlaying = false;
        vision.SetActive(true);
        isActive = true;
        binoculars.SetActive(false);
        visionLight.SetActive(true);
    }

    private IEnumerator TimeToStopVision()
    {
        isActive = false;
        visionLight.SetActive(false);
        yield return new WaitForSeconds(0.7f);
        binoculars.SetActive(false);
        animIsPlaying = false;
        animator.SetInteger("onVision", 0);
    }
}