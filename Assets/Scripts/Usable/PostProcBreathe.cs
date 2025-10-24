using EvolveGames;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PostProcBreathe : MonoBehaviour
{
    private PostProcessVolume postProccessingVol;
    private DepthOfField depthOfField;
    private bool stopEffect;

    private void Awake()
    {
        postProccessingVol = GameObject.FindGameObjectWithTag("PostProcessVolume").GetComponent<PostProcessVolume>();
        postProccessingVol.profile.TryGetSettings(out depthOfField);
        depthOfField.active = false;
        stopEffect = false;
        //depthOfField.active = false;
        //depthOfField.focusDistance.value = 10;
        //depthOfField.aperture.value = 5.6f;
        //depthOfField.focalLength.value = 50;
    }

    private void Update()
    {
        if (!PlayerController.canPlayBreath && !stopEffect)
        {
            stopEffect = true;
            depthOfField.active = true;
            depthOfField.focalLength.value = 125;
            StartCoroutine(TimeToStopEffect());
        }
    }

    private IEnumerator TimeToStopEffect()
    {
        yield return new WaitForSeconds(6);
        depthOfField.focalLength.value = 50;
        depthOfField.active = false;
        stopEffect = false;
    }
}
