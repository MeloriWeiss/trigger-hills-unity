using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeskPanelAnim : MonoBehaviour
{
    private Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    public void DeskIDLE()
    {
        animator.SetInteger("MenuActions", 2);
    }

    public void DeskToClose()
    {
        animator.SetInteger("MenuActions", 0);
    }
}
