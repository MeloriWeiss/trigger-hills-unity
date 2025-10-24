using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerNewTask : MonoBehaviour
{
    private bool isUsing;
    public static bool playerInStationRegCollider;

    private void Awake()
    {
        isUsing = false;
        playerInStationRegCollider = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && !isUsing)
        {
            isUsing = true;
            playerInStationRegCollider = true;
            
        }
    }
}
