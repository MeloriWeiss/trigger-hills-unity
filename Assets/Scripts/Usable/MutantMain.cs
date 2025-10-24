using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;


public class MutantMain : MonoBehaviour
{
    [SerializeField] private Transform camera;
    [SerializeField] private Transform mutantEyes;
    [SerializeField] private AudioSource chaseSound;
    public static bool playerOnLinecast;
    private bool canPlayChaseSound;

    private void Awake()
    {
        playerOnLinecast = false;
        canPlayChaseSound = true;
    }

    private void FixedUpdate()
    {
        if (playerOnLinecast && MutantsVariables.canPlayChaseSound)
        {
            chaseSound.Play();
            MutantsVariables.canPlayChaseSound = false;
            StartCoroutine(TimeToPlayChaseSound());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            if (!Physics.Linecast(mutantEyes.position, camera.position))
            {
                playerOnLinecast = true;
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player")
        {
            if (!Physics.Linecast(mutantEyes.position, camera.position))
            {
                playerOnLinecast = true;
            }
            else
            {
                playerOnLinecast = false;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            playerOnLinecast = false;
        }
    }

    private IEnumerator TimeToPlayChaseSound()
    {
        yield return new WaitForSeconds(8); // 15 для хард плей
        MutantsVariables.canPlayChaseSound = true;
    }
}





//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;
//using UnityEngine.AI;

//public class MutantMain : MonoBehaviour
//{
//    [SerializeField] private Transform player;
//    [SerializeField] private Transform camera;
//    [SerializeField] private Transform mutantEyes;
//    [SerializeField] private Transform[] points;
//    [SerializeField] private AudioSource chaseSound;
//    public static float mutantWalkSpeed;
//    public static float mutantChaseSpeed;
//    private Animator animator;
//    private bool canChangeState;
//    private int point;
//    private NavMeshAgent mutant;
//    private float timer;
//    private Vector3 lastPlayerPosition;
//    private bool mutantLastSeeIsActive;
//    private int currentPoint;
//    private bool canPlayingChase;
//    private void Awake()
//    {
//        animator = GetComponent<Animator>();
//        mutant = animator.GetComponent<NavMeshAgent>();
//        timer = 0;
//        point = Random.Range(0, points.Length);
//        currentPoint = point;
//        canChangeState = true;
//        mutantLastSeeIsActive = false;
//        canPlayingChase = true;

//        mutantWalkSpeed = 1.1f;
//        mutantChaseSpeed = 3.2f;
//    }

//    private void Start()
//    {
//        mutant.SetDestination(points[point].position);
//        animator.SetInteger("mutantStates", 1);
//        Debug.Log("Первое направление задано и равно " + point);
//        StartCoroutine(FUpdate());
//    }

//    private IEnumerator FUpdate()
//    {
//        yield return new WaitForSeconds(0.5f);

//        if (mutant.remainingDistance <= mutant.stoppingDistance)
//        {
//            Debug.Log("Направление равно " + point);

//            if (mutantLastSeeIsActive)
//            {
//                mutantLastSeeIsActive = false;
//                mutant.speed = mutantWalkSpeed;
//                animator.SetInteger("mutantStates", 1);
//            }

//            mutant.SetDestination(mutant.transform.position);
//            if (canChangeState)
//            {
//                animator.SetInteger("mutantStates", 0);
//                canChangeState = false;
//            }
//            timer += 0.5f;
//            Debug.Log(timer);

//            if (timer >= 7)
//            {
//                canChangeState = true;
//                animator.SetInteger("mutantStates", 1);
//                timer = 0;
//                point = Random.Range(0, points.Length);

//                while (currentPoint == point)
//                {
//                    point = Random.Range(0, points.Length);
//                }
//                currentPoint = point;

//                mutant.SetDestination(points[point].position);
//            }
//        }

//        StartCoroutine(FUpdate());
//    }

//    private void OnTriggerEnter(Collider other)
//    {
//        if (other.tag == "Player")
//        {
//            if (!Physics.Linecast(mutantEyes.position, camera.position))
//            {
//                mutant.SetDestination(player.position);
//                mutant.speed = mutantChaseSpeed;
//                animator.SetInteger("mutantStates", 2);
//            }
//        }
//    }

//    private void OnTriggerStay(Collider other)
//    {
//        if (other.tag == "Player")
//        {
//            if (!Physics.Linecast(mutantEyes.position, camera.position))
//            {
//                if (canPlayingChase)
//                {
//                    canPlayingChase = false;
//                    chaseSound.Play();
//                    StartCoroutine(TimeToPlayChase());
//                }

//                mutant.SetDestination(player.position);
//                mutant.speed = mutantChaseSpeed;

//                mutantLastSeeIsActive = true;
//                lastPlayerPosition = player.position;

//                if (Vector3.Distance(player.position, mutant.transform.position) <= 2)
//                {
//                    if (canChangeState)
//                    {
//                        canChangeState = false;
//                        animator.SetInteger("mutantStates", 3);
//                        mutant.speed = 0;
//                    }
//                } else
//                {
//                    canChangeState = true;
//                    animator.SetInteger("mutantStates", 2);
//                }
//            } else
//            {
//                if (mutantLastSeeIsActive)
//                {
//                    mutant.SetDestination(lastPlayerPosition);
//                }
//            }
//        }

//        if (PlayerDamage.gameOver)
//        {
//            mutant.SetDestination(mutant.transform.position);
//            animator.SetInteger("mutantStates", 0);
//        }
//    }

//    private void OnTriggerExit(Collider other)
//    {
//        if (other.tag == "Player")
//        {
//            if (mutantLastSeeIsActive)
//            {
//                mutant.SetDestination(lastPlayerPosition);
//            }
//            else
//            {
//                mutant.speed = mutantWalkSpeed;
//                animator.SetInteger("mutantStates", 1);

//                point = Random.Range(0, points.Length);

//                while (currentPoint == point)
//                {
//                    point = Random.Range(0, points.Length);
//                }
//                currentPoint = point;

//                mutant.SetDestination(points[point].position);
//            }
//        }
//    }

//    private IEnumerator TimeToPlayChase()
//    {
//        yield return new WaitForSeconds(15);
//        canPlayingChase = true;
//    }
//}