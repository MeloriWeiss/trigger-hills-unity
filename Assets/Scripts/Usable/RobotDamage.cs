using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RobotDamage : MonoBehaviour
{
    [SerializeField] private Image robotHpBbar;
    public static float robotHP;

    private void Awake()
    {
        robotHP = 100;
        robotHpBbar.fillAmount = 0;
    }

    private void FixedUpdate()
    {
        robotHpBbar.fillAmount = robotHP / 100;
    }
}
