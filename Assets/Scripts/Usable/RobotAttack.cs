using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotAttack : MonoBehaviour
{
    [SerializeField] private GameObject hand;
    [SerializeField] private AudioSource attackSound;
    private Animator animator;
    public static bool isAnimated;

    private void Awake()
    {
        isAnimated = false;
        animator = hand.GetComponent<Animator>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && !isAnimated && RobotActive.robotIsActive && RobotTool.toolIsActive)
        {
            animator.SetBool("isAttacking", true);
            attackSound.Play();
            isAnimated = true;
            StartCoroutine(BreakTime());
        }
    }

    private IEnumerator BreakTime()
    {
        yield return new WaitForSeconds(2);
        isAnimated = false;
        animator.SetBool("isAttacking", false);
    }
}
