using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageItem : MonoBehaviour
{
    public float damageCount = 20;
    [SerializeField] private GameObject damagePanels;
    private Animator animator;

    private void Start()
    {
        animator = damagePanels.GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            PlayerDamage.Damage(damageCount);
            animator.SetBool("isDied", true);
            StartCoroutine(DamagePanelsCD());
        }
    }

    private IEnumerator DamagePanelsCD()
    {
        yield return new WaitForSeconds(1);
        animator.SetBool("isDied", false);
    }
}
