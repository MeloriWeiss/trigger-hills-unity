using EvolveGames;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotActive : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private GameObject robotUsePanel;
    public static bool robotIsActive;

    [SerializeField] private GameObject robot;
    [SerializeField] private GameObject restartRobotPanel;

    [SerializeField] private GameObject playerController;
    [SerializeField] private GameObject movementFX;
    [SerializeField] private GameObject cameraObj;

    [SerializeField] private GameObject firstLight;
    [SerializeField] private GameObject secondLight;

    // [SerializeField] private GameObject hpBar;

    [SerializeField] private GameObject damageCollider;

    [SerializeField] private GameObject robotToolDecor;

    [SerializeField] private GameObject lights;
    [SerializeField] private AudioSource autodoor;

    [SerializeField] private GameObject playerModel;
    [SerializeField] private GameObject torch;

    public static bool nonBattery;

    public static bool canStrartedSpawn;
    private bool lightsIsActive;

    private void Awake()
    {
        robotIsActive = false;
        firstLight.SetActive(false);
        secondLight.SetActive(false);
        // hpBar.SetActive(false);
        damageCollider.SetActive(false);
        robotToolDecor.SetActive(false);
        lights.SetActive(false);
        robotUsePanel.GetComponent<Animator>().SetBool("isDied", false);
        nonBattery = false;
        canStrartedSpawn = false;
        lightsIsActive = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G) && robotIsActive && !nonBattery)
        {
            lightsIsActive = !lightsIsActive;
        }

        if (lightsIsActive)
        {
            firstLight.SetActive(true);
            secondLight.SetActive(true);
        }
        else
        {
            firstLight.SetActive(false);
            secondLight.SetActive(false);
        }

        ToManageRobot();

        LeaveRobot();

        if (robotIsActive)
        {
            if (MainNightVision.batteryVision > 0)
            {
                nonBattery = false;
                MainNightVision.batteryVision -= Time.deltaTime / 2;
            } else
            {
                nonBattery = true;
                firstLight.SetActive(false);
                secondLight.SetActive(false);
            }

        }
    }

    private void ToManageRobot()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RaycastHit hit;

            if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, 4))
            {
                if (hit.transform.tag == "Robot")
                {
                    robotUsePanel.GetComponent<Animator>().SetBool("isDied", true);
                    canStrartedSpawn = true;
                    StartCoroutine(TimeToRestart());
                    StartCoroutine(AverageTime());
                }
            }
        }
    }

    private void LeaveRobot()
    {
        if (Input.GetKeyDown(KeyCode.R) && robotIsActive)
        {
            robotUsePanel.GetComponent<Animator>().SetBool("isDied", true);

            StartCoroutine(TimeToRide());
            StartCoroutine(AverageTime());
        }
    }

    private IEnumerator AverageTime()
    {
        yield return new WaitForSeconds(3);
        autodoor.Play();
    }

    private IEnumerator TimeToRestart()
    {
        yield return new WaitForSeconds(3.5f);
        robotIsActive = true;
        MainNightVision.canActiveTorch = false;

        robot.SetActive(false);
        // hpBar.SetActive(true);
        robotToolDecor.SetActive(false);
        lights.SetActive(false);
        torch.SetActive(false);

        playerController.GetComponent<PlayerController>().enabled = false;
        movementFX.GetComponent<MovementEffects>().enabled = false;
        cameraObj.GetComponent<HeadBob>().enabled = false;
        playerModel.SetActive(false);

        playerController.GetComponent<PlayerControllerRobot>().enabled = true;
        movementFX.GetComponent<MovementEffectsRobot>().enabled = true;
        cameraObj.GetComponent<HeadBobRobot>().enabled = true;

        firstLight.SetActive(true);
        secondLight.SetActive(true);
        restartRobotPanel.GetComponent<Animator>().SetBool("isDied", false);
    }

    private IEnumerator TimeToRide()
    {
        yield return new WaitForSeconds(3f);

        MainNightVision.canActiveTorch = true;
        torch.SetActive(true);
        firstLight.SetActive(false);
        secondLight.SetActive(false);
        if (RobotTool.toolIsActive)
        {
            robotToolDecor.SetActive(true);
        }
        if (!nonBattery)
        {
            lights.SetActive(true);
        }

        robotIsActive = false;
        robot.SetActive(true);
        robot.transform.position = new Vector3(playerController.transform.position.x - 1.1f,
            playerController.transform.position.y - 1.1f, playerController.transform.position.z - 1.1f);

        playerController.GetComponent<PlayerControllerRobot>().enabled = false;
        movementFX.GetComponent<MovementEffectsRobot>().enabled = false;
        cameraObj.GetComponent<HeadBobRobot>().enabled = false;
        playerModel.SetActive(true);

        playerController.GetComponent<PlayerController>().enabled = true;
        movementFX.GetComponent<MovementEffects>().enabled = true;
        cameraObj.GetComponent<HeadBob>().enabled = true;

        restartRobotPanel.GetComponent<Animator>().SetBool("isDied", false);
    }
}
