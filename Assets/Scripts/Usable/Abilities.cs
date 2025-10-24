using EvolveGames;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Abilities : MonoBehaviour
{
    [SerializeField] private GameObject healingParticles;
    [SerializeField] private Transform player;
    [SerializeField] private AudioSource healingSound;
    [SerializeField] private GameObject cdBar;
    [SerializeField] private UnityEngine.UI.Image cdProgressBar;
    private bool isHealing;
    public static float cdProgress;
    public static bool cdIsReady;

    public static bool canActivateCDbar;

    private void Awake()
    {
        healingParticles.SetActive(false);
        isHealing = false;
        cdBar.SetActive(false);
        canActivateCDbar = false;
        cdProgressBar.fillAmount = 1;
        cdIsReady = true;
        cdProgress = 100;
    }

    private void Update()
    {
        cdProgressBar.fillAmount = cdProgress / 100;

        if (cdProgress < 100)
        {
            cdProgress += Time.deltaTime * 4.5f;
        }
        else
        {
            cdIsReady = true;
        }

        if (canActivateCDbar)
        {
            cdBar.SetActive(true);
            canActivateCDbar = false;
        }

        if (isHealing && PlayerDamage.playerHealth < 100)
        {
            PlayerDamage.playerHealth += Time.deltaTime * 7;
            if (RobotActive.robotIsActive)
            {
                RobotDamage.robotHP += Time.deltaTime * 3;
            }
        }

        if (Input.GetKeyDown(KeyCode.C) && cdIsReady && ToolsDifferent.palletIsUsing)
        {
            healingSound.Play();
            isHealing = true;
            cdProgress = 0;
            cdIsReady = false;
            healingParticles.SetActive(true);
            healingParticles.transform.position = new Vector3(player.position.x,
                player.position.y - 0.8f, player.position.z);
            //healingParticles.transform.eulerAngles = player.eulerAngles;
            StartCoroutine(Healing());
        }
    }

    private IEnumerator Healing()
    {
        yield return new WaitForSeconds(4);
        isHealing = false;
        healingParticles.SetActive(false);
    }
}
