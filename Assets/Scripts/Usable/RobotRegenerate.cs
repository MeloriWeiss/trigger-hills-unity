using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotRegenerate : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private GameObject tool;
    [SerializeField] private GameObject toolDecor;
    private bool toolIsPicking;
    private Animator animator;

    private void Awake()
    {
        toolIsPicking = false;
        tool.SetActive(false);
        animator = tool.GetComponent<Animator>();
    }
    private void Update()
    {
        if (RobotActive.robotIsActive)
        {
            tool.SetActive(false);
        }
        else if (toolIsPicking)
        {
            tool.SetActive(true);
        }

        if (Input.GetKey(KeyCode.E) && !toolIsPicking)
        {
            RaycastHit hit;

            if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, 4))
            {
                if (hit.transform.tag == "HammerRegenerate")
                {
                    tool.SetActive(true);
                    toolDecor.SetActive(false);
                    toolIsPicking = true;
                }
            }
        }

        if (Input.GetKey(KeyCode.Mouse0))
        {
            RaycastHit hit;

            if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, 4))
            {
                if (hit.transform.tag == "Robot" && toolIsPicking && !RobotActive.robotIsActive)
                {
                    if (RobotDamage.robotHP < 100)
                    {
                        RobotDamage.robotHP += Time.deltaTime * 9;
                    }
                    animator.SetBool("isRegenerating", true);
                }
                else
                {
                    animator.SetBool("isRegenerating", false);
                }
            }
            else
            {
                animator.SetBool("isRegenerating", false);
            }
        }
        else
        {
            animator.SetBool("isRegenerating", false);
        }
    }
}
