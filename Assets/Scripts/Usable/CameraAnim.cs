using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CameraAnim : MonoBehaviour
{
    private Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    public void RegStartCam()
    {
        animator.SetInteger("cameraState", 2);
    }

    public void RegEndCam()
    {
        animator.SetInteger("cameraState", 0);
    }
}
