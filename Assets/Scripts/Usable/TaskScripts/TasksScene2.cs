using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TasksScene2 : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tasks;
    private bool firstChase;

    private void Awake()
    {
        firstChase = false;
    }

    private void Update()
    {
        if (DifferencePM.firstChase && !firstChase)
        {
            firstChase = true;
            MenuInGame.newTask = true;
            tasks.text += ("\n" + "- Выберитесь из деревни");
        }
    }
}
