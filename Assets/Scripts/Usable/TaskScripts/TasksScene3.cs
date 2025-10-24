using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class TasksScene3 : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tasks;
    private bool nightVisionIsReady;
    private bool firstActivation;
    private float timer;
    private bool canCountTimer;
    private bool playerInStationRegCollider;
    public static bool regenerateIsBlocked;
    private bool isRegenerateFull;
    public static bool electricStationActivated;

    [SerializeField] private Transform viewpointPos;
    [SerializeField] private GameObject viewpoint;

    private void Awake()
    {
        nightVisionIsReady = false;
        firstActivation = false;
        canCountTimer = false;
        timer = 0;
        playerInStationRegCollider = false;
        regenerateIsBlocked = false;
        isRegenerateFull = false;
        electricStationActivated = false;
    }

    private void Update()
    {
        if (NightVision.isReady && !nightVisionIsReady)
        {
            nightVisionIsReady = true;
            MenuInGame.newTask = true;
            tasks.text += ("\n- Осмотрите местность с помощью NightVision");
            canCountTimer = true;
        }

        if (canCountTimer)
        {
            timer += Time.deltaTime;
        }

        if (NightVision.firstActivation && !firstActivation && timer > 15)
        {
            canCountTimer = false;
            firstActivation = true;
            MenuInGame.newTask = true;
            tasks.text += ("\n- Проберитесь сквозь бухту");
        }

        if (TriggerNewTask.playerInStationRegCollider && !playerInStationRegCollider)
        {
            playerInStationRegCollider = true;
            MenuInGame.newTask = true;
            tasks.text += ("\n- Отправьте сигнал о бедствии");
        }

        if (RadioStation.regenerateIsBlocked && !regenerateIsBlocked)
        {
            regenerateIsBlocked = true;
            MenuInGame.newTask = true;
            tasks.text += ("\n- Отыщите трансформаторную подстанцию и восстановите питание");
        }

        if (RadioStation.isRegenerateFull && !isRegenerateFull)
        {
            isRegenerateFull = true;
            MenuInGame.newTask = true;
            tasks.text += ("\n- Выберитесь из этой местности");
        }

        if (ToolsDifferent.electricStationActivated && !electricStationActivated)
        {
            electricStationActivated = true;
            MenuInGame.newTask = true;
            tasks.text += ("\n- Вернитесь к починке станции");
            viewpoint.transform.position = viewpointPos.position;
        }
    }
}
