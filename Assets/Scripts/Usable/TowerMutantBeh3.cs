using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class TowerMutantBeh3 : MonoBehaviour
{
    [SerializeField] private Transform[] points;
    private int point;
    private NavMeshAgent mutant;
    private Animator animator;
    [SerializeField] private Transform mutantEyes;
    [SerializeField] private Transform camera;
    [SerializeField] private GameObject mutantModel;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject alarm;
    private bool alarmIsActive;
    private float timer;
    private bool isPatroll;
    private int currentPoint;
    public static bool isTowerMutantSee;
    private bool playerOnTrigger;
    [SerializeField] private LayerMask triggersLayer;

    private void Awake()
    {
        animator = mutantModel.GetComponent<Animator>();
        mutant = GetComponent<NavMeshAgent>();
        point = Random.Range(0, points.Length);
        currentPoint = point;
        isPatroll = true;
        alarmIsActive = false;
        alarm.SetActive(false);
        playerOnTrigger = false;
    }

    private void Start()
    {
        mutant.SetDestination(points[point].position);
        mutant.speed = 1;
        animator.SetBool("isPatroll", true);
    }

    private void Update()
    {
        if (!isPatroll)
        {
            timer += Time.deltaTime;

            if (!Physics.Linecast(mutantEyes.position, camera.position, triggersLayer))
            {
                if (playerOnTrigger)
                {
                    isTowerMutantSee = true;
                    timer = 0;

                    if (!alarmIsActive)
                    {
                        alarm.SetActive(true);
                        alarmIsActive = true;
                        StartCoroutine(TimeToStopAlarm());
                    }
                }
                else
                {
                    isTowerMutantSee = false;
                }
            }
            else
            {
                isTowerMutantSee = false;
            }

            if (timer > 30)
            {
                mutant.speed = 1;
                timer = 0;
                animator.SetBool("isPatroll", true);
                isPatroll = true;
                point = Random.Range(0, points.Length);

                while (currentPoint == point)
                {
                    point = Random.Range(0, points.Length);
                }
                currentPoint = point;

                mutant.SetDestination(points[point].position);
            }
        }
        else
        {
            if (mutant.remainingDistance < mutant.stoppingDistance)
            {
                isPatroll = false;
                animator.SetBool("isPatroll", false);
                mutant.SetDestination(mutant.transform.position);
                mutant.speed = 0;
            }
        }
    }

    private IEnumerator TimeToStopAlarm()
    {
        yield return new WaitForSeconds(26);
        alarmIsActive = false;

        if (!isTowerMutantSee)
        {
            alarm.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            playerOnTrigger = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player")
        {
            playerOnTrigger = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            playerOnTrigger = false;
        }
    }
}
