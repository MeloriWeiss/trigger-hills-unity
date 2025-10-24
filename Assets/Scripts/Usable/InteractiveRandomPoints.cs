using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveRandomPoints : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    [SerializeField] private GameObject objectToRandom;
    public static bool canChangeElStationPosition;
    public static Vector3 lastRandomPos;
    public static bool toFarPosition;

    private void Awake()
    {
        canChangeElStationPosition = true;
        toFarPosition = false;
        objectToRandom.transform.position = new Vector3(1000, 1000, 1000);
    }

    private void Update()
    {
        if (RadioStation.regenerateIsBlocked && canChangeElStationPosition)
        {
            canChangeElStationPosition = false;
            objectToRandom.transform.position = points[Random.Range(0, points.Length)].position;

            lastRandomPos = objectToRandom.transform.position;
        }

        if (toFarPosition)
        {
            toFarPosition = false;
            objectToRandom.transform.position = new Vector3(1000, 1000, 1000);
        }
    }
}
