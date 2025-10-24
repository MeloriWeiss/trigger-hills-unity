using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomPlacesForTools : MonoBehaviour
{
    [SerializeField] private GameObject tool;
    [SerializeField] private Transform[] randomPoints;
    private int randomPoint;

    private void Awake()
    {
        randomPoint = Random.Range(0, randomPoints.Length);
        //Instantiate(tool, randomPoints[randomPoint].transform.position, Quaternion.identity);
        tool.transform.position = randomPoints[randomPoint].transform.position;
    }
}
