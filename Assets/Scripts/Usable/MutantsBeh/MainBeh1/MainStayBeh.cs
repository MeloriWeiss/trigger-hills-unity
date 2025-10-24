using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MainStayBeh : StateMachineBehaviour
{
    Transform player;

    float timer;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateinfo, int layerindex)
    {
        timer = 0;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer += Time.deltaTime;
        if (timer > 5)
            animator.SetInteger("mutantStates", 1);

        if (MutantMain.playerOnLinecast)
        {
            animator.SetInteger("mutantStates", 2);
        } else

        if (TowerMutantBeh.isTowerMutantSee ||
            TowerMutantBeh2.isTowerMutantSee ||
            TowerMutantBeh3.isTowerMutantSee)
        {
            animator.SetInteger("mutantStates", 2);
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {

    }
}
