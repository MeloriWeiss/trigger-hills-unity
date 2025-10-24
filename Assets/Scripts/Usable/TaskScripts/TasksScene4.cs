using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TasksScene4 : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tasks;
    [SerializeField] private GameObject[] heallingObjects;
    private bool robotIsActive;
    private bool palletIsUsing;

    private void Awake()
    {
        robotIsActive = false;
        palletIsUsing = false;
    }

    private void Start()
    {
        StartCoroutine(NewElements());
    }

    private IEnumerator NewElements()
    {
        yield return new WaitForSeconds(3);
        MenuInGame.newTask = true;
        tasks.text += ("- Изучите новые элементы управления");
        StartCoroutine(DeleteElements());
    }

    private IEnumerator DeleteElements()
    {
        yield return new WaitForSeconds(15);
        tasks.text = "";
    }

    private void Update()
    {
        if (RobotActive.robotIsActive && !robotIsActive)
        {
            robotIsActive = true;
            MenuInGame.newTask = true;
            tasks.text += ("- Расчистите себе дорогу");
        }

        if (ToolsDifferent.palletIsUsing && !palletIsUsing)
        {
            palletIsUsing = true;
            MenuInGame.newTask = true;
            Destroy(heallingObjects[0]);
            tasks.text += ("\n- Опробуйте новую способность, нажав на C");
            StartCoroutine(DeleteElements2());
        }
    }

    private IEnumerator DeleteElements2()
    {
        yield return new WaitForSeconds(15);
        tasks.text = "- Расчистите себе дорогу";
    }
}
