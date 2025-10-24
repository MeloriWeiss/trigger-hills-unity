using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MainChaseBeh : StateMachineBehaviour
{
    NavMeshAgent agent;
    Transform player;
    [SerializeField] private float chaseSpeed;
    float attackRange = 2;
    private Vector3 lastPlayerPosition;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent = animator.GetComponent<NavMeshAgent>();
        agent.speed = chaseSpeed; // default 3.2

        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        float distance = Vector3.Distance(animator.transform.position, player.position);
        if (distance < attackRange)
        {
            animator.SetInteger("mutantStates", 3);
        }

        if (TowerMutantBeh.isTowerMutantSee ||
            TowerMutantBeh2.isTowerMutantSee ||
            TowerMutantBeh3.isTowerMutantSee)
        {
            lastPlayerPosition = player.position;
        }

        if (MutantMain.playerOnLinecast)
        {
            agent.SetDestination(player.position);
            lastPlayerPosition = player.position;
        }
        else
        {
            agent.SetDestination(lastPlayerPosition);
        }

        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            animator.SetInteger("mutantStates", 0);
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent.SetDestination(agent.transform.position);
        agent.speed = 1.1f;
    }
}
