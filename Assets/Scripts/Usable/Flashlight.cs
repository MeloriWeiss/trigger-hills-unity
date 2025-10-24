using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Flashlight : MonoBehaviour // only SampleScene
{
    [SerializeField] private GameObject spotlight;
    private bool isFlashlightOn;
    public AudioSource audioSrc;
    public Image TorchEnergyBar;
    public float speedDown;
    private float battery;
    public GameObject energyText;

    public bool grabActive;
    public float distance;
    public Camera camera;

    private void Start()
    {
        isFlashlightOn = false;
        grabActive = false;
        battery = 100f;
        speedDown = 1;
        energyText.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && grabActive)
        {
            isFlashlightOn = !isFlashlightOn;
            audioSrc.Play();
        }
        
        if (grabActive)
        {
            energyText.SetActive(true);
        }

        if (isFlashlightOn)
        {
            spotlight.SetActive(true);
            battery -= speedDown * Time.deltaTime / 1.3f;
            TorchEnergyBar.fillAmount = battery / 100;
            if (battery <= 0)
            {
                spotlight.SetActive(false);
                isFlashlightOn = false;
            }
        }
        else
        {
            spotlight.SetActive(false);
            if (battery < 100)
            {
                battery += Time.deltaTime / 3;
            }
            TorchEnergyBar.fillAmount = battery / 100;
        }

        EnergyPut();
    }

    private void EnergyPut()
    {
        RaycastHit hit;

        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, distance))
        {
            if (hit.transform.tag == "Energy")
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    battery = 100;
                    TorchEnergyBar.fillAmount = battery / 100;
                    hit.transform.gameObject.SetActive(false);
                }
            }
        }
    }
}
