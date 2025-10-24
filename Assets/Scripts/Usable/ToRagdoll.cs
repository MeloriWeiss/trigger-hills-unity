using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class ToRagdoll : MonoBehaviour
{
    [SerializeField] private float force;
    private Rigidbody[] rbs;

    private void Awake()
    {
        force = 100;

        rbs = GetComponentsInChildren<Rigidbody>();
        foreach(Rigidbody rb in rbs)
        {
            //rb.tag = "RagdollComponents";
            rb.isKinematic = true;
        }
    }
}
