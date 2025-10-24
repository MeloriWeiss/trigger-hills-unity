using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartSpawnerMutants : MonoBehaviour
{
    public static bool canStrartedSpawn;

    private void Awake()
    {
        canStrartedSpawn = false;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            canStrartedSpawn = true;
        }
    }
}
