using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TasksScene1 : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tasks;
    private bool torchPickUp;

    private void Awake()
    {
        torchPickUp = false;
    }

    private void Update()
    {
        if (GrabManager.torchPickUp && !torchPickUp)
        {
            torchPickUp = true;
            MenuInGame.newTask = true;
            tasks.text += ("\n" + "- Найдите людей");
        }
    }
}
