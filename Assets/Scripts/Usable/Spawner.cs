using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] spawnMutants;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private AudioSource musicScene;
    [SerializeField] private Image indicator;
    private float timeToSpawn;

    private int mutant;
    private int point;
    private bool canStrartedSpawn;

    private void Start()
    {
        timeToSpawn = 19;
        canStrartedSpawn = false;
        indicator.fillAmount = 0;
    }

    private void Update()
    {
        if (!canStrartedSpawn && (StartSpawnerMutants.canStrartedSpawn || RobotActive.canStrartedSpawn))
        {
            canStrartedSpawn = true;
            StartCoroutine(SpawnerTime());
            StartCoroutine(TimeToMusicPlay());
        }
    }

    private IEnumerator SpawnerTime()
    {
        yield return new WaitForSeconds(timeToSpawn);

        if (timeToSpawn > 10)
        {
            timeToSpawn -= 3;
        }

        if (timeToSpawn % 2 == 0)
        {
            mutant = Random.Range(0, spawnMutants.Length);
            point = Random.Range(0, spawnPoints.Length);

            Instantiate(spawnMutants[mutant], spawnPoints[point].transform.position, Quaternion.identity);
        }

        mutant = Random.Range(0, spawnMutants.Length);
        point = Random.Range(0, spawnPoints.Length);

        Instantiate(spawnMutants[mutant], spawnPoints[point].transform.position, Quaternion.identity);

        StartCoroutine(SpawnerTime());
    }

    private IEnumerator TimeToMusicPlay()
    {
        yield return new WaitForSeconds(3.5f);
        musicScene.Play();
        indicator.fillAmount = 1;
    }
}