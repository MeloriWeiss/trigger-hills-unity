using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Flashlightt : MonoBehaviour
{
    public GameObject spotlight;
    private bool isFlashlightOn;
    public AudioSource ActiveTorch;
    public Image TorchEnergyBar;
    public float speedUp;
    public float speedDown;
    public static float battery;

    public float distance;
    public Camera camera;

    private void Start()
    {
        isFlashlightOn = false;
        speedDown = 1f;
        battery = 100f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            isFlashlightOn = !isFlashlightOn;
            ActiveTorch.Play();
        }

        if (isFlashlightOn)
        {
            spotlight.SetActive(true);
            battery -= speedDown * Time.deltaTime * 0.45f;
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
                battery += speedUp * Time.deltaTime / 3;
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