using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChaseIndicator : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform mutant1;
    [SerializeField] private Transform mutant2;
    [SerializeField] private Image chaseBar;
    [SerializeField] private float chasedistance;
    private float allDistance1;
    private float allDistance2;

    private void Awake()
    {
        chaseBar.fillAmount = 0;
    }

    void Update()
    {
        allDistance1 = Vector3.Distance(player.transform.position, mutant1.transform.position);
        allDistance2 = Vector3.Distance(player.transform.position, mutant2.transform.position);
        if ((allDistance1 >= chasedistance && allDistance1 <= (chasedistance + 5)) || 
            (allDistance2 >= chasedistance && allDistance2 <= (chasedistance + 5)))
        {
            if (allDistance1 <= allDistance2)
            {
                chaseBar.fillAmount = ((chasedistance + 5) - allDistance1) / 5;
            } else if (allDistance1 > allDistance2)
            {
                chaseBar.fillAmount = ((chasedistance + 5) - allDistance2) / 5;
            }
        } else if (allDistance1 < chasedistance || allDistance2 < chasedistance)
        {
            chaseBar.fillAmount = 100;
        } else if (allDistance1 > (chasedistance + 5) || allDistance2 > (chasedistance + 5))
        {
            chaseBar.fillAmount = 0;
        }
    }
}
